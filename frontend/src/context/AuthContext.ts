import { createContext } from "react";

import type {
  AuthResponse,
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
  register: (request: RegisterRequest) => Promise<void>;

  signOut: () => Promise<void>;
}

// ---------- Context ----------

export const AuthContext = createContext<AuthContextValue | undefined>(
  undefined,
);
