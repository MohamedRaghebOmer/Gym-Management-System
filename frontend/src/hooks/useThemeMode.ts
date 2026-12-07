import { useContext } from "react";
import { ThemeContext } from "../app/providers/ThemeContext";

export default function useThemeMode() {
  const context = useContext(ThemeContext);

  if (!context) {
    throw new Error("useThemeMode must be used within AppThemeProvider");
  }

  return context;
}
