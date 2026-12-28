import { API_BASE_URL } from "../../../config/api";

const AUTH_BASE_URL = `${API_BASE_URL}/api/v1/auth`;

export const AUTH_ENDPOINTS = {
  REGISTER: `${AUTH_BASE_URL}/register`,
  LOGIN: `${AUTH_BASE_URL}/login`,
  REFRESH: `${AUTH_BASE_URL}/refresh`,
  LOGOUT: `${AUTH_BASE_URL}/logout`,
} as const;
