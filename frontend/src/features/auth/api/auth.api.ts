import { apiClient } from "../../../lib/axios";
import { AUTH_ENDPOINTS } from "./auth.endpoints";
import type {
  LoginRequest,
  RegisterRequest,
  AuthResponse,
} from "../types/auth.types";

// ---------- Login ----------

export async function login(values: LoginRequest): Promise<AuthResponse> {
  const response = await apiClient.post(AUTH_ENDPOINTS.LOGIN, values);
  return response.data;
}

// ---------- Register ----------

export async function register(values: RegisterRequest): Promise<AuthResponse> {
  const response = await apiClient.post(AUTH_ENDPOINTS.REGISTER, {
    person: {
      fullName: values.person.fullName,
      phone: values.person.phone,
      email: values.person.email?.trim() || undefined,
      dateOfBirth: values.person.dateOfBirth,
      gender: values.person.gender,
      address: values.person.address?.trim() || undefined,
    },
    user: {
      username: values.user.username,
      password: values.user.password,
    },
  });
  return response.data;
}

export async function logout(): Promise<void> {
  await apiClient.post(AUTH_ENDPOINTS.LOGOUT);
}
