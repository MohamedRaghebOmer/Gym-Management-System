import { apiClient } from "../../../lib/axios";
import { AUTH_ENDPOINTS } from "./auth.endpoints";
import type {
  LoginRequest,
  RegisterRequest,
  AuthResponse,
  GoogleAuthResponse,
  GoogleLoginRequest,
  InitiateRegistrationResponse,
  VerifyEmailResponse,
} from "../types/auth.types";

// ---------- Login ----------

export async function login(values: LoginRequest): Promise<AuthResponse> {
  const response = await apiClient.post(AUTH_ENDPOINTS.LOGIN, values);
  return response.data;
}

export async function loginWithGoogle(
  values: GoogleLoginRequest,
): Promise<GoogleAuthResponse> {
  const response = await apiClient.post<GoogleAuthResponse>(
    AUTH_ENDPOINTS.GOOGLE,
    values,
  );
  return response.data;
}

// ---------- Register ----------

export async function initiateRegistration(
  email: string,
): Promise<InitiateRegistrationResponse> {
  const response = await apiClient.post<InitiateRegistrationResponse>(
    AUTH_ENDPOINTS.REGISTER,
    { email: email.trim() },
  );
  return response.data;
}

export async function completeRegistration(
  values: RegisterRequest,
): Promise<AuthResponse> {
  const response = await apiClient.post<AuthResponse>(
    AUTH_ENDPOINTS.COMPLETE_REGISTRATION,
    {
      registrationToken: values.registrationToken,
      acceptTerms: values.acceptTerms,
      person: {
        fullName: values.person.fullName,
        phone: values.person.phone,
        email: values.person.email.trim(),
        dateOfBirth: values.person.dateOfBirth,
        gender: values.person.gender,
        address: values.person.address?.trim() || undefined,
      },
      user: {
        username: values.user.username,
        password: values.user.password,
      },
    },
  );
  return response.data;
}

export async function verifyEmail(
  token: string,
): Promise<VerifyEmailResponse> {
  const response = await apiClient.post<VerifyEmailResponse>(
    AUTH_ENDPOINTS.VERIFY_EMAIL,
    { token },
  );
  return response.data;
}

export async function resendVerificationEmail(email: string): Promise<void> {
  await apiClient.post(AUTH_ENDPOINTS.RESEND_VERIFICATION, { email });
}

// ---------- Password Reset ----------

export async function requestPasswordReset(email: string): Promise<void> {
  await apiClient.post(AUTH_ENDPOINTS.FORGOT_PASSWORD, { email: email.trim() });
}

export async function validateResetPasswordToken(token: string): Promise<void> {
  await apiClient.post(AUTH_ENDPOINTS.VALIDATE_RESET_TOKEN, { token });
}

export async function resetPassword(
  token: string,
  newPassword: string,
): Promise<void> {
  await apiClient.post(AUTH_ENDPOINTS.RESET_PASSWORD, { token, newPassword });
}

export async function logout(): Promise<void> {
  await apiClient.post(AUTH_ENDPOINTS.LOGOUT);
}
