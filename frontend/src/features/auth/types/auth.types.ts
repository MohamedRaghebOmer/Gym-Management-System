import { type Gender } from "../../../types/types";

export type LoginMethod = "username" | "email";

export interface LoginFormValues {
  method: LoginMethod;
  identifier: string;
  password: string;
  rememberMe: boolean;
}

export interface LoginRequest {
  identifier: string;
  password: string;
  rememberMe: boolean;
}

export interface AuthResponse {
  userId: number;
  username: string;
  email?: string;
  accessToken: string;
  accessTokenExpiresAtUtc: string;
}

export interface RegisterRequest {
  registrationToken: string;
  acceptTerms: boolean;
  person: {
    fullName: string;
    phone: string;
    email: string;
    dateOfBirth: string;
    gender: Gender;
    address?: string;
  };

  user: {
    username: string;
    password: string;
  };
}

export interface InitiateRegistrationResponse {
  requiresPassword: boolean;
}

export interface VerifyEmailResponse {
  registrationToken: string | null;
  email: string | null;
}

export interface GoogleLoginRequest {
  code: string;
  rememberMe?: boolean;
  redirectUri?: string;
}

export interface GoogleAuthResponse {
  status: "authenticated" | "registration_required";
  auth: AuthResponse | null;
  registrationToken: string | null;
  email: string | null;
}
