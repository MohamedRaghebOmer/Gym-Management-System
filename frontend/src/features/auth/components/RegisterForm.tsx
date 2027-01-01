import {
  useId,
  useMemo,
  useRef,
  useState,
  type ChangeEvent,
  type MouseEvent,
  type SubmitEvent,
} from "react";
import ArrowBackRounded from "@mui/icons-material/ArrowBackRounded";
import ArrowForwardRounded from "@mui/icons-material/ArrowForwardRounded";
import VisibilityOffOutlined from "@mui/icons-material/VisibilityOffOutlined";
import VisibilityOutlined from "@mui/icons-material/VisibilityOutlined";
import Alert from "@mui/material/Alert";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import Checkbox from "@mui/material/Checkbox";
import CircularProgress from "@mui/material/CircularProgress";
import FormControlLabel from "@mui/material/FormControlLabel";
import FormHelperText from "@mui/material/FormHelperText";
import IconButton from "@mui/material/IconButton";
import InputAdornment from "@mui/material/InputAdornment";
import Link from "@mui/material/Link";
import MenuItem from "@mui/material/MenuItem";
import Paper from "@mui/material/Paper";
import Select, { type SelectChangeEvent } from "@mui/material/Select";
import Stack from "@mui/material/Stack";
import TextField from "@mui/material/TextField";
import Typography from "@mui/material/Typography";
import axios from "axios";
import { alpha } from "@mui/material/styles";
import type { RegisterRequest } from "../types/auth.types";
import { Gender } from "../../../types/types";

interface RegisterFormProps {
  email: string;
  registrationToken: string;
  onSubmit: (values: RegisterRequest) => Promise<void> | void;
}

type FieldName =
  | "fullName"
  | "phone"
  | "email"
  | "dateOfBirth"
  | "gender"
  | "address"
  | "username"
  | "password"
  | "confirmPassword"
  | "terms";

type FormErrors = Partial<Record<FieldName, string>>;

interface RegisterFormValues {
  fullName: string;
  phone: string;
  email: string;
  dateOfBirth: string;
  gender: Gender;
  address: string;
  username: string;
  password: string;
  confirmPassword: string;
  terms: boolean;
}

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

interface CountryCodeOption {
  code: string;
  dialCode: string;
  label: string;
}

const COUNTRY_CODES: CountryCodeOption[] = [
  { code: "EG", dialCode: "+20", label: "Egypt" },
  { code: "SA", dialCode: "+966", label: "Saudi Arabia" },
  { code: "AE", dialCode: "+971", label: "United Arab Emirates" },
  { code: "KW", dialCode: "+965", label: "Kuwait" },
  { code: "QA", dialCode: "+974", label: "Qatar" },
  { code: "BH", dialCode: "+973", label: "Bahrain" },
  { code: "OM", dialCode: "+968", label: "Oman" },
  { code: "JO", dialCode: "+962", label: "Jordan" },
  { code: "LB", dialCode: "+961", label: "Lebanon" },
  { code: "IQ", dialCode: "+964", label: "Iraq" },
  { code: "PS", dialCode: "+970", label: "Palestine" },
  { code: "MA", dialCode: "+212", label: "Morocco" },
  { code: "DZ", dialCode: "+213", label: "Algeria" },
  { code: "TN", dialCode: "+216", label: "Tunisia" },
  { code: "LY", dialCode: "+218", label: "Libya" },
  { code: "SD", dialCode: "+249", label: "Sudan" },
  { code: "US", dialCode: "+1", label: "United States" },
  { code: "CA", dialCode: "+1", label: "Canada" },
  { code: "GB", dialCode: "+44", label: "United Kingdom" },
  { code: "DE", dialCode: "+49", label: "Germany" },
  { code: "FR", dialCode: "+33", label: "France" },
  { code: "IT", dialCode: "+39", label: "Italy" },
  { code: "ES", dialCode: "+34", label: "Spain" },
  { code: "NL", dialCode: "+31", label: "Netherlands" },
  { code: "BE", dialCode: "+32", label: "Belgium" },
  { code: "CH", dialCode: "+41", label: "Switzerland" },
  { code: "SE", dialCode: "+46", label: "Sweden" },
  { code: "NO", dialCode: "+47", label: "Norway" },
  { code: "TR", dialCode: "+90", label: "Turkey" },
  { code: "IN", dialCode: "+91", label: "India" },
  { code: "PK", dialCode: "+92", label: "Pakistan" },
  { code: "CN", dialCode: "+86", label: "China" },
  { code: "JP", dialCode: "+81", label: "Japan" },
  { code: "KR", dialCode: "+82", label: "South Korea" },
  { code: "AU", dialCode: "+61", label: "Australia" },
  { code: "NZ", dialCode: "+64", label: "New Zealand" },
  { code: "BR", dialCode: "+55", label: "Brazil" },
  { code: "MX", dialCode: "+52", label: "Mexico" },
  { code: "ZA", dialCode: "+27", label: "South Africa" },
  { code: "NG", dialCode: "+234", label: "Nigeria" },
];

const DEFAULT_COUNTRY = COUNTRY_CODES[0];

function buildFullPhone(dialCode: string, nationalNumber: string): string {
  const digits = nationalNumber.replace(/\D/g, "").replace(/^0+/, "");
  return digits ? `${dialCode}${digits}` : "";
}

const INITIAL_VALUES: RegisterFormValues = {
  fullName: "",
  phone: "",
  email: "",
  dateOfBirth: "",
  gender: Gender.Male,
  address: "",
  username: "",
  password: "",
  confirmPassword: "",
  terms: false,
};

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
const USERNAME_REGEX = /^[a-zA-Z0-9_]+$/;
const PHONE_REGEX = /^\+[1-9]\d{7,14}$/;

function unicodeLength(value: string): number {
  return Array.from(value).length;
}

function validateStepOne(values: RegisterFormValues): FormErrors {
  const errors: FormErrors = {};
  const fullName = values.fullName.trim();
  const phone = values.phone.trim();

  if (!fullName) errors.fullName = "Full name is required";
  else if (fullName.length < 2)
    errors.fullName = "Full name must be at least 2 characters";
  else if (fullName.length > 100)
    errors.fullName = "Full name cannot exceed 100 characters";

  if (!phone) errors.phone = "Phone number is required";
  else if (!PHONE_REGEX.test(phone)) {
    errors.phone = "Enter a valid phone number";
  }

  if (!values.email.trim()) {
    errors.email = "Email is required";
  } else if (values.email.trim().length > 320) {
    errors.email = "Email cannot exceed 320 characters";
  } else if (!EMAIL_REGEX.test(values.email.trim())) {
    errors.email = "Enter a valid email address";
  }

  if (!values.dateOfBirth) {
    errors.dateOfBirth = "Date of birth is required";
  } else {
    const dob = new Date(`${values.dateOfBirth}T00:00:00`);
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const oldest = new Date(today);
    oldest.setFullYear(oldest.getFullYear() - 120);

    if (Number.isNaN(dob.getTime())) errors.dateOfBirth = "Enter a valid date";
    else if (dob > today)
      errors.dateOfBirth = "Date of birth cannot be in the future";
    else if (dob < oldest)
      errors.dateOfBirth = "Date of birth cannot be more than 120 years ago";
  }

  if (values.gender === undefined || values.gender === null) {
    errors.gender = "Gender is required";
  }

  if (values.address.trim().length > 200) {
    errors.address = "Address cannot exceed 200 characters";
  }

  return errors;
}

function validateStepTwo(values: RegisterFormValues): FormErrors {
  const errors: FormErrors = {};
  const username = values.username.trim();

  if (!username) errors.username = "Username is required";
  else if (username.length < 3)
    errors.username = "Username must be at least 3 characters";
  else if (username.length > 30)
    errors.username = "Username cannot exceed 30 characters";
  else if (!USERNAME_REGEX.test(username)) {
    errors.username = "Use letters, numbers, and underscores only";
  }

  const passwordLength = unicodeLength(values.password);
  if (!values.password) errors.password = "Password is required";
  else if (passwordLength < 15)
    errors.password = "Password must be at least 15 characters";
  else if (passwordLength > 128)
    errors.password = "Password cannot exceed 128 characters";

  if (!values.confirmPassword) {
    errors.confirmPassword = "Confirm your password";
  } else if (values.confirmPassword !== values.password) {
    errors.confirmPassword = "Passwords do not match";
  }

  if (!values.terms) errors.terms = "You must accept the Terms & Conditions";

  return errors;
}

function mapFieldFromErrorKey(key: string): FieldName | null {
  const normalized = key.toLowerCase();
  if (normalized.includes("email")) return "email";
  if (normalized.includes("fullname") || normalized.includes("full_name"))
    return "fullName";
  if (normalized.includes("phone")) return "phone";
  if (
    normalized.includes("dateofbirth") ||
    normalized.includes("date_of_birth")
  )
    return "dateOfBirth";
  if (normalized.includes("gender")) return "gender";
  if (normalized.includes("address")) return "address";
  if (normalized.includes("username")) return "username";
  if (normalized.includes("password")) return "password";
  return null;
}

function getProblemDetails(error: unknown): {
  fieldErrors: FormErrors;
  formErrors: string[];
  fallback: string | null;
} {
  if (!axios.isAxiosError(error)) {
    return {
      fieldErrors: {},
      formErrors: [],
      fallback:
        error instanceof Error
          ? error.message
          : "Registration failed. Please try again.",
    };
  }

  if (!error.response) {
    return {
      fieldErrors: {},
      formErrors: [],
      fallback:
        "Unable to reach the server. Check your connection and try again.",
    };
  }

  const status = error.response.status;
  const data = error.response.data as ProblemDetails | undefined;

  if (status === 400 || status === 422) {
    const fieldErrors: FormErrors = {};
    const formErrors: string[] = [];

    if (data?.errors) {
      Object.entries(data.errors).forEach(([key, messages]) => {
        const field = mapFieldFromErrorKey(key);
        const uniqueMessages = [...new Set(messages)].filter(Boolean);
        if (field) {
          fieldErrors[field] = uniqueMessages.join(" ");
        } else {
          formErrors.push(...uniqueMessages);
        }
      });
    }

    if (formErrors.length === 0 && Object.keys(fieldErrors).length === 0) {
      if (typeof data?.detail === "string" && data.detail)
        formErrors.push(data.detail);
      else if (typeof data?.title === "string" && data.title)
        formErrors.push(data.title);
    }

    return { fieldErrors, formErrors, fallback: null };
  }

  if (status >= 500) {
    return {
      fieldErrors: {},
      formErrors: [],
      fallback: "The server encountered an error. Please try again.",
    };
  }

  return {
    fieldErrors: {},
    formErrors: [],
    fallback:
      typeof data?.detail === "string"
        ? data.detail
        : "Registration failed. Please try again.",
  };
}

export default function RegisterForm({
  email,
  registrationToken,
  onSubmit,
}: RegisterFormProps) {
  const [step, setStep] = useState<1 | 2>(1);
  const [selectedCountry, setSelectedCountry] = useState(DEFAULT_COUNTRY.code);
  const [nationalPhone, setNationalPhone] = useState("");
  const [values, setValues] = useState<RegisterFormValues>(() => ({
    ...INITIAL_VALUES,
    email,
  }));
  const [attempted, setAttempted] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [serverFieldErrors, setServerFieldErrors] = useState<FormErrors>({});
  const [serverErrors, setServerErrors] = useState<string[]>([]);
  const [serverError, setServerError] = useState<string | null>(null);

  const fullNameRef = useRef<HTMLInputElement>(null);
  const phoneRef = useRef<HTMLInputElement>(null);
  const usernameRef = useRef<HTMLInputElement>(null);
  const titleId = useId();
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);

  const clientErrors = useMemo(
    () => (step === 1 ? validateStepOne(values) : validateStepTwo(values)),
    [step, values],
  );
  const visibleErrors: FormErrors = attempted
    ? { ...clientErrors, ...serverFieldErrors }
    : serverFieldErrors;

  const clearServerErrors = () => {
    setServerError(null);
    setServerErrors([]);
    setServerFieldErrors({});
  };

  const handleChange =
    (field: Exclude<FieldName, "terms">) =>
    (event: ChangeEvent<HTMLInputElement>) => {
      const value = event.target.value;
      setValues((current) => ({ ...current, [field]: value }));
      if (serverFieldErrors[field]) {
        setServerFieldErrors((current) => ({ ...current, [field]: undefined }));
      }
      if (serverError) setServerError(null);
    };

  const selectedCountryOption = useMemo(
    () =>
      COUNTRY_CODES.find((country) => country.code === selectedCountry) ??
      DEFAULT_COUNTRY,
    [selectedCountry],
  );

  const handleCountryCodeChange = (event: SelectChangeEvent<string>) => {
    const nextCode = event.target.value;
    setSelectedCountry(nextCode);
    const nextCountry =
      COUNTRY_CODES.find((country) => country.code === nextCode) ??
      DEFAULT_COUNTRY;
    setValues((current) => ({
      ...current,
      phone: buildFullPhone(nextCountry.dialCode, nationalPhone),
    }));
    if (serverFieldErrors.phone) {
      setServerFieldErrors((current) => ({ ...current, phone: undefined }));
    }
    if (serverError) setServerError(null);
  };

  const handlePhoneNumberChange = (event: ChangeEvent<HTMLInputElement>) => {
    const raw = event.target.value.replace(/[^\d\s()-]/g, "");
    setNationalPhone(raw);
    setValues((current) => ({
      ...current,
      phone: buildFullPhone(selectedCountryOption.dialCode, raw),
    }));
    if (serverFieldErrors.phone) {
      setServerFieldErrors((current) => ({ ...current, phone: undefined }));
    }
    if (serverError) setServerError(null);
  };

  const handleTermsChange = (event: ChangeEvent<HTMLInputElement>) => {
    setValues((current) => ({ ...current, terms: event.target.checked }));
    if (serverFieldErrors.terms) {
      setServerFieldErrors((current) => ({ ...current, terms: undefined }));
    }
  };

  const handleContinue = (event: MouseEvent<HTMLButtonElement>) => {
    event.preventDefault();
    setAttempted(true);
    clearServerErrors();
    const errors = validateStepOne(values);
    if (Object.keys(errors).length > 0) {
      if (errors.fullName) fullNameRef.current?.focus();
      else if (errors.phone) phoneRef.current?.focus();
      return;
    }
    setAttempted(false);
    setStep(2);
  };

  const handleSubmit = async (event: SubmitEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (isSubmitting) return;

    setAttempted(true);
    clearServerErrors();
    const errors = validateStepTwo(values);
    if (Object.keys(errors).length > 0) {
      if (errors.username) usernameRef.current?.focus();
      return;
    }

    setIsSubmitting(true);
    try {
      await onSubmit({
        registrationToken,
        acceptTerms: values.terms,
        person: {
          fullName: values.fullName.trim(),
          phone: values.phone.trim(),
          email: values.email.trim(),
          dateOfBirth: values.dateOfBirth,
          gender: values.gender as 0 | 1,
          address: values.address.trim() || undefined,
        },
        user: {
          username: values.username.trim(),
          password: values.password,
        },
      });
    } catch (error) {
      const details = getProblemDetails(error);
      setServerFieldErrors(details.fieldErrors);
      setServerErrors(details.formErrors);
      setServerError(details.fallback);

      const firstServerField = Object.keys(details.fieldErrors)[0] as
        | FieldName
        | undefined;
      if (firstServerField) {
        if (
          [
            "fullName",
            "phone",
            "email",
            "dateOfBirth",
            "gender",
            "address",
          ].includes(firstServerField)
        ) {
          setStep(1);
        } else {
          setStep(2);
        }
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleBack = () => {
    clearServerErrors();
    setAttempted(false);
    setStep(1);
  };

  const fieldSx = { "& .MuiOutlinedInput-root": { height: 46 } };

  return (
    <Paper
      component="form"
      noValidate
      onSubmit={handleSubmit}
      elevation={0}
      aria-labelledby={titleId}
      aria-busy={isSubmitting}
      sx={(theme) => ({
        width: "100%",
        maxWidth: 620,
        px: { xs: 3, sm: 5 },
        py: { xs: 3, sm: 4 },
        my: 2,
        borderRadius: 3,
        border: `1px solid ${theme.palette.divider}`,
        bgcolor: alpha(
          theme.palette.background.paper,
          theme.palette.mode === "light" ? 0.94 : 0.88,
        ),
        backdropFilter: "blur(12px)",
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
            Complete your account
          </Typography>
          <Typography sx={{ mt: 0.5, color: "text.secondary" }}>
            Your email is verified. Add your profile details to continue.
          </Typography>
        </Box>

        <Stack
          direction="row"
          sx={{ alignItems: "center", justifyContent: "center", gap: 1 }}
          aria-label={`Step ${step} of 2`}
        >
          {[1, 2].map((number) => (
            <Stack
              key={number}
              direction="row"
              sx={{
                alignItems: "center",
                gap: 1,
                flex: number === 1 ? "0 1 180px" : "0 1 180px",
              }}
            >
              <Box
                sx={(theme) => ({
                  width: 28,
                  height: 28,
                  borderRadius: "50%",
                  display: "grid",
                  placeItems: "center",
                  bgcolor:
                    number <= step
                      ? theme.palette.primary.main
                      : theme.palette.action.disabledBackground,
                  color:
                    number <= step
                      ? theme.palette.primary.contrastText
                      : theme.palette.text.disabled,
                  fontWeight: 700,
                  fontSize: 13,
                })}
              >
                {number}
              </Box>
              <Typography
                sx={{
                  fontSize: 13,
                  fontWeight: 600,
                  color: number <= step ? "text.primary" : "text.disabled",
                }}
              >
                {number === 1 ? "Personal" : "Account"}
              </Typography>
              {number === 1 && (
                <Box
                  sx={(theme) => ({
                    flex: 1,
                    height: 2,
                    bgcolor:
                      number < step
                        ? theme.palette.primary.main
                        : theme.palette.divider,
                    mx: 0.5,
                  })}
                />
              )}
            </Stack>
          ))}
        </Stack>

        {step === 1 ? (
          <Stack spacing={2}>
            <TextField
              label="Full Name"
              required
              value={values.fullName}
              onChange={handleChange("fullName")}
              inputRef={fullNameRef}
              error={Boolean(visibleErrors.fullName)}
              helperText={visibleErrors.fullName}
              fullWidth
              autoComplete="name"
              disabled={isSubmitting}
              sx={fieldSx}
            />
            <Stack direction={{ xs: "column", sm: "row" }} spacing={2}>
              <TextField
                label="Phone Number"
                required
                value={nationalPhone}
                onChange={handlePhoneNumberChange}
                inputRef={phoneRef}
                placeholder="100 123 4567"
                error={Boolean(visibleErrors.phone)}
                helperText={visibleErrors.phone}
                fullWidth
                autoComplete="tel-national"
                disabled={isSubmitting}
                sx={fieldSx}
                slotProps={{
                  inputLabel: { shrink: true },
                  htmlInput: { inputMode: "tel" },
                  input: {
                    startAdornment: (
                      <InputAdornment
                        position="start"
                        sx={{
                          mr: 1,
                          pr: 0.75,
                          borderRight: 1,
                          borderColor: "divider",
                          height: 28,
                        }}
                      >
                        <Select
                          value={selectedCountry}
                          onChange={handleCountryCodeChange}
                          variant="standard"
                          disableUnderline
                          disabled={isSubmitting}
                          inputProps={{ "aria-label": "Country code" }}
                          renderValue={(value) => {
                            const country =
                              COUNTRY_CODES.find((c) => c.code === value) ??
                              DEFAULT_COUNTRY;
                            return (
                              <Typography
                                component="span"
                                variant="body2"
                                sx={{ fontWeight: 600, whiteSpace: "nowrap" }}
                              >
                                {country.code} {country.dialCode}
                              </Typography>
                            );
                          }}
                          MenuProps={{
                            slotProps: {
                              paper: {
                                sx: { maxHeight: 280 },
                              },
                            },
                          }}
                          sx={{
                            fontSize: 14,
                            "& .MuiSelect-select": {
                              py: 0,
                              pr: "20px !important",
                              display: "flex",
                              alignItems: "center",
                            },
                          }}
                        >
                          {COUNTRY_CODES.map((country) => (
                            <MenuItem key={country.code} value={country.code}>
                              {country.label} ({country.dialCode})
                            </MenuItem>
                          ))}
                        </Select>
                      </InputAdornment>
                    ),
                  },
                }}
              />
              <TextField
                label="Email"
                required
                value={values.email}
                type="email"
                error={Boolean(visibleErrors.email)}
                helperText={
                  visibleErrors.email || "Verified email address"
                }
                fullWidth
                autoComplete="email"
                slotProps={{ input: { readOnly: true } }}
                sx={fieldSx}
              />
            </Stack>
            <Stack direction={{ xs: "column", sm: "row" }} spacing={2}>
              <TextField
                label="Date of Birth"
                required
                value={values.dateOfBirth}
                onChange={handleChange("dateOfBirth")}
                type="date"
                slotProps={{ inputLabel: { shrink: true } }}
                error={Boolean(visibleErrors.dateOfBirth)}
                helperText={visibleErrors.dateOfBirth}
                fullWidth
                disabled={isSubmitting}
                sx={fieldSx}
              />
              <TextField
                select
                label="Gender"
                required
                value={values.gender}
                onChange={(event) =>
                  setValues((current) => ({
                    ...current,
                    gender:
                      event.target.value === ""
                        ? Gender.Male
                        : (Number(event.target.value) as 0 | 1),
                  }))
                }
                error={Boolean(visibleErrors.gender)}
                helperText={visibleErrors.gender}
                fullWidth
                disabled={isSubmitting}
                sx={fieldSx}
              >
                <MenuItem value="">Select gender</MenuItem>
                <MenuItem value={Gender.Male}>Male</MenuItem>
                <MenuItem value={Gender.Female}>Female</MenuItem>
              </TextField>
            </Stack>
            <TextField
              label="Address"
              value={values.address}
              onChange={handleChange("address")}
              error={Boolean(visibleErrors.address)}
              helperText={visibleErrors.address}
              fullWidth
              multiline
              minRows={2}
              autoComplete="street-address"
              disabled={isSubmitting}
            />
          </Stack>
        ) : (
          <Stack spacing={2}>
            <TextField
              label="Username"
              required
              value={values.username}
              onChange={handleChange("username")}
              inputRef={usernameRef}
              error={Boolean(visibleErrors.username)}
              helperText={
                visibleErrors.username ||
                "3–30 characters: letters, numbers, underscores"
              }
              fullWidth
              autoComplete="username"
              disabled={isSubmitting}
              sx={fieldSx}
            />
            <Stack direction={{ xs: "column", sm: "row" }} spacing={2}>
              <TextField
                label="Password"
                required
                type={showPassword ? "text" : "password"}
                value={values.password}
                onChange={handleChange("password")}
                error={Boolean(visibleErrors.password)}
                helperText={visibleErrors.password || "Minimum 15 characters"}
                fullWidth
                autoComplete="new-password"
                disabled={isSubmitting}
                sx={fieldSx}
                slotProps={{
                  input: {
                    endAdornment: (
                      <InputAdornment position="end">
                        <IconButton
                          onClick={() => setShowPassword((current) => !current)}
                          aria-label={
                            showPassword ? "Hide password" : "Show password"
                          }
                          disabled={isSubmitting}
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
              <TextField
                label="Confirm Password"
                required
                type={showConfirmPassword ? "text" : "password"}
                value={values.confirmPassword}
                onChange={handleChange("confirmPassword")}
                error={Boolean(visibleErrors.confirmPassword)}
                helperText={visibleErrors.confirmPassword}
                fullWidth
                autoComplete="new-password"
                disabled={isSubmitting}
                sx={fieldSx}
                slotProps={{
                  input: {
                    endAdornment: (
                      <InputAdornment position="end">
                        <IconButton
                          onClick={() =>
                            setShowConfirmPassword((current) => !current)
                          }
                          aria-label={
                            showConfirmPassword
                              ? "Hide confirmed password"
                              : "Show confirmed password"
                          }
                          disabled={isSubmitting}
                        >
                          {showConfirmPassword ? (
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
            </Stack>
            <Box>
              <FormControlLabel
                control={
                  <Checkbox
                    checked={values.terms}
                    onChange={handleTermsChange}
                    disabled={isSubmitting}
                  />
                }
                label={
                  <Typography variant="body2">
                    I accept the{" "}
                    <Link
                      href="/terms-of-service"
                      target="_blank"
                      rel="noopener noreferrer"
                    >
                      Terms of Service
                    </Link>{" "}
                    and acknowledge the{" "}
                    <Link
                      href="/privacy-policy"
                      target="_blank"
                      rel="noopener noreferrer"
                    >
                      Privacy Policy
                    </Link>
                  </Typography>
                }
              />
              {visibleErrors.terms && (
                <FormHelperText error>{visibleErrors.terms}</FormHelperText>
              )}
            </Box>
          </Stack>
        )}

        {(serverError || serverErrors.length > 0) && (
          <Alert severity="error">
            {serverError && (
              <Typography variant="body2">{serverError}</Typography>
            )}
            {serverErrors.map((message) => (
              <Typography key={message} variant="body2">
                {message}
              </Typography>
            ))}
          </Alert>
        )}

        <Stack
          direction="row"
          spacing={1.5}
          sx={{ justifyContent: "space-between" }}
        >
          {step === 1 ? (
            <Button
              key="sign-in-button"
              type="button"
              component={Link}
              href="/login"
              variant="outlined"
              startIcon={<ArrowBackRounded />}
              sx={{ minWidth: 112 }}
            >
              Sign in
            </Button>
          ) : (
            <Button
              key="back-button"
              type="button"
              variant="outlined"
              onClick={handleBack}
              disabled={isSubmitting}
              startIcon={<ArrowBackRounded />}
              sx={{ minWidth: 112 }}
            >
              Back
            </Button>
          )}

          {step === 1 ? (
            <Button
              key="continue-button"
              type="button"
              variant="contained"
              onClick={handleContinue}
              endIcon={<ArrowForwardRounded />}
              sx={{ minWidth: 112 }}
            >
              Continue
            </Button>
          ) : (
            <Button
              key="create-account-button"
              type="submit"
              variant="contained"
              disabled={isSubmitting}
              endIcon={isSubmitting ? undefined : <ArrowForwardRounded />}
              sx={{ minWidth: 150 }}
            >
              {isSubmitting ? (
                <CircularProgress
                  size={22}
                  color="inherit"
                  aria-label="Creating account"
                />
              ) : (
                "Create account"
              )}
            </Button>
          )}
        </Stack>

        {step === 2 && (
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
