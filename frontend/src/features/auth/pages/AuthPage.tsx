import AuthBackground from "../components/AuthBackground";
import SignInForm from "../components/SignInForm";
import ThemeToggle from "../../../components/ThemeToggle";
import { Box } from "@mui/material";

export default function AuthPage() {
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
        onSubmit={() => {}}
        onContinueWithEmail={() => {}}
        onGoogleSignIn={() => {}}
      />
    </AuthBackground>
  );
}
