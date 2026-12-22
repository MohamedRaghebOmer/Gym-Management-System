import DarkModeRounded from "@mui/icons-material/DarkModeRounded";
import LightModeRounded from "@mui/icons-material/LightModeRounded";
import IconButton from "@mui/material/IconButton";
import Stack from "@mui/material/Stack";
import Tooltip from "@mui/material/Tooltip";
import { alpha } from "@mui/material/styles";

import useThemeMode from "../hooks/useThemeMode";

const OPTIONS = [
  { value: "light", label: "Light mode", Icon: LightModeRounded },
  { value: "dark", label: "Dark mode", Icon: DarkModeRounded },
] as const;

export default function ThemeToggle() {
  const { mode, toggleTheme } = useThemeMode();

  return (
    <Stack
      direction="row"
      spacing={0.5}
      role="radiogroup"
      aria-label="Theme"
      sx={{
        display: "inline-flex",
        p: 0.5,
        borderRadius: "999px",
        border: 1,
        borderColor: "divider",
        bgcolor: "background.paper",
      }}
    >
      {OPTIONS.map(({ value, label, Icon }) => {
        const selected = mode === value;

        return (
          <Tooltip key={value} title={label}>
            <IconButton
              role="radio"
              aria-checked={selected}
              aria-label={label}
              onClick={selected ? undefined : toggleTheme}
              disableRipple={selected}
              sx={(theme) => {
                const isLight = theme.palette.mode === "light";
                const { primary } = theme.palette;

                const activeBg = isLight
                  ? primary.light
                  : alpha(primary.main, 0.18);
                const activeRing = `inset 0 0 0 1px ${alpha(
                  isLight ? primary.dark : primary.main,
                  isLight ? 0.35 : 0.4,
                )}`;
                const focusRing = `0 0 0 3px ${alpha(primary.main, 0.35)}`;

                return {
                  width: 48,
                  height: 36,
                  borderRadius: "999px",
                  cursor: selected ? "default" : "pointer",

                  color: selected
                    ? isLight
                      ? "text.primary"
                      : "primary.main"
                    : "text.secondary",
                  bgcolor: selected ? activeBg : "transparent",
                  boxShadow: selected ? activeRing : "none",

                  transition: theme.transitions.create(
                    ["background-color", "color", "box-shadow"],
                    { duration: theme.transitions.duration.short },
                  ),

                  "&:hover": {
                    bgcolor: selected ? activeBg : "action.hover",
                  },

                  "&.Mui-focusVisible": {
                    boxShadow: selected
                      ? `${activeRing}, ${focusRing}`
                      : focusRing,
                  },
                };
              }}
            >
              <Icon sx={{ fontSize: 20 }} />
            </IconButton>
          </Tooltip>
        );
      })}
    </Stack>
  );
}
