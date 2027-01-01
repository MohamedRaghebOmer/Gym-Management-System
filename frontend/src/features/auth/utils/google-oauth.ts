const GOOGLE_OAUTH_STATE_KEY = "gym-google-oauth-state";
const GOOGLE_CALLBACK_PATH = "/auth/google/callback";

interface StoredGoogleOAuthState {
  state: string;
  from: string;
}

export function getGoogleRedirectUri(): string {
  return `${window.location.origin}${GOOGLE_CALLBACK_PATH}`;
}

export function createGoogleOAuthState(): string {
  const bytes = new Uint8Array(32);
  window.crypto.getRandomValues(bytes);
  return Array.from(bytes, (byte) => byte.toString(16).padStart(2, "0")).join(
    "",
  );
}

export function sanitizeReturnPath(path: string | null | undefined): string {
  if (!path || !path.startsWith("/") || path.startsWith("//")) {
    return "/dashboard";
  }

  if (
    path.startsWith(GOOGLE_CALLBACK_PATH) ||
    path.startsWith("/login") ||
    path.startsWith("/register")
  ) {
    return "/dashboard";
  }

  return path;
}

export function saveGoogleOAuthState(state: string, from: string): void {
  const payload: StoredGoogleOAuthState = {
    state,
    from: sanitizeReturnPath(from),
  };

  window.sessionStorage.setItem(
    GOOGLE_OAUTH_STATE_KEY,
    JSON.stringify(payload),
  );
}

export function consumeGoogleOAuthState(): StoredGoogleOAuthState | null {
  const raw = window.sessionStorage.getItem(GOOGLE_OAUTH_STATE_KEY);
  window.sessionStorage.removeItem(GOOGLE_OAUTH_STATE_KEY);

  if (!raw) return null;

  try {
    const parsed: unknown = JSON.parse(raw);
    if (
      parsed &&
      typeof parsed === "object" &&
      "state" in parsed &&
      typeof parsed.state === "string" &&
      parsed.state &&
      "from" in parsed &&
      typeof parsed.from === "string"
    ) {
      return {
        state: parsed.state,
        from: sanitizeReturnPath(parsed.from),
      };
    }
  } catch {
    return null;
  }

  return null;
}
