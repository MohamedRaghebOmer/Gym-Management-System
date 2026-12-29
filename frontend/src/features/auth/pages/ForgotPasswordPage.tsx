import { useEffect, useId, useState, type SubmitEvent } from "react";
import { Navigate, useNavigate } from "react-router";
import Alert from "@mui/material/Alert";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import CircularProgress from "@mui/material/CircularProgress";
import Link from "@mui/material/Link";
import Paper from "@mui/material/Paper";
import Stack from "@mui/material/Stack";
import TextField from "@mui/material/TextField";
import Typography from "@mui/material/Typography";
import axios from "axios";
import Loading from "../../../components/Loading";
import ThemeToggle from "../../../components/ThemeToggle";
import AuthBackground from "../components/AuthBackground";
import { requestPasswordReset } from "../api/auth.api";
import { useAuth } from "../hooks/useAuth";

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;

function getErrorMessage(error: unknown): string {
  if (axios.isAxiosError(error)) {
    const data: unknown = error.response?.data;
    if (typeof data === "string" && data) return data;
    if (
      data &&
      typeof data === "object" &&
      "detail" in data &&
      typeof data.detail === "string"
    ) {
      return data.detail;
    }

    if (!error.response) {
      return "Unable to reach the server. Check your connection and try again.";
    }
  }

  return "We couldn't send a password reset link right now. Please try again.";
}

export default function ForgotPasswordPage() {
  const titleId = useId();
  const navigate = useNavigate();
  const { isAuthenticated, isLoading } = useAuth();

  const [email, setEmail] = useState("");
  const [step, setStep] = useState<"email" | "sent">("email");
  const [attempted, setAttempted] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [resendCooldownSeconds, setResendCooldownSeconds] = useState(0);

  useEffect(() => {
    if (resendCooldownSeconds === 0) return;

    const timer = window.setTimeout(() => {
      setResendCooldownSeconds((seconds) => Math.max(seconds - 1, 0));
    }, 1000);

    return () => window.clearTimeout(timer);
  }, [resendCooldownSeconds]);

  if (isLoading) return <Loading />;
  if (isAuthenticated) return <Navigate to="/dashboard" replace />;

  const normalizedEmail = email.trim();
  const emailError = attempted
    ? !normalizedEmail
      ? "Email address is required"
      : normalizedEmail.length > 254 || !EMAIL_REGEX.test(normalizedEmail)
        ? "Enter a valid email address"
        : ""
    : "";

  const sendResetEmail = async () => {
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      await requestPasswordReset(normalizedEmail);
      setEmail(normalizedEmail);
      setStep("sent");
      setResendCooldownSeconds(60);
    } catch (error) {
      setErrorMessage(getErrorMessage(error));
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleSubmit = async (event: SubmitEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (isSubmitting) return;

    setAttempted(true);
    if (
      !normalizedEmail ||
      normalizedEmail.length > 254 ||
      !EMAIL_REGEX.test(normalizedEmail)
    ) {
      return;
    }

    await sendResetEmail();
  };

  const handleResend = async () => {
    if (isSubmitting || resendCooldownSeconds > 0 || !normalizedEmail) return;
    await sendResetEmail();
  };

  return (
    <AuthBackground>
      <Box sx={{ position: "fixed", top: 16, right: 16, zIndex: 10 }}>
        <ThemeToggle />
      </Box>

      <Paper
        component={step === "email" ? "form" : "div"}
        noValidate
        onSubmit={step === "email" ? handleSubmit : undefined}
        elevation={0}
        aria-labelledby={titleId}
        aria-busy={isSubmitting}
        sx={(theme) => ({
          width: "100%",
          maxWidth: 520,
          px: { xs: 3, sm: 5 },
          py: { xs: 3, sm: 4 },
          my: 2,
          borderRadius: 3,
          border: `1px solid ${theme.palette.divider}`,
          bgcolor: theme.palette.background.paper,
          boxSizing: "border-box",
        })}
      >
        <Stack spacing={2.5}>
          {step === "email" ? (
            <>
              <Box sx={{ textAlign: "center" }}>
                <Typography
                  id={titleId}
                  variant="h1"
                  sx={{ fontSize: { xs: 30, sm: 38 } }}
                >
                  Forgot password?
                </Typography>
                <Typography sx={{ mt: 0.5, color: "text.secondary" }}>
                  Enter your email address and we&apos;ll send you a link to
                  reset your password.
                </Typography>
              </Box>

              <TextField
                label="Email Address"
                type="email"
                required
                value={email}
                onChange={(event) => {
                  setEmail(event.target.value);
                  setErrorMessage(null);
                }}
                error={Boolean(emailError)}
                helperText={emailError || undefined}
                autoComplete="email"
                fullWidth
                disabled={isSubmitting}
                autoFocus
              />

              {errorMessage && <Alert severity="error">{errorMessage}</Alert>}

              <Button
                type="submit"
                variant="contained"
                disabled={isSubmitting}
                fullWidth
                endIcon={
                  isSubmitting ? (
                    <CircularProgress size={18} color="inherit" />
                  ) : undefined
                }
              >
                Continue
              </Button>

              <Button
                type="button"
                variant="text"
                onClick={() => navigate("/login")}
                disabled={isSubmitting}
              >
                Back to Sign In
              </Button>
            </>
          ) : (
            <Stack spacing={2.5} sx={{ textAlign: "center" }}>
              <Typography
                id={titleId}
                variant="h1"
                sx={{ fontSize: { xs: 28, sm: 34 } }}
              >
                Check your email
              </Typography>
              <Typography color="text.secondary">
                If an account exists with this email address, we&apos;ve sent
                you a password reset link. Please check your inbox.
              </Typography>

              {errorMessage && <Alert severity="error">{errorMessage}</Alert>}

              <Button
                type="button"
                variant="contained"
                onClick={handleResend}
                disabled={isSubmitting || resendCooldownSeconds > 0}
                fullWidth
              >
                {isSubmitting
                  ? "Sending…"
                  : resendCooldownSeconds > 0
                    ? `Resend Email in ${resendCooldownSeconds}s`
                    : "Resend Email"}
              </Button>

              <Typography variant="body2" color="text.secondary">
                Links can be resent every 60 seconds, up to 5 times per hour.
              </Typography>

              <Button
                type="button"
                variant="text"
                onClick={() => {
                  setStep("email");
                  setAttempted(false);
                  setErrorMessage(null);
                }}
                disabled={isSubmitting}
              >
                Change Email Address
              </Button>

              <Typography variant="body2" color="text.secondary">
                <Link href="/login" sx={{ fontWeight: 600 }}>
                  Back to Sign In
                </Link>
              </Typography>
            </Stack>
          )}
        </Stack>
      </Paper>
    </AuthBackground>
  );
}
