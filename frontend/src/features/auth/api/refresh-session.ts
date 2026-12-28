import axios from "axios";

import type { AuthResponse } from "../types/auth.types";

import { API_BASE_URL } from "../../../config/api";
import { AUTH_ENDPOINTS } from "./auth.endpoints";

import {
  setAccessToken,
  clearAuthSession,
} from "../utils/auth-session";

// ---------- Refresh Lock ----------

let refreshPromise: Promise<AuthResponse> | null = null;

// ---------- Refresh Session ----------

function isAuthResponse(value: unknown): value is AuthResponse {
  if (!value || typeof value !== "object") {
    return false;
  }

  const response = value as Partial<AuthResponse>;

  return (
    typeof response.accessToken === "string" &&
    response.accessToken.trim().length > 0 &&
    typeof response.accessTokenExpiresAtUtc === "string" &&
    typeof response.userId === "number" &&
    typeof response.username === "string"
  );
}

export function refreshSession(): Promise<AuthResponse> {
  // Reuse an existing refresh operation.
  if (refreshPromise) {
    return refreshPromise;
  }

  // Assign the promise immediately.
  refreshPromise = (async () => {
    try {
      const response = await axios.post<AuthResponse>(
        AUTH_ENDPOINTS.REFRESH,
        undefined,
        {
          baseURL: API_BASE_URL,
          timeout: 15_000,
          withCredentials: true,
          headers: {
            "Content-Type": "application/json",
            Accept: "application/json",
          },
        },
      );

      const authResponse = response.data;

      if (!isAuthResponse(authResponse)) {
        throw new Error("Refresh response did not contain a valid access token.");
      }

      // Update tokens in one place.
      setAccessToken(authResponse.accessToken);

      return authResponse;
    } catch (error) {
      clearAuthSession();

      throw error;
    }
  })().finally(() => {
    refreshPromise = null;
  });

  return refreshPromise;
}
