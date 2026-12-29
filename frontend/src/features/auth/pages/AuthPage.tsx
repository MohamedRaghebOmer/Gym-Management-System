import AuthBackground from "../components/AuthBackground";
import SignInForm from "../components/SignInForm";
import ThemeToggle from "../../../components/ThemeToggle";
import { Box } from "@mui/material";
import { Navigate, useNavigate, useLocation } from "react-router";
import { useAuth } from "../hooks/useAuth";
import Loading from "../../../components/Loading";

export default function AuthPage() {
  const { signIn, isAuthenticated, isLoading } = useAuth();

  const navigate = useNavigate();
  const location = useLocation();

  const from =
    (location.state as { from?: { pathname?: string } } | null)?.from
      ?.pathname ?? "/dashboard";

  if (isLoading) return <Loading />;

  if (isAuthenticated) {
    return <Navigate to="/dashboard" replace />;
  }

  return (
    <AuthBackground>
      <Box
        sx={{
          position: "fixed",
          top: 16,
          right: 16,
          zIndex: 10,
        }}
      >
        <ThemeToggle />
      </Box>

      <SignInForm
        onSubmit={async (values) => {
          await signIn(
            {
              identifier: values.identifier,
              password: values.password,
              rememberMe: values.rememberMe,
            }
          );

          navigate(from, { replace: true });
        }}
        onContinueWithEmail={() => navigate("/register")}
        onGoogleSignIn={() => {}}
      />
    </AuthBackground>
  );
}
