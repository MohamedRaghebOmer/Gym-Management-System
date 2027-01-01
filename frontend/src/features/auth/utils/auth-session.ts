// ---------- Access Token (Memory) ----------

let accessToken: string | null = null;

export function getAccessToken(): string | null {
  return accessToken;
}

export function setAccessToken(token: string | null): void {
  accessToken = token;
}

// ---------- Clear Authentication Session ----------

export function clearAuthSession(): void {
  setAccessToken(null);
}
