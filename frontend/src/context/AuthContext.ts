import { createContext } from "react";

import type {
  AuthResponse,
  GoogleAuthResponse,
  GoogleLoginRequest,
  InitiateRegistrationResponse,
  LoginRequest,
  RegisterRequest,
} from "../features/auth/types/auth.types";

// ---------- Types ----------

export interface AuthContextValue {
  user: AuthResponse | null;
  accessToken: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;

  signIn: (request: LoginRequest) => Promise<void>;
  signInWithGoogle: (
    request: GoogleLoginRequest,
  ) => Promise<GoogleAuthResponse>;
  startRegistration: (email: string) => Promise<InitiateRegistrationResponse>;
  completeRegistration: (request: RegisterRequest) => Promise<void>;

  signOut: () => Promise<void>;
}

// ---------- Context ----------

export const AuthContext = createContext<AuthContextValue | undefined>(
  undefined,
);
