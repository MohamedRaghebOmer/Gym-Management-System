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
  person: {
    fullName: string;
    phone: string;
    email?: string;
    dateOfBirth: string;
    gender: Gender;
    address?: string;
  };

  user: {
    username: string;
    password: string;
  };
}
