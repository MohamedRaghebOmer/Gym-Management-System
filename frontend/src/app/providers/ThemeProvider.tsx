import { useEffect, useMemo, useState, type ReactNode } from "react";
import { ThemeProvider as MuiThemeProvider, CssBaseline } from "@mui/material";
import { createAppTheme } from "../../theme/theme";
import type { ThemeMode } from "../../theme/theme.types";
import { ThemeContext } from "./ThemeContext";

interface AppThemeProviderProps {
  children: ReactNode;
}

const STORAGE_KEY = "gym-theme-mode";

const getInitialMode = (): ThemeMode => {
  try {
    const savedMode = localStorage.getItem(STORAGE_KEY);

    if (savedMode === "light" || savedMode === "dark") {
      return savedMode;
    }
  } catch {
    // Ignore unavailable localStorage.
  }

  return "light";
};

export default function AppThemeProvider({ children }: AppThemeProviderProps) {
  const [mode, setMode] = useState<ThemeMode>(getInitialMode);

  const theme = useMemo(() => createAppTheme(mode), [mode]);

  // Store the new theme mode to the local storage
  useEffect(() => {
    try {
      localStorage.setItem(STORAGE_KEY, mode);
    } catch {
      // Ignore unavailable localStorage.
    }
  }, [mode]);

  const toggleTheme = () => {
    setMode((currentMode) => (currentMode === "light" ? "dark" : "light"));
  };

  const contextValue = useMemo(
    () => ({
      mode,
      toggleTheme,
      setMode,
    }),
    [mode],
  );

  return (
    <ThemeContext.Provider value={contextValue}>
      <MuiThemeProvider theme={theme}>
        <CssBaseline />
        {children}
      </MuiThemeProvider>
    </ThemeContext.Provider>
  );
}
