import { useEffect, useRef } from "react";
import { useLocation, useNavigate } from "react-router";
import axios from "axios";
import CircularProgress from "@mui/material/CircularProgress";
import Paper from "@mui/material/Paper";
import Stack from "@mui/material/Stack";
import Typography from "@mui/material/Typography";
import AuthBackground from "../components/AuthBackground";
import { useAuth } from "../hooks/useAuth";
import {
  consumeGoogleOAuthState,
  getGoogleRedirectUri,
} from "../utils/google-oauth";
import { saveRegistrationSession } from "../utils/registration-session";

function getCallbackErrorMessage(error: unknown): string {
  if (axios.isAxiosError(error)) {
    const data: unknown = error.response?.data;
    if (typeof data === "string" && data.trim()) {
      return data;
    }
    if (data && typeof data === "object") {
      const problem = data as { detail?: unknown; title?: unknown };
      if (typeof problem.detail === "string" && problem.detail.trim()) {
        return problem.detail;
      }
      if (typeof problem.title === "string" && problem.title.trim()) {
        return problem.title;
      }
    }
    if (!error.response) {
      return "Unable to reach the server. Please try again.";
    }
  }

  return error instanceof Error && error.message
    ? error.message
    : "Google sign-in failed. Please try again.";
}

export default function GoogleCallbackPage() {
  const { signInWithGoogle } = useAuth();
  const location = useLocation();
  const navigate = useNavigate();
  const handledRef = useRef(false);

  useEffect(() => {
    if (handledRef.current) return;
    handledRef.current = true;

    const redirectToLogin = (errorMessage: string) => {
      navigate("/login", {
        replace: true,
        state: { authError: errorMessage },
      });
    };

    const params = new URLSearchParams(location.search);
    const oauthError = params.get("error");
    const oauthErrorDescription = params.get("error_description");
    const code = params.get("code");
    const returnedState = params.get("state");

    const stored = consumeGoogleOAuthState();

    if (oauthError) {
      if (oauthError === "access_denied") {
        redirectToLogin("Google sign-in was cancelled.");
        return;
      }

      redirectToLogin(
        oauthErrorDescription?.trim() ||
          "Google sign-in failed. Please try again.",
      );
      return;
    }

    if (!code) {
      redirectToLogin(
        "Google sign-in did not return an authorization code. Please try again.",
      );
      return;
    }

    if (!stored || !returnedState || returnedState !== stored.state) {
      redirectToLogin(
        "Google sign-in session expired or could not be verified. Please try again.",
      );
      return;
    }

    void signInWithGoogle({
      code,
      redirectUri: getGoogleRedirectUri(),
    })
      .then((result) => {
        if (result.status === "authenticated" && result.auth) {
          navigate(stored.from, { replace: true });
          return;
        }

        if (
          result.status === "registration_required" &&
          result.registrationToken &&
          result.email
        ) {
          saveRegistrationSession({
            registrationToken: result.registrationToken,
            email: result.email,
          });
          navigate("/register/complete", { replace: true });
          return;
        }

        redirectToLogin("Google sign-in returned an unexpected response.");
      })
      .catch((error: unknown) => {
        redirectToLogin(getCallbackErrorMessage(error));
      });
  }, [location.search, navigate, signInWithGoogle]);

  return (
    <AuthBackground>
      <Paper
        elevation={0}
        sx={(theme) => ({
          width: "100%",
          maxWidth: 460,
          p: { xs: 3, sm: 5 },
          borderRadius: 3,
          border: `1px solid ${theme.palette.divider}`,
          bgcolor: theme.palette.background.paper,
        })}
      >
        <Stack spacing={2.5} sx={{ alignItems: "center", textAlign: "center" }}>
          <CircularProgress aria-label="Completing Google sign-in" />
          <Typography variant="h2">Signing you in</Typography>
          <Typography color="text.secondary">
            Completing your Google authentication, please wait…
          </Typography>
        </Stack>
      </Paper>
    </AuthBackground>
  );
}
