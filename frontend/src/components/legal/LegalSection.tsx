import type { ReactNode } from "react";
import Box from "@mui/material/Box";
import Divider from "@mui/material/Divider";
import Stack from "@mui/material/Stack";
import Typography from "@mui/material/Typography";
import { useTheme } from "@mui/material/styles";

export interface LegalSectionItem {
  id: string;
  title: string;
  icon: ReactNode;
  content: ReactNode;
}

interface LegalSectionProps {
  section: LegalSectionItem;
  showDivider?: boolean;
}

export default function LegalSection({
  section,
  showDivider = true,
}: LegalSectionProps) {
  const theme = useTheme();
  const headingId = `${section.id}-heading`;

  return (
    <Box
      component="section"
      id={section.id}
      aria-labelledby={headingId}
      sx={{
        scrollMarginTop: theme.spacing(12),
      }}
    >
      <Stack
        direction="row"
        spacing={1.5}
        sx={{ alignItems: "center", mb: 2 }}
      >
        <Box
          aria-hidden="true"
          sx={{
            width: 36,
            height: 36,
            display: "flex",
            alignItems: "center",
            justifyContent: "center",
            borderRadius: 1,
            bgcolor: theme.palette.action.hover,
            color: theme.palette.custom.primaryText,
            border: `1px solid ${theme.palette.divider}`,
            flexShrink: 0,
            "& svg": { fontSize: 20 },
          }}
        >
          {section.icon}
        </Box>

        <Typography id={headingId} component="h2" variant="h3">
          {section.title}
        </Typography>
      </Stack>

      <Box
        sx={{
          pl: { xs: 0, sm: 6 },
          "& p": {
            mb: 2,
            color: theme.palette.text.secondary,
            fontSize: theme.typography.body1.fontSize,
            lineHeight: 1.75,
          },
          "& p:last-child": {
            mb: 0,
          },
          "& ul": {
            pl: 3,
            mt: 0,
            mb: 2,
          },
          "& li": {
            color: theme.palette.text.secondary,
            fontSize: theme.typography.body1.fontSize,
            lineHeight: 1.75,
            mb: 0.75,
          },
          "& strong": {
            color: theme.palette.text.primary,
            fontWeight: 600,
          },
          "& a": {
            color: theme.palette.custom.primaryText,
            fontWeight: 500,
            textDecoration: "underline",
            textUnderlineOffset: "3px",
          },
          "& a:focus-visible": {
            outline: `2px solid ${theme.palette.primary.dark}`,
            outlineOffset: 2,
            borderRadius: 0.5,
          },
        }}
      >
        {section.content}
      </Box>

      {showDivider && <Divider sx={{ my: 4 }} />}
    </Box>
  );
}
