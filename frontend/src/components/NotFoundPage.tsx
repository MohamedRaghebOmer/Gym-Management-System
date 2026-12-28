import { Box, Button, Typography } from "@mui/material";
import { Link } from "react-router";

export default function NotFoundPage() {
  return (
    <Box
      sx={{
        minHeight: "100vh",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        px: 3,
        textAlign: "center",
      }}
    >
      <Box
        sx={{
          display: "flex",
          flexDirection: "column",
          alignItems: "center",
          gap: 2,
        }}
      >
        <Typography color="primary" variant="h1">
          404
        </Typography>
        <Typography component="h2" variant="h4">
          Page not found
        </Typography>
        <Typography color="text.secondary">
          The page you’re looking for doesn’t exist or may have moved.
        </Typography>
        <Button component={Link} to="/" variant="contained">
          Go to home
        </Button>
      </Box>
    </Box>
  );
}
