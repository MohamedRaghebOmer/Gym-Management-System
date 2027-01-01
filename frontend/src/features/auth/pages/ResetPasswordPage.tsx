import { useEffect, useId, useRef, useState, type SubmitEvent } from "react";
import { Navigate, useLocation, useNavigate } from "react-router";
import VisibilityOffOutlined from "@mui/icons-material/VisibilityOffOutlined";
import VisibilityOutlined from "@mui/icons-material/VisibilityOutlined";
import Alert from "@mui/material/Alert";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import CircularProgress from "@mui/material/CircularProgress";
import IconButton from "@mui/material/IconButton";
import InputAdornment from "@mui/material/InputAdornment";
import Paper from "@mui/material/Paper";
import Stack from "@mui/material/Stack";
import TextField from "@mui/material/TextField";
import Typography from "@mui/material/Typography";
import axios from "axios";
import Loading from "../../../components/Loading";
import ThemeToggle from "../../../components/ThemeToggle";
import AuthBackground from "../components/AuthBackground";
import { resetPassword, validateResetPasswordToken } from "../api/auth.api";
import { useAuth } from "../hooks/useAuth";

type ResetState = "validating" | "invalid" | "ready" | "success";

const RESET_TOKEN_SESSION_KEY = "gym-password-reset-token";
const PASSWORD_MIN_LENGTH = 15;
const PASSWORD_MAX_LENGTH = 128;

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

  return fallback;
}

export default function ResetPasswordPage() {
  const titleId = useId();
  const location = useLocation();
  const navigate = useNavigate();
  const { isAuthenticated, isLoading } = useAuth();
  const validationStarted = useRef(false);

  const [token, setToken] = useState<string>(() => {
    const urlToken = new URLSearchParams(location.search).get("token")?.trim();
    if (urlToken) {
      window.sessionStorage.setItem(RESET_TOKEN_SESSION_KEY, urlToken);
      return urlToken;
    }

    return window.sessionStorage.getItem(RESET_TOKEN_SESSION_KEY) ?? "";
  });

  const [state, setState] = useState<ResetState>(
    token ? "validating" : "invalid",
  );
  const [newPassword, setNewPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [showNewPassword, setShowNewPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [attempted, setAttempted] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(
    token
      ? null
      : "The password reset link is invalid or has expired. Request a new link and try again.",
  );

  useEffect(() => {
    if (location.search.includes("token=")) {
      navigate("/reset-password", { replace: true });
    }
  }, [location.search, navigate]);

  useEffect(() => {
    if (!token || validationStarted.current) return;
    validationStarted.current = true;

    void validateResetPasswordToken(token)
      .then(() => {
        setState("ready");
      })
      .catch((error: unknown) => {
        window.sessionStorage.removeItem(RESET_TOKEN_SESSION_KEY);
        setToken("");
        setErrorMessage(
          getErrorMessage(
            error,
            "The password reset link is invalid or has expired. Request a new link and try again.",
          ),
        );
        setState("invalid");
      });
  }, [token]);

  if (isLoading) return <Loading />;
  if (isAuthenticated) return <Navigate to="/dashboard" replace />;

  const newPasswordError = attempted
    ? !newPassword
      ? "New password is required"
      : [...newPassword].length < PASSWORD_MIN_LENGTH
        ? `Password must be at least ${PASSWORD_MIN_LENGTH} characters long`
        : [...newPassword].length > PASSWORD_MAX_LENGTH
          ? `Password cannot exceed ${PASSWORD_MAX_LENGTH} characters`
          : ""
    : "";

  const confirmPasswordError = attempted
    ? !confirmPassword
      ? "Please confirm your new password"
      : confirmPassword !== newPassword
        ? "Passwords do not match"
        : ""
    : "";

  const handleSubmit = async (event: SubmitEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (isSubmitting || state !== "ready") return;

    setAttempted(true);
    setErrorMessage(null);

    const passwordLength = [...newPassword].length;
    if (
      !newPassword ||
      passwordLength < PASSWORD_MIN_LENGTH ||
      passwordLength > PASSWORD_MAX_LENGTH ||
      confirmPassword !== newPassword
    ) {
      return;
    }

    setIsSubmitting(true);
    try {
      await resetPassword(token, newPassword);
      window.sessionStorage.removeItem(RESET_TOKEN_SESSION_KEY);
      setToken("");
      setNewPassword("");
      setConfirmPassword("");
      setState("success");
    } catch (error) {
      const message = getErrorMessage(
        error,
        "We couldn't reset your password right now. Please try again.",
      );
      setErrorMessage(message);

      if (
        axios.isAxiosError(error) &&
        error.response?.status === 400 &&
        message.toLowerCase().includes("invalid or has expired")
      ) {
        window.sessionStorage.removeItem(RESET_TOKEN_SESSION_KEY);
        setToken("");
        setState("invalid");
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <AuthBackground>
      <Box sx={{ position: "fixed", top: 16, right: 16, zIndex: 10 }}>
        <ThemeToggle />
      </Box>

      <Paper
        component={state === "ready" ? "form" : "div"}
        noValidate
        onSubmit={state === "ready" ? handleSubmit : undefined}
        elevation={0}
        aria-labelledby={titleId}
        aria-busy={isSubmitting || state === "validating"}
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
        {state === "validating" && (
          <Stack spacing={2.5} sx={{ alignItems: "center", textAlign: "center" }}>
            <CircularProgress aria-label="Validating reset link" />
            <Typography id={titleId} variant="h2">
              Validating reset link
            </Typography>
            <Typography color="text.secondary">
              Please wait while we verify your password reset link.
            </Typography>
          </Stack>
        )}

        {state === "invalid" && (
          <Stack spacing={2.5} sx={{ textAlign: "center" }}>
            <Typography id={titleId} variant="h2">
              Reset link invalid or expired
            </Typography>
            {errorMessage && <Alert severity="error">{errorMessage}</Alert>}
            <Button
              type="button"
              variant="contained"
              onClick={() => navigate("/forgot-password", { replace: true })}
              fullWidth
            >
              Request a new reset link
            </Button>
            <Button
              type="button"
              variant="text"
              onClick={() => navigate("/login", { replace: true })}
            >
              Back to Sign In
            </Button>
          </Stack>
        )}

        {state === "ready" && (
          <Stack spacing={2.5}>
            <Box sx={{ textAlign: "center" }}>
              <Typography
                id={titleId}
                variant="h1"
                sx={{ fontSize: { xs: 28, sm: 34 } }}
              >
                Reset your password
              </Typography>
              <Typography sx={{ mt: 0.5, color: "text.secondary" }}>
                Choose a strong password of at least {PASSWORD_MIN_LENGTH}{" "}
                characters.
              </Typography>
            </Box>

            <TextField
              label="New Password"
              type={showNewPassword ? "text" : "password"}
              required
              value={newPassword}
              onChange={(event) => {
                setNewPassword(event.target.value);
                setErrorMessage(null);
              }}
              error={Boolean(newPasswordError)}
              helperText={
                newPasswordError ||
                `Use ${PASSWORD_MIN_LENGTH}–${PASSWORD_MAX_LENGTH} characters.`
              }
              autoComplete="new-password"
              fullWidth
              disabled={isSubmitting}
              autoFocus
              slotProps={{
                input: {
                  endAdornment: (
                    <InputAdornment position="end">
                      <IconButton
                        aria-label={
                          showNewPassword ? "Hide password" : "Show password"
                        }
                        onClick={() => setShowNewPassword((prev) => !prev)}
                        onMouseDown={(event) => event.preventDefault()}
                        edge="end"
                      >
                        {showNewPassword ? (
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

            <TextField
              label="Confirm New Password"
              type={showConfirmPassword ? "text" : "password"}
              required
              value={confirmPassword}
              onChange={(event) => {
                setConfirmPassword(event.target.value);
                setErrorMessage(null);
              }}
              error={Boolean(confirmPasswordError)}
              helperText={confirmPasswordError || undefined}
              autoComplete="new-password"
              fullWidth
              disabled={isSubmitting}
              slotProps={{
                input: {
                  endAdornment: (
                    <InputAdornment position="end">
                      <IconButton
                        aria-label={
                          showConfirmPassword
                            ? "Hide confirm password"
                            : "Show confirm password"
                        }
                        onClick={() => setShowConfirmPassword((prev) => !prev)}
                        onMouseDown={(event) => event.preventDefault()}
                        edge="end"
                      >
                        {showConfirmPassword ? (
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
              Reset Password
            </Button>
          </Stack>
        )}

        {state === "success" && (
          <Stack spacing={2.5} sx={{ textAlign: "center" }}>
            <Typography id={titleId} variant="h2">
              Password Reset Successful
            </Typography>
            <Typography color="text.secondary">
              Your password has been successfully reset. You can now sign in
              using your new password.
            </Typography>
            <Button
              type="button"
              variant="contained"
              onClick={() => navigate("/login", { replace: true })}
              fullWidth
            >
              Back to Sign In
            </Button>
          </Stack>
        )}
      </Paper>
    </AuthBackground>
  );
}
