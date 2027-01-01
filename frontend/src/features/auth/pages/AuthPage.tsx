import { useState } from "react";
import { useGoogleLogin } from "@react-oauth/google";
import AuthBackground from "../components/AuthBackground";
import SignInForm from "../components/SignInForm";
import ThemeToggle from "../../../components/ThemeToggle";
import { Box } from "@mui/material";
import { Navigate, useNavigate, useLocation } from "react-router";
import { useAuth } from "../hooks/useAuth";
import Loading from "../../../components/Loading";
import { GOOGLE_CLIENT_ID } from "../../../config/api";
import {
  createGoogleOAuthState,
  getGoogleRedirectUri,
  sanitizeReturnPath,
  saveGoogleOAuthState,
} from "../utils/google-oauth";

interface AuthPageContentProps {
  from: string;
  initialError?: string | null;
  onGoogleSignIn?: () => Promise<void> | void;
}

function AuthPageContent({
  from,
  initialError,
  onGoogleSignIn,
}: AuthPageContentProps) {
  const { signIn } = useAuth();
  const navigate = useNavigate();

  return (
    <AuthBackground>
      <Box
        sx={{
          position: "fixed",
          top: 16,
          right: 16,
          zIndex: 10,
        }}
      >
        <ThemeToggle />
      </Box>

      <SignInForm
        initialError={initialError}
        onSubmit={async (values) => {
          await signIn({
            identifier: values.identifier,
            password: values.password,
            rememberMe: values.rememberMe,
          });

          navigate(from, { replace: true });
        }}
        onContinueWithEmail={() => navigate("/register")}
        onGoogleSignIn={onGoogleSignIn}
      />
    </AuthBackground>
  );
}

function AuthPageWithGoogle({
  from,
  initialError,
}: {
  from: string;
  initialError?: string | null;
}) {
  const [oauthState] = useState(createGoogleOAuthState);
  const redirectUri = getGoogleRedirectUri();

  const triggerGoogleLogin = useGoogleLogin({
    flow: "auth-code",
    ux_mode: "redirect",
    redirect_uri: redirectUri,
    state: oauthState,
    select_account: true,
  });

  return (
    <AuthPageContent
      from={from}
      initialError={initialError}
      onGoogleSignIn={() => {
        saveGoogleOAuthState(oauthState, from);
        triggerGoogleLogin();
        // Keep loading state active while the browser redirects to Google.
        return new Promise<void>(() => {});
      }}
    />
  );
}

interface AuthLocationState {
  from?: { pathname?: string };
  authError?: string;
}

export default function AuthPage() {
  const { isAuthenticated, isLoading } = useAuth();
  const location = useLocation();
  const locationState = location.state as AuthLocationState | null;

  const from = sanitizeReturnPath(locationState?.from?.pathname);
  const initialError =
    typeof locationState?.authError === "string"
      ? locationState.authError
      : null;

  if (isLoading) return <Loading />;

  if (isAuthenticated) {
    return <Navigate to="/dashboard" replace />;
  }

  return GOOGLE_CLIENT_ID ? (
    <AuthPageWithGoogle from={from} initialError={initialError} />
  ) : (
    <AuthPageContent from={from} initialError={initialError} />
  );
}
