import {
  alpha,
  createTheme,
  type PaletteOptions,
  type Theme,
  type ThemeOptions,
} from "@mui/material/styles";

import type { CustomPalette, ThemeMode } from "./theme.types";
declare module "@mui/material/styles" {
  interface Palette {
    custom: CustomPalette;
  }
  interface PaletteOptions {
    custom?: CustomPalette;
  }
}

// ==========================================
// Design Tokens
// ==========================================

const RADIUS = { sm: 6, md: 8, lg: 12 } as const;

const typography: ThemeOptions["typography"] = {
  fontFamily:
    '"Inter", system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',

  h1: {
    fontSize: "28px",
    fontWeight: 700,
    lineHeight: 1.3,
    letterSpacing: "-0.02em",
  },
  h2: {
    fontSize: "24px",
    fontWeight: 700,
    lineHeight: 1.4,
    letterSpacing: "-0.01em",
  },
  h3: { fontSize: "20px", fontWeight: 600, lineHeight: 1.4 },
  h4: { fontSize: "18px", fontWeight: 600, lineHeight: 1.5 },
  h5: { fontSize: "16px", fontWeight: 600, lineHeight: 1.5 },
  h6: { fontSize: "14px", fontWeight: 600, lineHeight: 1.5 },

  body1: { fontSize: "14px", fontWeight: 400, lineHeight: 1.6 },
  body2: { fontSize: "13px", fontWeight: 400, lineHeight: 1.6 },

  button: {
    fontSize: "14px",
    fontWeight: 600,
    textTransform: "none",
    letterSpacing: "0.01em",
  },

  caption: { fontSize: "12px", fontWeight: 400, lineHeight: 1.5 },
};

// ==========================================
// Color Palettes
// ==========================================

type AppPalette = Omit<PaletteOptions, "mode"> & { custom: CustomPalette };

const palettes: Record<ThemeMode, AppPalette> = {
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

    background: { default: "#F8FAF7", paper: "#FFFFFF" },
    text: { primary: "#17211B", secondary: "#647067", disabled: "#9CA3AF" },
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
      sidebarText: "#F1F5F9",
      sidebarTextMuted: "#94A3B8",
      surfaceSecondary: "#F1F5F0",
      primaryText: "#4D7C0F",
      scrollbarThumb: "#CBD5E1",
      scrollbarTrack: "#F8FAF7",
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

    background: { default: "#0B1220", paper: "#111827" },
    text: { primary: "#F1F5F9", secondary: "#94A3B8", disabled: "#64748B" },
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
      sidebarText: "#F1F5F9",
      sidebarTextMuted: "#94A3B8",
      surfaceSecondary: "#1F2937",
      primaryText: "#A3E635",
      scrollbarThumb: "#475569",
      scrollbarTrack: "#0B1220",
    },
  },
};

// ==========================================
// Theme Builder (two-phase composition)
// ==========================================

const buildTheme = (mode: ThemeMode): Theme => {
  // Phase 1: base theme → palette resolved by MUI
  const baseTheme = createTheme({
    palette: { mode, ...palettes[mode] },
    typography,
    shape: { borderRadius: RADIUS.md },
    spacing: 8,
  });

  const { palette, transitions } = baseTheme;

  const elevatedShadow =
    mode === "dark"
      ? "0 12px 32px rgba(0, 0, 0, 0.55)"
      : "0 12px 32px rgba(15, 23, 42, 0.10)";

  const focusRing = `0 0 0 3px ${alpha(palette.primary.main, mode === "dark" ? 0.25 : 0.35)}`;

  const fastTransition = (props: string[]) =>
    transitions.create(props, { duration: transitions.duration.shorter });

  // Phase 2: component overrides read from theme.palette
  const components: ThemeOptions["components"] = {
    // ======================================
    // CssBaseline
    // ======================================
    MuiCssBaseline: {
      styleOverrides: {
        body: {
          scrollbarColor: `${palette.custom.scrollbarThumb} ${palette.custom.scrollbarTrack}`,
          scrollbarWidth: "thin",
        },
        "*::-webkit-scrollbar": { width: 8, height: 8 },
        "*::-webkit-scrollbar-track": {
          backgroundColor: palette.custom.scrollbarTrack,
        },
        "*::-webkit-scrollbar-thumb": {
          backgroundColor: palette.custom.scrollbarThumb,
          borderRadius: RADIUS.md,
          border: `2px solid ${palette.custom.scrollbarTrack}`,
        },
        "*::-webkit-scrollbar-thumb:hover": {
          backgroundColor: palette.text.secondary,
        },
        "::selection": { backgroundColor: alpha(palette.primary.main, 0.35) },
        "input:-webkit-autofill, input:-webkit-autofill:hover, input:-webkit-autofill:focus, input:-webkit-autofill:active":
          {
            WebkitTextFillColor: palette.text.primary,
            caretColor: palette.text.primary,
            transition:
              "background-color 50000s ease-in-out 0s, color 50000s ease-in-out 0s",
          },
      },
    },

    // ======================================
    // Buttons
    // ======================================
    MuiButton: {
      defaultProps: { disableElevation: true },
      styleOverrides: {
        root: ({ ownerState }) => ({
          minHeight: 40,
          padding: "8px 16px",
          borderRadius: RADIUS.md,
          fontWeight: 600,
          transition: fastTransition([
            "background-color",
            "border-color",
            "color",
            "box-shadow",
          ]),

          "&.Mui-focusVisible": { boxShadow: focusRing },

          // Readable primary text on light surfaces
          ...(ownerState.color === "primary" &&
            ownerState.variant !== "contained" && {
              color: palette.custom.primaryText,
            }),

          // Neutral outlined primary
          ...(ownerState.color === "primary" &&
            ownerState.variant === "outlined" && {
              borderColor: palette.divider,
              "&:hover": {
                borderColor: palette.custom.primaryText,
                backgroundColor: palette.action.hover,
              },
            }),
        }),
        sizeSmall: { minHeight: 32, padding: "4px 12px", fontSize: 13 },
        sizeLarge: { minHeight: 48, padding: "10px 24px", fontSize: 15 },
      },
    },

    MuiIconButton: {
      styleOverrides: {
        root: {
          borderRadius: RADIUS.md,
          transition: fastTransition(["background-color", "color"]),
          "&.Mui-focusVisible": { boxShadow: focusRing },
        },
      },
    },

    // ======================================
    // Surfaces
    // ======================================
    MuiPaper: {
      styleOverrides: {
        root: { backgroundImage: "none" },
        rounded: { borderRadius: RADIUS.lg },
      },
    },

    MuiCard: {
      styleOverrides: {
        root: {
          border: `1px solid ${palette.divider}`,
          borderRadius: RADIUS.lg,
          boxShadow: "none",
          backgroundImage: "none",
        },
      },
    },

    MuiPopover: {
      styleOverrides: {
        paper: {
          marginTop: 4,
          border: `1px solid ${palette.divider}`,
          borderRadius: RADIUS.md,
          boxShadow: elevatedShadow,
        },
      },
    },

    MuiDialog: {
      styleOverrides: {
        paper: {
          borderRadius: RADIUS.lg,
          backgroundImage: "none",
          border: mode === "dark" ? `1px solid ${palette.divider}` : "none",
          boxShadow: elevatedShadow,
        },
      },
    },

    MuiDialogTitle: {
      styleOverrides: { root: { fontSize: 18, fontWeight: 600 } },
    },

    // ======================================
    // Text Fields
    // ======================================
    MuiOutlinedInput: {
      styleOverrides: {
        root: {
          borderRadius: RADIUS.md,
          transition: fastTransition(["box-shadow"]),

          "& .MuiOutlinedInput-notchedOutline": {
            borderColor: palette.divider,
            transition: fastTransition(["border-color"]),
          },

          // Do NOT override error / disabled / focused states
          "&:hover:not(.Mui-disabled):not(.Mui-error):not(.Mui-focused) .MuiOutlinedInput-notchedOutline":
            { borderColor: palette.text.secondary },

          "&.Mui-focused:not(.Mui-error)": { boxShadow: focusRing },

          "&.Mui-focused:not(.Mui-error) .MuiOutlinedInput-notchedOutline": {
            borderColor: palette.primary.dark,
            borderWidth: 1,
          },
        },
      },
    },

    MuiInputLabel: {
      styleOverrides: {
        root: {
          fontSize: 14,
          "&.Mui-focused:not(.Mui-error)": {
            color: palette.custom.primaryText,
          },
        },
      },
    },

    MuiCheckbox: {
      styleOverrides: {
        root: ({ ownerState }) =>
          ownerState.color === "primary"
            ? {
                "&.Mui-checked, &.MuiCheckbox-indeterminate": {
                  color: palette.custom.primaryText,
                },
              }
            : {},
      },
    },

    MuiRadio: {
      styleOverrides: {
        root: ({ ownerState }) =>
          ownerState.color === "primary"
            ? { "&.Mui-checked": { color: palette.custom.primaryText } }
            : {},
      },
    },

    // ======================================
    // Navigation
    // ======================================
    MuiLink: {
      defaultProps: { underline: "hover" },
      styleOverrides: {
        root: ({ ownerState }) => ({
          fontWeight: 500,
          ...(ownerState.color === "primary" && {
            color: palette.custom.primaryText,
          }),
        }),
      },
    },

    MuiTabs: {
      styleOverrides: {
        indicator: {
          height: 3,
          borderRadius: "3px 3px 0 0",
          backgroundColor: palette.custom.primaryText,
        },
      },
    },

    MuiTab: {
      styleOverrides: {
        root: {
          minHeight: 44,
          fontWeight: 600,
          "&.Mui-selected": { color: palette.custom.primaryText },
        },
      },
    },

    // ======================================
    // Tables
    // ======================================
    MuiTableCell: {
      styleOverrides: {
        root: {
          borderBottom: `1px solid ${palette.divider}`,
          padding: "14px 16px",
          fontSize: 13,
        },
        head: {
          fontSize: 12,
          fontWeight: 600,
          textTransform: "uppercase",
          letterSpacing: "0.04em",
          whiteSpace: "nowrap",
          color: palette.text.secondary,
          backgroundColor: palette.background.default,
        },
        sizeSmall: { padding: "8px 12px" },
      },
    },

    MuiTableRow: {
      styleOverrides: {
        root: {
          transition: fastTransition(["background-color"]),
          // Hover on body rows only (not header)
          ".MuiTableBody-root &:hover": {
            backgroundColor: palette.action.hover,
          },
          "&.Mui-selected, &.Mui-selected:hover": {
            backgroundColor: palette.action.selected,
          },
          ".MuiTableBody-root &:last-of-type > .MuiTableCell-root": {
            borderBottom: 0,
          },
        },
      },
    },

    // ======================================
    // Data Display
    // ======================================
    MuiChip: {
      styleOverrides: {
        root: { borderRadius: RADIUS.sm, fontWeight: 600, fontSize: 12 },
        sizeSmall: { height: 24 },
      },
    },

    MuiTooltip: {
      styleOverrides: {
        tooltip: { fontSize: 12, borderRadius: RADIUS.sm, padding: "6px 10px" },
      },
    },

    MuiAlert: {
      styleOverrides: {
        root: { borderRadius: RADIUS.md, fontSize: 13, alignItems: "center" },
      },
    },

    // ======================================
    // AppBar
    // ======================================
    MuiAppBar: {
      defaultProps: { elevation: 0 },
      styleOverrides: {
        root: {
          backgroundColor: alpha(palette.background.paper, 0.85),
          backdropFilter: "saturate(180%) blur(8px)",
          color: palette.text.primary,
          borderBottom: `1px solid ${palette.divider}`,
          backgroundImage: "none",
        },
      },
    },

    // ======================================
    // Drawer (Sidebar)
    // ======================================
    MuiDrawer: {
      styleOverrides: {
        paper: {
          backgroundColor: palette.custom.sidebar,
          color: palette.custom.sidebarText,
          border: "none",
          backgroundImage: "none",

          "& .MuiListItemButton-root": {
            margin: "2px 8px",
            borderRadius: RADIUS.md,
            color: palette.custom.sidebarTextMuted,
            transition: fastTransition(["background-color", "color"]),

            "&:hover": {
              backgroundColor: palette.custom.sidebarHover,
              color: palette.custom.sidebarText,
            },
            "&.Mui-selected, &.Mui-selected:hover": {
              backgroundColor: palette.custom.sidebarActive,
              color: palette.primary.main,
            },
            "&.Mui-focusVisible": {
              outline: `2px solid ${palette.primary.main}`,
              outlineOffset: -2,
            },
          },

          "& .MuiListItemIcon-root": { color: "inherit", minWidth: 36 },

          "& .MuiListSubheader-root": {
            backgroundColor: "transparent",
            color: palette.custom.sidebarTextMuted,
            fontSize: 11,
            fontWeight: 600,
            letterSpacing: "0.08em",
            textTransform: "uppercase",
            lineHeight: "32px",
          },

          "& .MuiDivider-root": {
            borderColor: alpha(palette.custom.sidebarText, 0.08),
          },
        },
      },
    },
  };

  return createTheme(baseTheme, { components });
};

// ==========================================
// Public API (cached — built once per mode)
// ==========================================

const themeCache = new Map<ThemeMode, Theme>();

export const createAppTheme = (mode: ThemeMode): Theme => {
  const cached = themeCache.get(mode);
  if (cached) return cached;

  const theme = buildTheme(mode);
  themeCache.set(mode, theme);
  return theme;
};
