import { useState } from "react";
import { Box, Button, Stack } from "@mui/material";
import { Navigate, useNavigate } from "react-router";
import Loading from "../../../components/Loading";
import ThemeToggle from "../../../components/ThemeToggle";
import AuthBackground from "../components/AuthBackground";
import RegisterForm from "../components/RegisterForm";
import { useAuth } from "../hooks/useAuth";
import {
  clearRegistrationSession,
  getRegistrationSession,
} from "../utils/registration-session";

export default function CompleteRegistrationPage() {
  const { completeRegistration, isAuthenticated, isLoading } = useAuth();
  const navigate = useNavigate();
  const [registrationSession] = useState(getRegistrationSession);

  if (isLoading) return <Loading />;
  if (isAuthenticated) return <Navigate to="/dashboard" replace />;
  if (!registrationSession) return <Navigate to="/register" replace />;

  return (
    <AuthBackground>
      <Box sx={{ position: "fixed", top: 16, right: 16, zIndex: 10 }}>
        <ThemeToggle />
      </Box>

      <Stack spacing={1} sx={{ width: "100%", alignItems: "center" }}>
        <RegisterForm
          email={registrationSession.email}
          registrationToken={registrationSession.registrationToken}
          onSubmit={async (values) => {
            await completeRegistration(values);
            clearRegistrationSession();
            navigate("/dashboard", { replace: true });
          }}
        />
        <Button
          type="button"
          onClick={() => {
            clearRegistrationSession();
            navigate("/register", {
              replace: true,
              state: { email: registrationSession.email },
            });
          }}
        >
          Change email address
        </Button>
      </Stack>
    </AuthBackground>
  );
}
