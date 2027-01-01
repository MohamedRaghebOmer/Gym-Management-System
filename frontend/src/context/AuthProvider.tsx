import {
  useCallback,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";

import {
  completeRegistration,
  initiateRegistration,
  login,
  loginWithGoogle,
  logout,
} from "../features/auth/api/auth.api";
import { refreshSession } from "../features/auth/api/refresh-session";

import type {
  AuthResponse,
  GoogleLoginRequest,
  LoginRequest,
  RegisterRequest,
} from "../features/auth/types/auth.types";

import {
  clearAuthSession,
  setAccessToken as setMemoryAccessToken,
} from "../features/auth/utils/auth-session";

import { AuthContext, type AuthContextValue } from "./AuthContext";

// ---------- Types ----------

interface AuthProviderProps {
  children: ReactNode;
}

// ---------- Provider ----------

export function AuthProvider({ children }: AuthProviderProps) {
  const [user, setUser] = useState<AuthResponse | null>(null);

  const [accessToken, setAccessToken] = useState<string | null>(null);

  const [isLoading, setIsLoading] = useState(true);

  // ---------- Apply Session ----------

  const applySession = useCallback((response: AuthResponse) => {
    setUser(response);

    setAccessToken(response.accessToken);

    setMemoryAccessToken(response.accessToken);
  }, []);

  // ---------- Restore Session ----------

  useEffect(() => {
    let isMounted = true;

    const handleSessionRefreshed = (event: Event) => {
      const response = (event as CustomEvent<AuthResponse>).detail;

      applySession(response);
    };

    const handleSessionExpired = () => {
      clearAuthSession();

      setUser(null);
      setAccessToken(null);
    };

    window.addEventListener("auth:session-refreshed", handleSessionRefreshed);

    window.addEventListener("auth:session-expired", handleSessionExpired);

    async function restoreSession() {
      try {
        const response = await refreshSession();

        if (!isMounted) return;

        applySession(response);
      } catch {
        clearAuthSession();

        if (isMounted) {
          setUser(null);
          setAccessToken(null);
        }
      } finally {
        if (isMounted) {
          setIsLoading(false);
        }
      }
    }

    void restoreSession();

    return () => {
      isMounted = false;

      window.removeEventListener(
        "auth:session-refreshed",
        handleSessionRefreshed,
      );

      window.removeEventListener("auth:session-expired", handleSessionExpired);
    };
  }, [applySession]);

  // ---------- Sign In ----------

  const signIn = useCallback(
    async (request: LoginRequest) => {
      const response = await login(request);

      applySession(response);
    },
    [applySession],
  );

  const signInWithGoogle = useCallback(
    async (request: GoogleLoginRequest) => {
      const response = await loginWithGoogle(request);
      if (response.status === "authenticated" && response.auth) {
        applySession(response.auth);
      }
      return response;
    },
    [applySession],
  );

  // ---------- Register ----------

  const startRegistration = useCallback(
    async (email: string) => {
      return await initiateRegistration(email);
    },
    [],
  );

  const completeRegistrationAccount = useCallback(
    async (request: RegisterRequest) => {
      const response = await completeRegistration(request);
      applySession(response);
    },
    [applySession],
  );

  // ---------- Sign Out ----------

  const signOut = useCallback(async () => {
    try {
      await logout();
    } finally {
      clearAuthSession();

      setUser(null);
      setAccessToken(null);
    }
  }, []);

  // ---------- Context Value ----------

  const value = useMemo<AuthContextValue>(
    () => ({
      user,
      accessToken,
      isAuthenticated: user !== null,
      isLoading,
      signIn,
      signInWithGoogle,
      startRegistration,
      completeRegistration: completeRegistrationAccount,
      signOut,
    }),
    [
      user,
      accessToken,
      isLoading,
      signIn,
      signInWithGoogle,
      startRegistration,
      completeRegistrationAccount,
      signOut,
    ],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
