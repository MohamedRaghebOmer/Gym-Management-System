import "@mui/material/styles";

export type ThemeMode = "light" | "dark";

export interface CustomPalette {
  sidebar: string;
  sidebarHover: string;
  sidebarActive: string;
  sidebarText: string;
  sidebarTextMuted: string;
  surfaceSecondary: string;
  /** Accessible primary color for text / thin UI on surfaces */
  primaryText: string;
  scrollbarThumb: string;
  scrollbarTrack: string;
}

declare module "@mui/material/styles" {
  interface Palette {
    custom: CustomPalette;
  }
  interface PaletteOptions {
    custom?: CustomPalette;
  }
}
