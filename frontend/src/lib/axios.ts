import axios, { type InternalAxiosRequestConfig } from "axios";
import type { AuthResponse } from "../features/auth/types/auth.types";
import {
  clearAuthSession,
  getAccessToken,
} from "../features/auth/utils/auth-session";
import { API_BASE_URL } from "../config/api";
import { AUTH_ENDPOINTS } from "../features/auth/api/auth.endpoints";
import { refreshSession } from "../features/auth/api/refresh-session";

// ---------- Types ----------

type RetryableRequestConfig = InternalAxiosRequestConfig & {
  _retry?: boolean;
  _retryCount?: number;
};

// ---------- Constants ----------

const MAX_RETRIES = 3;
const INITIAL_RETRY_DELAY = 1_000;
const MAX_RETRY_DELAY = 10_000;
const MAX_JITTER = 500;

// ---------- Axios Instance ----------

export const apiClient = axios.create({
  baseURL: API_BASE_URL,
  timeout: 15_000,

  headers: {
    "Content-Type": "application/json",
    Accept: "application/json",
  },

  // Required for sending and receiving HttpOnly cookies.
  withCredentials: true,
});

// ---------- Session Events ----------

function dispatchSessionExpired(): void {
  window.dispatchEvent(new Event("auth:session-expired"));
}

function dispatchSessionRefreshed(response: AuthResponse): void {
  window.dispatchEvent(
    new CustomEvent<AuthResponse>("auth:session-refreshed", {
      detail: response,
    }),
  );
}

// ---------- Retry Helpers ----------

function getRetryDelay(retryCount: number, retryAfter?: string): number {
  let delayMs: number;

  if (retryAfter) {
    const seconds = Number(retryAfter);

    if (Number.isFinite(seconds) && seconds >= 0) {
      delayMs = seconds * 1000;
    } else {
      const retryDate = Date.parse(retryAfter);

      delayMs = Number.isNaN(retryDate)
        ? INITIAL_RETRY_DELAY * 2 ** retryCount
        : Math.max(0, retryDate - Date.now());
    }
  } else {
    delayMs = INITIAL_RETRY_DELAY * 2 ** retryCount;
  }

  const jitter = Math.random() * MAX_JITTER;

  return Math.min(delayMs + jitter, MAX_RETRY_DELAY);
}

function wait(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}

async function retryRequest(
  originalRequest: RetryableRequestConfig,
  retryAfter?: string,
) {
  const retryCount = originalRequest._retryCount ?? 0;

  originalRequest._retryCount = retryCount + 1;

  const delayMs = getRetryDelay(retryCount, retryAfter);

  await wait(delayMs);

  return apiClient(originalRequest);
}

// ---------- Request Interceptor ----------

apiClient.interceptors.request.use((config) => {
  const token = getAccessToken();

  if (token) {
    config.headers.set("Authorization", `Bearer ${token}`);
  }

  return config;
});

// ---------- Response Interceptor ----------

apiClient.interceptors.response.use(
  (response) => response,

  async (error: unknown) => {
    if (!axios.isAxiosError(error)) {
      return Promise.reject(error);
    }

    const originalRequest = error.config as RetryableRequestConfig | undefined;

    if (!originalRequest) {
      return Promise.reject(error);
    }

    const statusCode = error.response?.status;

    // ---------- 503 Service Unavailable ----------

    if (statusCode === 503) {
      const isGetRequest = originalRequest.method?.toLowerCase() === "get";

      const retryCount = originalRequest._retryCount ?? 0;

      if (!isGetRequest || retryCount >= MAX_RETRIES) {
        return Promise.reject(error);
      }

      const retryAfter = error.response?.headers["retry-after"];

      return retryRequest(originalRequest, retryAfter);
    }

    // ---------- 401 Unauthorized ----------

    if (statusCode !== 401) {
      return Promise.reject(error);
    }

    // Do not retry authentication endpoints.
    const authEndpoints = [
      AUTH_ENDPOINTS.LOGIN,
      AUTH_ENDPOINTS.REGISTER,
      AUTH_ENDPOINTS.REFRESH,
      AUTH_ENDPOINTS.LOGOUT,
    ];

    const isAuthRequest = authEndpoints.some((endpoint) =>
      originalRequest.url?.includes(endpoint),
    );

    if (isAuthRequest || originalRequest._retry) {
      return Promise.reject(error);
    }

    // Mark the original request to prevent infinite retry loops.
    originalRequest._retry = true;

    try {
      const response = await refreshSession();

      if (
        typeof response.accessToken !== "string" ||
        response.accessToken.trim().length === 0
      ) {
        throw new Error("Refresh response did not contain a valid access token.");
      }

      // Notify AuthProvider about the updated session.
      dispatchSessionRefreshed(response);

      // Retry the original request with the new Access Token.
      originalRequest.headers.set(
        "Authorization",
        `Bearer ${response.accessToken}`,
      );

      return apiClient(originalRequest);
    } catch (refreshError) {
      clearAuthSession();
      dispatchSessionExpired();

      return Promise.reject(refreshError);
    }
  },
);

export default apiClient;
