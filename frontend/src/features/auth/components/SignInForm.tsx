import {
  useId,
  useMemo,
  useRef,
  useState,
  type ChangeEvent,
  type MouseEvent,
  type ReactNode,
  type SubmitEvent,
} from "react";
import axios from "axios";

import { type LoginMethod, type LoginFormValues } from "../types/auth.types";

import ArrowForwardRounded from "@mui/icons-material/ArrowForwardRounded";
import GoogleIcon from "@mui/icons-material/Google";
import LockOutlined from "@mui/icons-material/LockOutlined";
import MailOutlineRounded from "@mui/icons-material/MailOutlineRounded";
import PersonOutlineRounded from "@mui/icons-material/PersonOutlineRounded";
import PersonRounded from "@mui/icons-material/PersonRounded";
import VisibilityOffOutlined from "@mui/icons-material/VisibilityOffOutlined";
import VisibilityOutlined from "@mui/icons-material/VisibilityOutlined";
import Alert from "@mui/material/Alert";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import Checkbox from "@mui/material/Checkbox";
import CircularProgress from "@mui/material/CircularProgress";
import Divider from "@mui/material/Divider";
import FormControlLabel from "@mui/material/FormControlLabel";
import IconButton from "@mui/material/IconButton";
import InputAdornment from "@mui/material/InputAdornment";
import Link from "@mui/material/Link";
import Paper from "@mui/material/Paper";
import Stack from "@mui/material/Stack";
import TextField from "@mui/material/TextField";
import ToggleButton from "@mui/material/ToggleButton";
import ToggleButtonGroup from "@mui/material/ToggleButtonGroup";
import Typography from "@mui/material/Typography";
import useMediaQuery from "@mui/material/useMediaQuery";
import { alpha, styled, type SxProps, type Theme } from "@mui/material/styles";

// ==========================================
// Types
// ==========================================

type FormErrors = Partial<Record<"identifier" | "password", string>>;

interface LoginFormProps {
  /** Throw an Error inside onSubmit to show its message in the form */
  onSubmit: (values: LoginFormValues) => Promise<void> | void;
  /** Starts Google OAuth. The Google button renders only when this is passed */
  onGoogleSignIn?: () => Promise<void> | void;
  onContinueWithEmail?: () => void;
  forgotPasswordHref?: string;
  signUpHref?: string;
  initialError?: string | null;
  /** Replace the default brand mark with your own logo */
  logo?: ReactNode;
}

// ==========================================
// Density (fit the card inside the viewport height)
// ==========================================

interface DensityTokens {
  /** spacing units (×8px) unless noted */
  cardPy: number;
  headerGap: number;
  headerMb: number;
  brandScale: number; // multiplier
  titleSize: number; // px
  subtitleSize: number; // px
  subtitleMt: number;
  toggleHeight: number; // px
  toggleMb: number;
  fieldsGap: number;
  labelMb: number;
  controlHeight: number; // px — inputs & buttons
  optionsMt: number;
  checkboxPadding: number;
  actionsMt: number;
  dividerMy: number;
  altGap: number;
  footerMt: number;
}

const DENSITY = {
  comfortable: {
    cardPy: 5,
    headerGap: 3,
    headerMb: 4,
    brandScale: 1,
    titleSize: 38,
    subtitleSize: 16,
    subtitleMt: 1,
    toggleHeight: 48,
    toggleMb: 3,
    fieldsGap: 2.5,
    labelMb: 1,
    controlHeight: 52,
    optionsMt: 1.5,
    checkboxPadding: 1.125,
    actionsMt: 3,
    dividerMy: 3,
    altGap: 1.5,
    footerMt: 3,
  },
  compact: {
    cardPy: 3.5,
    headerGap: 2,
    headerMb: 3,
    brandScale: 0.85,
    titleSize: 32,
    subtitleSize: 15,
    subtitleMt: 0.5,
    toggleHeight: 42,
    toggleMb: 2.5,
    fieldsGap: 2,
    labelMb: 0.75,
    controlHeight: 46,
    optionsMt: 1,
    checkboxPadding: 0.75,
    actionsMt: 2,
    dividerMy: 2,
    altGap: 1.25,
    footerMt: 2,
  },
  tight: {
    cardPy: 2,
    headerGap: 1.5,
    headerMb: 2,
    brandScale: 0.75,
    titleSize: 26,
    subtitleSize: 14,
    subtitleMt: 0.5,
    toggleHeight: 38,
    toggleMb: 2,
    fieldsGap: 1.5,
    labelMb: 0.5,
    controlHeight: 42,
    optionsMt: 1,
    checkboxPadding: 0.5,
    actionsMt: 1.5,
    dividerMy: 1.5,
    altGap: 1,
    footerMt: 1.5,
  },
} as const satisfies Record<string, DensityTokens>;

function useDensity(): DensityTokens {
  const isTight = useMediaQuery("(max-height: 759.98px)", { noSsr: true });
  const isCompact = useMediaQuery("(max-height: 979.98px)", { noSsr: true });

  if (isTight) return DENSITY.tight;
  if (isCompact) return DENSITY.compact;
  return DENSITY.comfortable;
}

// ==========================================
// Validation
// ==========================================

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
const USERNAME_REGEX = /^[a-zA-Z0-9._-]{3,32}$/;

function validate({
  method,
  identifier,
  password,
}: LoginFormValues): FormErrors {
  const errors: FormErrors = {};
  const id = identifier.trim();

  if (!id) {
    errors.identifier =
      method === "email" ? "Email is required" : "Username is required";
  } else if (method === "email" && !EMAIL_REGEX.test(id)) {
    errors.identifier = "Enter a valid email address";
  } else if (method === "username" && !USERNAME_REGEX.test(id)) {
    errors.identifier = "Use 3–32 characters: letters, numbers, . _ -";
  }

  if (!password) {
    errors.password = "Password is required";
  }

  return errors;
}

const getErrorMessage = (error: unknown) => {
  if (axios.isAxiosError(error)) {
    const responseData: unknown = error.response?.data;

    if (typeof responseData === "string" && responseData.trim()) {
      return responseData;
    }

    if (responseData && typeof responseData === "object") {
      const problem = responseData as { detail?: unknown; title?: unknown };
      if (typeof problem.detail === "string" && problem.detail.trim()) {
        return problem.detail;
      }
      if (typeof problem.title === "string" && problem.title.trim()) {
        return problem.title;
      }
    }
  }

  return error instanceof Error && error.message
    ? error.message
    : "Something went wrong. Please try again.";
};

// ==========================================
// Field Config
// ==========================================

const IDENTIFIER_FIELDS = {
  username: {
    label: "Username",
    placeholder: "Enter your username",
    type: "text",
    autoComplete: "username",
    inputMode: "text",
    Icon: PersonOutlineRounded,
  },
  email: {
    label: "Email",
    placeholder: "Enter your email",
    type: "email",
    autoComplete: "email",
    inputMode: "email",
    Icon: MailOutlineRounded,
  },
} as const;

const INITIAL_VALUES: LoginFormValues = {
  method: "username",
  identifier: "",
  password: "",
  rememberMe: false,
};

// ==========================================
// Styled & Style Factories
// ==========================================

const FieldLabel = styled("label")(({ theme }) => ({
  ...theme.typography.body1,
  display: "block",
  fontWeight: 500,
  color: theme.palette.text.primary,
}));

const BrandSvg = styled("svg")(({ theme }) => ({
  flexShrink: 0,
  color: theme.palette.primary.main,
}));

const getFieldSx = (height: number): SxProps<Theme> => ({
  "& .MuiOutlinedInput-root": { height },
  "& .MuiOutlinedInput-input": { py: 0, height: "100%" },
  "& .MuiInputAdornment-positionStart .MuiSvgIcon-root": {
    color: "text.secondary",
    fontSize: 20,
  },
});

/** Neutral outlined button used by OAuth / alternative sign-in */
const getAltButtonSx =
  (height: number): SxProps<Theme> =>
  (theme) => ({
    height,
    fontSize: 16,
    fontWeight: 600,
    color: theme.palette.text.primary,
    borderColor: theme.palette.divider,
    bgcolor: theme.palette.background.paper,
    "&:hover": {
      borderColor: theme.palette.text.secondary,
      bgcolor: theme.palette.action.hover,
    },
    "& .MuiButton-startIcon > *:nth-of-type(1)": { fontSize: 20 },
  });

function BrandMark({ scale }: { scale: number }) {
  return (
    <BrandSvg
      viewBox="0 0 72 44"
      aria-hidden="true"
      focusable="false"
      sx={{ width: 72 * scale, height: 44 * scale }}
    >
      <rect x="0" y="13" width="7" height="18" rx="2.5" fill="currentColor" />
      <rect x="9" y="4" width="11" height="36" rx="3.5" fill="currentColor" />
      <rect x="20" y="19" width="32" height="6" rx="2" fill="currentColor" />
      <rect x="52" y="4" width="11" height="36" rx="3.5" fill="currentColor" />
      <rect x="65" y="13" width="7" height="18" rx="2.5" fill="currentColor" />
    </BrandSvg>
  );
}

const preventMouseDown = (event: MouseEvent<HTMLButtonElement>) =>
  event.preventDefault();

// ==========================================
// Component
// ==========================================

export default function LoginForm({
  onSubmit,
  onGoogleSignIn,
  onContinueWithEmail,
  forgotPasswordHref = "/forgot-password",
  signUpHref = "/register",
  initialError = null,
  logo,
}: LoginFormProps) {
  const d = useDensity();

  const [values, setValues] = useState<LoginFormValues>(INITIAL_VALUES);
  const [showPassword, setShowPassword] = useState(false);
  const [submitAttempted, setSubmitAttempted] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isGoogleLoading, setIsGoogleLoading] = useState(false);
  const [serverError, setServerError] = useState<string | null>(initialError);

  const identifierRef = useRef<HTMLInputElement>(null);
  const passwordRef = useRef<HTMLInputElement>(null);

  const titleId = useId();
  const identifierId = useId();
  const passwordId = useId();

  const errors = useMemo(() => validate(values), [values]);
  const visibleErrors: FormErrors = submitAttempted ? errors : {};

  const fieldSx = useMemo(() => getFieldSx(d.controlHeight), [d.controlHeight]);
  const altButtonSx = useMemo(
    () => getAltButtonSx(d.controlHeight),
    [d.controlHeight],
  );

  const isBusy = isSubmitting || isGoogleLoading;
  const hasAlternatives = Boolean(onGoogleSignIn || onContinueWithEmail);

  const field = IDENTIFIER_FIELDS[values.method];
  const FieldIcon = field.Icon;

  // ---------- Handlers ----------

  const handleMethodChange = (
    _: MouseEvent<HTMLElement>,
    next: LoginMethod | null,
  ) => {
    if (!next || next === values.method) return;
    setValues((prev) => ({ ...prev, method: next, identifier: "" }));
    setSubmitAttempted(false);
    setServerError(null);
  };

  const handleTextChange =
    (key: "identifier" | "password") =>
    (event: ChangeEvent<HTMLInputElement>) => {
      const { value } = event.target;
      setValues((prev) => ({ ...prev, [key]: value }));
      if (serverError) setServerError(null);
    };

  const handleRememberChange = (event: ChangeEvent<HTMLInputElement>) => {
    const { checked } = event.target;
    setValues((prev) => ({ ...prev, rememberMe: checked }));
  };

  const handleSubmit = async (event: SubmitEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (isBusy) return;

    setSubmitAttempted(true);
    setServerError(null);

    if (errors.identifier) {
      identifierRef.current?.focus();
      return;
    }
    if (errors.password) {
      passwordRef.current?.focus();
      return;
    }

    setIsSubmitting(true);
    try {
      await onSubmit({ ...values, identifier: values.identifier.trim() });
    } catch (error) {
      setServerError(getErrorMessage(error));
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleGoogleSignIn = async () => {
    if (!onGoogleSignIn || isBusy) return;

    setServerError(null);
    setIsGoogleLoading(true);
    try {
      await onGoogleSignIn();
    } catch (error) {
      setServerError(getErrorMessage(error));
    } finally {
      setIsGoogleLoading(false);
    }
  };

  // ---------- Render ----------

  return (
    <Paper
      component="form"
      noValidate
      onSubmit={handleSubmit}
      elevation={0}
      aria-labelledby={titleId}
      aria-busy={isBusy}
      sx={(theme) => {
        const isLight = theme.palette.mode === "light";
        return {
          width: "100%",
          maxWidth: 520,
          px: { xs: 3, sm: 6 },
          py: d.cardPy,
          borderRadius: 4,
          border: `1px solid ${theme.palette.divider}`,
          bgcolor: alpha(theme.palette.background.paper, isLight ? 0.92 : 0.85),
          backdropFilter: "blur(12px)",
          boxShadow: isLight
            ? "0 24px 56px -16px rgba(15, 23, 42, 0.16)"
            : "0 24px 56px -16px rgba(0, 0, 0, 0.7)",
        };
      }}
    >
      {/* ================= Header ================= */}
      <Stack
        spacing={d.headerGap}
        sx={{ alignItems: "center", mb: d.headerMb }}
      >
        <Stack direction="row" spacing={2} sx={{ alignItems: "center" }}>
          {logo ?? <BrandMark scale={d.brandScale} />}
          <Divider orientation="vertical" flexItem />
          <Box>
            <Typography
              component="span"
              sx={{
                display: "block",
                fontSize: 26 * d.brandScale,
                fontWeight: 800,
                lineHeight: 1.05,
                letterSpacing: "0.02em",
                color: "text.primary",
              }}
            >
              GYM
            </Typography>
            <Typography
              component="span"
              sx={{
                display: "block",
                fontSize: 20 * d.brandScale,
                fontWeight: 700,
                lineHeight: 1.15,
                color: "text.secondary",
              }}
            >
              Management
            </Typography>
          </Box>
        </Stack>

        <Box sx={{ textAlign: "center" }}>
          <Typography
            id={titleId}
            variant="h1"
            sx={{
              fontSize: { xs: Math.min(d.titleSize, 30), sm: d.titleSize },
              fontWeight: 800,
              letterSpacing: "-0.02em",
              lineHeight: 1.15,
            }}
          >
            Welcome back
          </Typography>
          <Typography
            sx={{
              mt: d.subtitleMt,
              fontSize: d.subtitleSize,
              color: "text.secondary",
            }}
          >
            Sign in to manage your gym.
          </Typography>
        </Box>
      </Stack>

      {/* ================= Method Toggle ================= */}
      <ToggleButtonGroup
        exclusive
        fullWidth
        value={values.method}
        onChange={handleMethodChange}
        disabled={isBusy}
        aria-label="Sign in method"
        sx={(theme) => ({
          mb: d.toggleMb,
          p: 0.5,
          gap: 0.5,
          border: `1px solid ${theme.palette.divider}`,
          borderRadius: 2,

          "& .MuiToggleButtonGroup-grouped": {
            m: "0 !important",
            border: "1px solid transparent !important",
            borderRadius: "8px !important",
            height: d.toggleHeight,
            py: 0,
            gap: 1,
            fontSize: 15,
            fontWeight: 500,
            textTransform: "none",
            color: theme.palette.text.primary,
            "&:hover": { bgcolor: theme.palette.action.hover },
          },

          "& .MuiToggleButtonGroup-grouped.Mui-selected, & .MuiToggleButtonGroup-grouped.Mui-selected:hover":
            {
              bgcolor: alpha(
                theme.palette.primary.main,
                theme.palette.mode === "light" ? 0.18 : 0.14,
              ),
              borderColor: `${theme.palette.primary.main} !important`,
              color: theme.palette.text.primary,
              fontWeight: 600,
            },
        })}
      >
        <ToggleButton value="username">
          <PersonRounded fontSize="small" />
          Username
        </ToggleButton>
        <ToggleButton value="email">
          <MailOutlineRounded fontSize="small" />
          Email
        </ToggleButton>
      </ToggleButtonGroup>

      {/* ================= Fields ================= */}
      <Stack spacing={d.fieldsGap}>
        <Box>
          <FieldLabel htmlFor={identifierId} sx={{ mb: d.labelMb }}>
            {field.label}
          </FieldLabel>
          <TextField
            id={identifierId}
            name={values.method}
            type={field.type}
            value={values.identifier}
            onChange={handleTextChange("identifier")}
            placeholder={field.placeholder}
            autoComplete={field.autoComplete}
            inputRef={identifierRef}
            disabled={isBusy}
            error={Boolean(visibleErrors.identifier)}
            helperText={visibleErrors.identifier}
            fullWidth
            sx={fieldSx}
            slotProps={{
              input: {
                startAdornment: (
                  <InputAdornment position="start">
                    <FieldIcon />
                  </InputAdornment>
                ),
              },
              htmlInput: {
                inputMode: field.inputMode,
                autoCapitalize: "none",
                autoCorrect: "off",
                spellCheck: false,
              },
            }}
          />
        </Box>

        <Box>
          <FieldLabel htmlFor={passwordId} sx={{ mb: d.labelMb }}>
            Password
          </FieldLabel>
          <TextField
            id={passwordId}
            name="password"
            type={showPassword ? "text" : "password"}
            value={values.password}
            onChange={handleTextChange("password")}
            placeholder="Enter your password"
            autoComplete="current-password"
            inputRef={passwordRef}
            disabled={isBusy}
            error={Boolean(visibleErrors.password)}
            helperText={visibleErrors.password}
            fullWidth
            sx={fieldSx}
            slotProps={{
              input: {
                startAdornment: (
                  <InputAdornment position="start">
                    <LockOutlined />
                  </InputAdornment>
                ),
                endAdornment: (
                  <InputAdornment position="end">
                    <IconButton
                      edge="end"
                      size="small"
                      onClick={() => setShowPassword((prev) => !prev)}
                      onMouseDown={preventMouseDown}
                      aria-label={
                        showPassword ? "Hide password" : "Show password"
                      }
                      disabled={isBusy}
                    >
                      {showPassword ? (
                        <VisibilityOutlined />
                      ) : (
                        <VisibilityOffOutlined />
                      )}
                    </IconButton>
                  </InputAdornment>
                ),
              },
            }}
          />
        </Box>
      </Stack>

      {/* ================= Options ================= */}
      <Stack
        direction="row"
        sx={{
          alignItems: "center",
          justifyContent: "space-between",
          mt: d.optionsMt,
        }}
      >
        <FormControlLabel
          control={
            <Checkbox
              checked={values.rememberMe}
              onChange={handleRememberChange}
              disabled={isBusy}
              sx={{ p: d.checkboxPadding }}
            />
          }
          label="Remember me"
          sx={{ "& .MuiFormControlLabel-label": { fontWeight: 500 } }}
        />
        <Link
          href={forgotPasswordHref}
          variant="body2"
          sx={{ fontWeight: 600 }}
        >
          Forgot password?
        </Link>
      </Stack>

      {serverError && (
        <Alert severity="error" sx={{ mt: d.optionsMt }}>
          {serverError}
        </Alert>
      )}

      {/* ================= Submit ================= */}
      <Button
        type="submit"
        variant="contained"
        fullWidth
        size="large"
        disabled={isBusy}
        endIcon={isSubmitting ? undefined : <ArrowForwardRounded />}
        sx={(theme) => ({
          mt: d.actionsMt,
          height: d.controlHeight,
          fontSize: 16,
          fontWeight: 700,
          "&.Mui-disabled": {
            bgcolor: theme.palette.primary.main,
            color: theme.palette.primary.contrastText,
            opacity: 0.7,
          },
        })}
      >
        {isSubmitting ? (
          <CircularProgress size={22} color="inherit" aria-label="Signing in" />
        ) : (
          "Sign in"
        )}
      </Button>

      {/* ================= Alternatives ================= */}
      {hasAlternatives && (
        <>
          <Divider
            sx={{
              my: d.dividerMy,
              fontSize: 13,
              fontWeight: 500,
              color: "text.secondary",
            }}
          >
            OR
          </Divider>

          <Stack spacing={d.altGap}>
            {onGoogleSignIn && (
              <Button
                type="button"
                variant="outlined"
                color="inherit"
                fullWidth
                size="large"
                onClick={handleGoogleSignIn}
                disabled={isBusy}
                startIcon={
                  isGoogleLoading ? (
                    <CircularProgress size={20} color="inherit" />
                  ) : (
                    <GoogleIcon />
                  )
                }
                sx={altButtonSx}
              >
                {isGoogleLoading
                  ? "Redirecting to Google…"
                  : "Continue with Google"}
              </Button>
            )}

            {onContinueWithEmail && (
              <Button
                type="button"
                variant="outlined"
                color="inherit"
                fullWidth
                size="large"
                onClick={onContinueWithEmail}
                disabled={isBusy}
                startIcon={<MailOutlineRounded />}
                sx={altButtonSx}
              >
                Continue with email
              </Button>
            )}
          </Stack>
        </>
      )}

      {/* ================= Footer ================= */}
      <Typography
        variant="body2"
        sx={{
          mt: d.footerMt,
          textAlign: "center",
          fontSize: 14,
          color: "text.secondary",
        }}
      >
        Don&apos;t have an account?{" "}
        <Link href={signUpHref} underline="always" sx={{ fontWeight: 600 }}>
          Create account
        </Link>
      </Typography>

      <Stack
        component="nav"
        aria-label="Legal links"
        direction="row"
        spacing={2}
        sx={{
          mt: 1.5,
          justifyContent: "center",
          alignItems: "center",
          flexWrap: "wrap",
        }}
      >
        <Link
          href="/privacy-policy"
          variant="caption"
          color="text.secondary"
          underline="hover"
        >
          Privacy Policy
        </Link>
        <Typography
          component="span"
          variant="caption"
          color="text.disabled"
          aria-hidden="true"
        >
          &bull;
        </Typography>
        <Link
          href="/terms-of-service"
          variant="caption"
          color="text.secondary"
          underline="hover"
        >
          Terms of Service
        </Link>
      </Stack>
    </Paper>
  );
}
