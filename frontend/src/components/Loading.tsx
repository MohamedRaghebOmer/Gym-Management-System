import { Box, CircularProgress } from "@mui/material";

export default function Loading() {
  return (
    <Box
      role="status"
      aria-label="Loading"
      sx={{
        minHeight: "100vh",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
      }}
    >
      <CircularProgress />
    </Box>
  );
}
