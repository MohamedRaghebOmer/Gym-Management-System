export interface RegistrationSession {
  registrationToken: string;
  email: string;
}

const REGISTRATION_SESSION_KEY = "gym-registration-session";

export function saveRegistrationSession(
  session: RegistrationSession,
): void {
  window.sessionStorage.setItem(
    REGISTRATION_SESSION_KEY,
    JSON.stringify(session),
  );
}

export function getRegistrationSession(): RegistrationSession | null {
  const rawSession = window.sessionStorage.getItem(REGISTRATION_SESSION_KEY);
  if (!rawSession) return null;

  let value: unknown;
  try {
    value = JSON.parse(rawSession);
  } catch {
    clearRegistrationSession();
    return null;
  }

  if (
    value &&
    typeof value === "object" &&
    "registrationToken" in value &&
    typeof value.registrationToken === "string" &&
    value.registrationToken &&
    "email" in value &&
    typeof value.email === "string" &&
    value.email
  ) {
    return {
      registrationToken: value.registrationToken,
      email: value.email,
    };
  }

  clearRegistrationSession();
  return null;
}

export function clearRegistrationSession(): void {
  window.sessionStorage.removeItem(REGISTRATION_SESSION_KEY);
}
