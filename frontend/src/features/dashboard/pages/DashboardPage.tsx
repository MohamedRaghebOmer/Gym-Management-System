import { Button, Typography } from "@mui/material";
import { logout } from "../../auth/api/auth.api";

function LogoutButtonClick() {
  logout();
  setTimeout(() => {
    window.location.reload();
  }, 500);
}

export default function DashboardPage() {
  return (
    <>
      <Typography variant="h1">Dashboard</Typography>
      <Button variant="contained" color="primary" onClick={LogoutButtonClick}>
        Logout
      </Button>
    </>
  );
}
