import { API_BASE_URL } from "../../../config/api";

const AUTH_BASE_URL = `${API_BASE_URL}/api/v1/auth`;

export const AUTH_ENDPOINTS = {
  REGISTER: `${AUTH_BASE_URL}/register`,
  COMPLETE_REGISTRATION: `${AUTH_BASE_URL}/complete-registration`,
  LOGIN: `${AUTH_BASE_URL}/login`,
  GOOGLE: `${AUTH_BASE_URL}/google`,
  VERIFY_EMAIL: `${AUTH_BASE_URL}/verify-email`,
  RESEND_VERIFICATION: `${AUTH_BASE_URL}/resend-verification`,
  REFRESH: `${AUTH_BASE_URL}/refresh`,
  LOGOUT: `${AUTH_BASE_URL}/logout`,
  FORGOT_PASSWORD: `${AUTH_BASE_URL}/forgot-password`,
  VALIDATE_RESET_TOKEN: `${AUTH_BASE_URL}/validate-reset-token`,
  RESET_PASSWORD: `${AUTH_BASE_URL}/reset-password`,
} as const;
