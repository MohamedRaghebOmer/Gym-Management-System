import { useId, useState, type SubmitEvent } from "react";
import VisibilityOffOutlined from "@mui/icons-material/VisibilityOffOutlined";
import VisibilityOutlined from "@mui/icons-material/VisibilityOutlined";
import Alert from "@mui/material/Alert";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import Checkbox from "@mui/material/Checkbox";
import CircularProgress from "@mui/material/CircularProgress";
import FormControlLabel from "@mui/material/FormControlLabel";
import IconButton from "@mui/material/IconButton";
import InputAdornment from "@mui/material/InputAdornment";
import Link from "@mui/material/Link";
import Paper from "@mui/material/Paper";
import Stack from "@mui/material/Stack";
import TextField from "@mui/material/TextField";
import Typography from "@mui/material/Typography";
import axios from "axios";

interface StartRegistrationFormProps {
  initialEmail?: string;
  onSubmitEmail: (email: string) => Promise<{ requiresPassword: boolean }>;
  onSubmitPassword: (values: {
    email: string;
    password: string;
    rememberMe: boolean;
  }) => Promise<void>;
}

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;

function getErrorMessage(error: unknown, fallback: string): string {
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

  return error instanceof Error && error.message ? error.message : fallback;
}

export default function StartRegistrationForm({
  initialEmail = "",
  onSubmitEmail,
  onSubmitPassword,
}: StartRegistrationFormProps) {
  const titleId = useId();
  const [step, setStep] = useState<"email" | "password">("email");
  const [email, setEmail] = useState(initialEmail);
  const [password, setPassword] = useState("");
  const [rememberMe, setRememberMe] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [attempted, setAttempted] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  const normalizedEmail = email.trim();
  const emailError =
    step === "email" && attempted
      ? !normalizedEmail
        ? "Email address is required"
        : normalizedEmail.length > 254 || !EMAIL_REGEX.test(normalizedEmail)
          ? "Enter a valid email address"
          : ""
      : "";
  const passwordError =
    step === "password" && attempted && !password ? "Password is required" : "";

  const handleEmailSubmit = async (event: SubmitEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (isSubmitting) return;

    setAttempted(true);
    setErrorMessage(null);
    if (
      !normalizedEmail ||
      normalizedEmail.length > 254 ||
      !EMAIL_REGEX.test(normalizedEmail)
    ) {
      return;
    }

    setIsSubmitting(true);
    try {
      const result = await onSubmitEmail(normalizedEmail);
      if (result.requiresPassword) {
        setEmail(normalizedEmail);
        setPassword("");
        setAttempted(false);
        setErrorMessage(null);
        setStep("password");
      }
    } catch (error) {
      setErrorMessage(
        getErrorMessage(
          error,
          "We couldn't start registration right now. Please try again.",
        ),
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  const handlePasswordSubmit = async (event: SubmitEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (isSubmitting) return;

    setAttempted(true);
    setErrorMessage(null);
    if (!password) return;

    setIsSubmitting(true);
    try {
      await onSubmitPassword({
        email: normalizedEmail,
        password,
        rememberMe,
      });
    } catch (error) {
      setErrorMessage(
        getErrorMessage(error, "Invalid email or password. Please try again."),
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleChangeEmail = () => {
    if (isSubmitting) return;
    setStep("email");
    setPassword("");
    setAttempted(false);
    setErrorMessage(null);
  };

  return (
    <Paper
      component="form"
      noValidate
      onSubmit={step === "email" ? handleEmailSubmit : handlePasswordSubmit}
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
        <Box sx={{ textAlign: "center" }}>
          <Typography
            id={titleId}
            variant="h1"
            sx={{ fontSize: { xs: 30, sm: 38 } }}
          >
            {step === "email" ? "Continue with email" : "Enter your password"}
          </Typography>
          <Typography sx={{ mt: 0.5, color: "text.secondary" }}>
            {step === "email"
              ? "We'll sign you in if your email is verified, or send a verification link."
              : "Sign in to your existing account to continue."}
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
          helperText={
            step === "email"
              ? emailError || "Use an address you can access."
              : "Verified account email"
          }
          autoComplete="email"
          fullWidth
          disabled={isSubmitting}
          autoFocus={step === "email"}
          slotProps={
            step === "password" ? { input: { readOnly: true } } : undefined
          }
        />

        {step === "password" && (
          <>
            <TextField
              label="Password"
              type={showPassword ? "text" : "password"}
              required
              value={password}
              onChange={(event) => {
                setPassword(event.target.value);
                setErrorMessage(null);
              }}
              error={Boolean(passwordError)}
              helperText={passwordError || undefined}
              autoComplete="current-password"
              fullWidth
              disabled={isSubmitting}
              autoFocus
              slotProps={{
                input: {
                  endAdornment: (
                    <InputAdornment position="end">
                      <IconButton
                        aria-label={
                          showPassword ? "Hide password" : "Show password"
                        }
                        onClick={() => setShowPassword((prev) => !prev)}
                        onMouseDown={(event) => event.preventDefault()}
                        edge="end"
                      >
                        {showPassword ? (
                          <VisibilityOffOutlined />
                        ) : (
                          <VisibilityOutlined />
                        )}
                      </IconButton>
                    </InputAdornment>
                  ),
                },
              }}
            />

            <Stack
              direction="row"
              sx={{ alignItems: "center", justifyContent: "space-between" }}
            >
              <FormControlLabel
                control={
                  <Checkbox
                    checked={rememberMe}
                    onChange={(event) => setRememberMe(event.target.checked)}
                    disabled={isSubmitting}
                  />
                }
                label="Remember me"
              />
              <Link href="/forgot-password" variant="body2">
                Forgot password?
              </Link>
            </Stack>
          </>
        )}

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
          {step === "email" ? "Continue" : "Sign in"}
        </Button>

        {step === "password" ? (
          <Button
            type="button"
            variant="text"
            onClick={handleChangeEmail}
            disabled={isSubmitting}
          >
            Change email address
          </Button>
        ) : (
          <Typography
            variant="body2"
            sx={{ textAlign: "center", color: "text.secondary" }}
          >
            Already have an account?{" "}
            <Link href="/login" sx={{ fontWeight: 600 }}>
              Sign in
            </Link>
          </Typography>
        )}
      </Stack>
    </Paper>
  );
}
