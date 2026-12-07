import { createTheme, type ThemeOptions } from "@mui/material/styles";

import type { ThemeMode } from "./theme.types";

// ==========================================
// Design Tokens
// ==========================================

const designTokens = {
  typography: {
    fontFamily: '"Inter", sans-serif',

    h1: {
      fontSize: "28px",
      fontWeight: 700,
      lineHeight: 1.3,
    },

    h2: {
      fontSize: "24px",
      fontWeight: 700,
      lineHeight: 1.4,
    },

    h3: {
      fontSize: "20px",
      fontWeight: 600,
      lineHeight: 1.4,
    },

    h4: {
      fontSize: "18px",
      fontWeight: 600,
      lineHeight: 1.5,
    },

    h5: {
      fontSize: "16px",
      fontWeight: 600,
      lineHeight: 1.5,
    },

    h6: {
      fontSize: "14px",
      fontWeight: 600,
      lineHeight: 1.5,
    },

    body1: {
      fontSize: "14px",
      fontWeight: 400,
      lineHeight: 1.6,
    },

    body2: {
      fontSize: "13px",
      fontWeight: 400,
      lineHeight: 1.6,
    },

    button: {
      fontSize: "14px",
      fontWeight: 600,
      textTransform: "none" as const,
    },

    caption: {
      fontSize: "12px",
      fontWeight: 400,
      lineHeight: 1.5,
    },
  },

  shape: {
    borderRadius: 8,
  },
};

// ==========================================
// Color Palettes
// ==========================================

const palettes = {
  light: {
    primary: {
      main: "#A3E635",
      dark: "#84CC16",
      light: "#D9F99D",
      contrastText: "#17211B",
    },

    secondary: {
      main: "#1E293B",
      dark: "#0F172A",
      light: "#334155",
      contrastText: "#FFFFFF",
    },

    background: {
      default: "#F8FAF7",
      paper: "#FFFFFF",
    },

    text: {
      primary: "#17211B",
      secondary: "#647067",
      disabled: "#9CA3AF",
    },

    divider: "#E5EAE3",

    success: {
      main: "#15803D",
      light: "#DCFCE7",
      dark: "#166534",
      contrastText: "#FFFFFF",
    },

    warning: {
      main: "#B45309",
      light: "#FEF3C7",
      dark: "#92400E",
      contrastText: "#FFFFFF",
    },

    error: {
      main: "#DC2626",
      light: "#FEE2E2",
      dark: "#B91C1C",
      contrastText: "#FFFFFF",
    },

    info: {
      main: "#2563EB",
      light: "#DBEAFE",
      dark: "#1D4ED8",
      contrastText: "#FFFFFF",
    },

    action: {
      active: "#647067",
      hover: "#F1F5F0",
      selected: "#ECFCCB",
      disabled: "#9CA3AF",
      disabledBackground: "#F1F5F0",
    },

    custom: {
      sidebar: "#111827",
      sidebarHover: "#1F2937",
      sidebarActive: "#263A26",
      surfaceSecondary: "#F1F5F0",
    },
  },

  dark: {
    primary: {
      main: "#A3E635",
      dark: "#84CC16",
      light: "#BEF264",
      contrastText: "#17211B",
    },

    secondary: {
      main: "#94A3B8",
      dark: "#64748B",
      light: "#CBD5E1",
      contrastText: "#0F172A",
    },

    background: {
      default: "#0B1220",
      paper: "#111827",
    },

    text: {
      primary: "#F1F5F9",
      secondary: "#94A3B8",
      disabled: "#64748B",
    },

    divider: "#273449",

    success: {
      main: "#4ADE80",
      light: "#14532D",
      dark: "#22C55E",
      contrastText: "#052E16",
    },

    warning: {
      main: "#FBBF24",
      light: "#78350F",
      dark: "#F59E0B",
      contrastText: "#451A03",
    },

    error: {
      main: "#F87171",
      light: "#7F1D1D",
      dark: "#EF4444",
      contrastText: "#450A0A",
    },

    info: {
      main: "#60A5FA",
      light: "#1E3A8A",
      dark: "#3B82F6",
      contrastText: "#172554",
    },

    action: {
      active: "#94A3B8",
      hover: "#1F2937",
      selected: "#263A26",
      disabled: "#64748B",
      disabledBackground: "#1F2937",
    },

    custom: {
      sidebar: "#080E19",
      sidebarHover: "#1F2937",
      sidebarActive: "#263A26",
      surfaceSecondary: "#1F2937",
    },
  },
};

// ==========================================
// Theme Factory
// ==========================================

export const createAppTheme = (mode: ThemeMode) => {
  const colors = palettes[mode];

  const themeOptions: ThemeOptions = {
    palette: {
      mode,

      primary: colors.primary,
      secondary: colors.secondary,

      background: colors.background,

      text: colors.text,

      divider: colors.divider,

      success: colors.success,
      warning: colors.warning,
      error: colors.error,
      info: colors.info,

      action: colors.action,

      custom: colors.custom,
    },

    typography: designTokens.typography,

    shape: designTokens.shape,

    spacing: 8,

    components: {
      // ======================================
      // Buttons
      // ======================================

      MuiButton: {
        defaultProps: {
          disableElevation: true,
        },

        styleOverrides: {
          root: {
            minHeight: 40,
            borderRadius: 8,
            padding: "8px 16px",
            fontWeight: 600,

            // Primary Button
            "&.MuiButton-containedPrimary": {
              backgroundColor: colors.primary.main,
              color: colors.primary.contrastText,

              "&:hover": {
                backgroundColor: colors.primary.dark,
              },
            },

            // Outlined Button
            "&.MuiButton-outlined": {
              borderColor: colors.divider,
            },
          },
        },
      }, // ======================================
      // Cards
      // ======================================

      MuiCard: {
        styleOverrides: {
          root: {
            border: `1px solid ${colors.divider}`,
            borderRadius: 12,
            boxShadow: "none",
            backgroundImage: "none",
          },
        },
      },

      // ======================================
      // Paper
      // ======================================

      MuiPaper: {
        styleOverrides: {
          root: {
            backgroundImage: "none",
          },

          rounded: {
            borderRadius: 12,
          },
        },
      },

      // ======================================
      // Text Fields
      // ======================================

      MuiOutlinedInput: {
        styleOverrides: {
          root: {
            borderRadius: 8,

            "& .MuiOutlinedInput-notchedOutline": {
              borderColor: colors.divider,
            },

            "&:hover .MuiOutlinedInput-notchedOutline": {
              borderColor: colors.text.secondary,
            },

            "&.Mui-focused .MuiOutlinedInput-notchedOutline": {
              borderColor: colors.primary.dark,
              borderWidth: 2,
            },
          },
        },
      },

      MuiInputLabel: {
        styleOverrides: {
          root: {
            fontSize: 14,
          },
        },
      },

      // ======================================
      // Tables
      // ======================================

      MuiTableCell: {
        styleOverrides: {
          root: {
            borderBottom: `1px solid ${colors.divider}`,
            padding: "14px 16px",
            fontSize: 13,
          },

          head: {
            fontWeight: 600,
            color: colors.text.secondary,
            backgroundColor: colors.background.default,
          },
        },
      },

      MuiTableRow: {
        styleOverrides: {
          root: {
            "&:hover": {
              backgroundColor: colors.action.hover,
            },
          },
        },
      },

      // ======================================
      // Chips
      // ======================================

      MuiChip: {
        styleOverrides: {
          root: {
            borderRadius: 6,
            fontWeight: 600,
            fontSize: 12,
          },
        },
      },

      // ======================================
      // Dialogs
      // ======================================

      MuiDialog: {
        styleOverrides: {
          paper: {
            borderRadius: 12,
            backgroundImage: "none",
          },
        },
      },

      // ======================================
      // AppBar
      // ======================================

      MuiAppBar: {
        defaultProps: {
          elevation: 0,
        },

        styleOverrides: {
          root: {
            backgroundColor: colors.background.paper,
            color: colors.text.primary,
            borderBottom: `1px solid ${colors.divider}`,
            backgroundImage: "none",
          },
        },
      },

      // ======================================
      // Drawer
      // ======================================

      MuiDrawer: {
        styleOverrides: {
          paper: {
            backgroundColor: colors.custom.sidebar,
            color: "#F1F5F9",
            border: "none",
            backgroundImage: "none",
          },
        },
      },

      // ======================================
      // Tooltips
      // ======================================

      MuiTooltip: {
        styleOverrides: {
          tooltip: {
            fontSize: 12,
            borderRadius: 6,
          },
        },
      },

      // ======================================
      // Alerts
      // ======================================

      MuiAlert: {
        styleOverrides: {
          root: {
            borderRadius: 8,
            fontSize: 13,
          },
        },
      },

      // ======================================
      // CssBaseline
      // ======================================

      MuiCssBaseline: {
        styleOverrides: {
          body: {
            scrollbarColor:
              mode === "dark" ? "#475569 #111827" : "#CBD5E1 #F8FAF7",

            scrollbarWidth: "thin",
          },

          "*::-webkit-scrollbar": {
            width: 8,
            height: 8,
          },

          "*::-webkit-scrollbar-thumb": {
            backgroundColor: mode === "dark" ? "#475569" : "#CBD5E1",

            borderRadius: 8,
          },

          "*::-webkit-scrollbar-track": {
            backgroundColor: colors.background.default,
          },
        },
      },
    },
  };

  return createTheme(themeOptions);
};
