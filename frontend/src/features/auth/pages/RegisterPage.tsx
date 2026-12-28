import { Box } from "@mui/material";
import { Navigate, useNavigate } from "react-router";
import Loading from "../../../components/Loading";
import ThemeToggle from "../../../components/ThemeToggle";
import AuthBackground from "../components/AuthBackground";
import RegisterForm from "../components/RegisterForm";
import { useAuth } from "../hooks/useAuth";

export default function RegisterPage() {
  const { register, isAuthenticated, isLoading } = useAuth();
  const navigate = useNavigate();

  if (isLoading) return <Loading />;

  if (isAuthenticated) {
    return <Navigate to="/dashboard" replace />;
  }

  return (
    <AuthBackground>
      <Box sx={{ position: "fixed", top: 16, right: 16, zIndex: 10 }}>
        <ThemeToggle />
      </Box>

      <RegisterForm
        onSubmit={async (values) => {
          await register(values);
          navigate("/dashboard", { replace: true });
        }}
      />
    </AuthBackground>
  );
}
