import { useEffect, useRef, useState } from "react";
import { useLocation, useNavigate } from "react-router";
import Alert from "@mui/material/Alert";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import CircularProgress from "@mui/material/CircularProgress";
import Link from "@mui/material/Link";
import Paper from "@mui/material/Paper";
import Stack from "@mui/material/Stack";
import TextField from "@mui/material/TextField";
import Typography from "@mui/material/Typography";
import ThemeToggle from "../../../components/ThemeToggle";
import AuthBackground from "../components/AuthBackground";
import { resendVerificationEmail, verifyEmail } from "../api/auth.api";
import { saveRegistrationSession } from "../utils/registration-session";

type VerificationState = "verifying" | "verified" | "failed" | "ready";

function getErrorMessage(error: unknown): string {
  if (
    error &&
    typeof error === "object" &&
    "response" in error &&
    error.response &&
    typeof error.response === "object" &&
    "data" in error.response &&
    error.response.data &&
    typeof error.response.data === "object" &&
    "detail" in error.response.data &&
    typeof error.response.data.detail === "string"
  ) {
    return error.response.data.detail;
  }

  return "This verification link is invalid or has expired. Request a new link.";
}

export default function VerifyEmailPage() {
  const location = useLocation();
  const navigate = useNavigate();
  const verificationStarted = useRef(false);
  const search = new URLSearchParams(location.search);
  const token = search.get("token") ?? "";
  const [email, setEmail] = useState(search.get("email") ?? "");
  const [state, setState] = useState<VerificationState>(
    token ? "verifying" : "ready",
  );
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [resendMessage, setResendMessage] = useState<string | null>(null);
  const [isResending, setIsResending] = useState(false);
  const [resendCooldownSeconds, setResendCooldownSeconds] = useState(
    location.state === "registration" ? 60 : 0,
  );

  useEffect(() => {
    if (!token || verificationStarted.current) return;
    verificationStarted.current = true;

    const cleanPath = email
      ? `/verify-email?email=${encodeURIComponent(email)}`
      : "/verify-email";
    navigate(cleanPath, { replace: true });

    void verifyEmail(token)
      .then((response) => {
        if (response.registrationToken && response.email) {
          saveRegistrationSession({
            registrationToken: response.registrationToken,
            email: response.email,
          });
          navigate("/register/complete", { replace: true });
          return;
        }

        setState("verified");
      })
      .catch((error: unknown) => {
        setErrorMessage(getErrorMessage(error));
        setState("failed");
      });
  }, [email, navigate, token]);

  useEffect(() => {
    if (resendCooldownSeconds === 0) return;

    const timer = window.setTimeout(() => {
      setResendCooldownSeconds((seconds) => Math.max(seconds - 1, 0));
    }, 1000);

    return () => window.clearTimeout(timer);
  }, [resendCooldownSeconds]);

  const handleResend = async () => {
    if (!email.trim() || isResending || resendCooldownSeconds > 0) return;

    setIsResending(true);
    setResendCooldownSeconds(60);
    setResendMessage(null);
    setErrorMessage(null);
    try {
      await resendVerificationEmail(email.trim());
      setResendMessage(
        "If this address needs verification and another link is allowed, it will arrive shortly.",
      );
    } catch {
      setErrorMessage(
        "We couldn't send a verification link right now. Please try again later.",
      );
    } finally {
      setIsResending(false);
    }
  };

  return (
    <AuthBackground>
      <Box sx={{ position: "fixed", top: 16, right: 16, zIndex: 10 }}>
        <ThemeToggle />
      </Box>

      <Paper
        elevation={0}
        sx={(theme) => ({
          width: "100%",
          maxWidth: 520,
          p: { xs: 3, sm: 5 },
          border: `1px solid ${theme.palette.divider}`,
          borderRadius: 3,
          bgcolor: theme.palette.background.paper,
        })}
      >
        <Stack spacing={2.5} sx={{ alignItems: "center", textAlign: "center" }}>
          {state === "verifying" && (
            <>
              <CircularProgress aria-label="Verifying email" />
              <Typography variant="h2">Verifying your email</Typography>
              <Typography color="text.secondary">
                Please wait while we confirm your address.
              </Typography>
            </>
          )}

          {state === "verified" && (
            <>
              <Typography variant="h2">Email verified</Typography>
              <Typography color="text.secondary">
                Your account is ready. Sign in to continue.
              </Typography>
              <Button component={Link} href="/login" variant="contained">
                Go to sign in
              </Button>
            </>
          )}

          {state !== "verifying" && state !== "verified" && (
            <>
              <Typography variant="h2">
                {state === "failed" ? "Verification link expired" : "Check your email"}
              </Typography>
              <Typography color="text.secondary">
                {state === "failed"
                  ? "Your account has not been activated yet. Request a new verification link."
                  : email.trim()
                    ? `We've sent a verification link to ${email.trim()}. Please check your inbox and click the link to verify your email address.`
                    : "Enter your email address below to request a new verification link."}
              </Typography>

              {errorMessage && <Alert severity="error">{errorMessage}</Alert>}
              {resendMessage && <Alert severity="success">{resendMessage}</Alert>}

              <TextField
                label="Email Address"
                type="email"
                required
                value={email}
                onChange={(event) => setEmail(event.target.value)}
                fullWidth
                autoComplete="email"
                disabled={isResending}
              />
              <Button
                variant="contained"
                onClick={handleResend}
                disabled={
                  isResending || !email.trim() || resendCooldownSeconds > 0
                }
                fullWidth
              >
                {isResending
                  ? "Sending…"
                  : resendCooldownSeconds > 0
                    ? `Resend verification link in ${resendCooldownSeconds}s`
                    : "Resend Email"}
              </Button>
              <Typography variant="body2" color="text.secondary">
                Links can be resent every 60 seconds, up to 5 times per hour.
              </Typography>
              <Button
                type="button"
                variant="text"
                onClick={() => {
                  navigate("/register", { state: { email } });
                }}
              >
                Change email address
              </Button>
              <Typography variant="body2" color="text.secondary">
                Already verified? <Link href="/login">Sign in</Link>
              </Typography>
            </>
          )}
        </Stack>
      </Paper>
    </AuthBackground>
  );
}
