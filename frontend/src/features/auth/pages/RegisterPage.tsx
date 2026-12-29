import { Box } from "@mui/material";
import { Navigate, useLocation, useNavigate } from "react-router";
import Loading from "../../../components/Loading";
import ThemeToggle from "../../../components/ThemeToggle";
import AuthBackground from "../components/AuthBackground";
import StartRegistrationForm from "../components/StartRegistrationForm";
import { useAuth } from "../hooks/useAuth";

export default function RegisterPage() {
  const { startRegistration, signIn, isAuthenticated, isLoading } = useAuth();
  const location = useLocation();
  const navigate = useNavigate();
  const initialEmail =
    location.state &&
    typeof location.state === "object" &&
    "email" in location.state &&
    typeof location.state.email === "string"
      ? location.state.email
      : "";

  if (isLoading) return <Loading />;

  if (isAuthenticated) {
    return <Navigate to="/dashboard" replace />;
  }

  return (
    <AuthBackground>
      <Box sx={{ position: "fixed", top: 16, right: 16, zIndex: 10 }}>
        <ThemeToggle />
      </Box>

      <StartRegistrationForm
        initialEmail={initialEmail}
        onSubmitEmail={async (email) => {
          const result = await startRegistration(email);
          if (!result.requiresPassword) {
            navigate(`/verify-email?email=${encodeURIComponent(email)}`, {
              replace: true,
              state: "registration",
            });
          }

          return result;
        }}
        onSubmitPassword={async ({ email, password, rememberMe }) => {
          await signIn({
            identifier: email,
            password,
            rememberMe,
          });
          navigate("/dashboard", { replace: true });
        }}
      />
    </AuthBackground>
  );
}
