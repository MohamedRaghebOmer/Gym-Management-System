declare module "@mui/material/styles" {
  interface Palette {
    custom: {
      sidebar: string;
      sidebarHover: string;
      sidebarActive: string;
      surfaceSecondary: string;
    };
  }

  interface PaletteOptions {
    custom?: {
      sidebar?: string;
      sidebarHover?: string;
      sidebarActive?: string;
      surfaceSecondary?: string;
    };
  }
}

export type ThemeMode = "light" | "dark";
