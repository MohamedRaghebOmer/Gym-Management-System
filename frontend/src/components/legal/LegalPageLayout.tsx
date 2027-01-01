import { useEffect, type ReactNode } from "react";
import { Link as RouterLink } from "react-router";
import ArrowBackRounded from "@mui/icons-material/ArrowBackRounded";
import ArrowUpwardRounded from "@mui/icons-material/ArrowUpwardRounded";
import FitnessCenterRounded from "@mui/icons-material/FitnessCenterRounded";
import AppBar from "@mui/material/AppBar";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import Chip from "@mui/material/Chip";
import Container from "@mui/material/Container";
import Divider from "@mui/material/Divider";
import Link from "@mui/material/Link";
import Paper from "@mui/material/Paper";
import Stack from "@mui/material/Stack";
import Toolbar from "@mui/material/Toolbar";
import Typography from "@mui/material/Typography";
import { alpha, useTheme } from "@mui/material/styles";
import ThemeToggle from "../ThemeToggle";
import LegalSection, { type LegalSectionItem } from "./LegalSection";
import LegalTableOfContents from "./LegalTableOfContents";

interface LegalPageLayoutProps {
  title: string;
  documentTitle: string;
  metaDescription: string;
  canonicalPath: "/privacy-policy" | "/terms-of-service";
  subtitle: string;
  effectiveDate: string;
  heroIcon: ReactNode;
  sections: LegalSectionItem[];
}

function updateMetaTag(name: string, content: string) {
  let tag = document.querySelector<HTMLMetaElement>(`meta[name="${name}"]`);
  if (!tag) {
    tag = document.createElement("meta");
    tag.name = name;
    document.head.appendChild(tag);
  }
  tag.content = content;
}

function updateCanonicalLink(href: string) {
  let link = document.querySelector<HTMLLinkElement>('link[rel="canonical"]');
  if (!link) {
    link = document.createElement("link");
    link.rel = "canonical";
    document.head.appendChild(link);
  }
  link.href = href;
}

export default function LegalPageLayout({
  title,
  documentTitle,
  metaDescription,
  canonicalPath,
  subtitle,
  effectiveDate,
  heroIcon,
  sections,
}: LegalPageLayoutProps) {
  const theme = useTheme();

  useEffect(() => {
    const previousTitle = document.title;
    document.title = documentTitle;
    updateMetaTag("description", metaDescription);

    if (typeof window !== "undefined") {
      updateCanonicalLink(`${window.location.origin}${canonicalPath}`);
    }

    return () => {
      document.title = previousTitle;
    };
  }, [canonicalPath, documentTitle, metaDescription]);

  const handleBackToTop = () => {
    const reducedMotion =
      typeof window !== "undefined" &&
      window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    window.scrollTo({
      top: 0,
      behavior: reducedMotion ? "auto" : "smooth",
    });
  };

  return (
    <Box
      sx={{
        minHeight: "100vh",
        display: "flex",
        flexDirection: "column",
        bgcolor: theme.palette.background.default,
        color: theme.palette.text.primary,
      }}
    >
      {/* Header */}
      <AppBar position="sticky">
        <Container maxWidth="lg">
          <Toolbar
            disableGutters
            sx={{
              minHeight: 64,
              justifyContent: "space-between",
              gap: 2,
            }}
          >
            <Link
              component={RouterLink}
              to="/login"
              underline="none"
              sx={{
                display: "flex",
                alignItems: "center",
                gap: 1.25,
                color: theme.palette.text.primary,
                fontWeight: 700,
                fontSize: 16,
                letterSpacing: "-0.01em",
              }}
            >
              <Box
                aria-hidden="true"
                sx={{
                  width: 34,
                  height: 34,
                  borderRadius: 1,
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "center",
                  bgcolor: theme.palette.primary.main,
                  color: theme.palette.primary.contrastText,
                }}
              >
                <FitnessCenterRounded fontSize="small" />
              </Box>
              <Box component="span" sx={{ display: { xs: "none", sm: "inline" } }}>
                GYM Management System
              </Box>
              <Box component="span" sx={{ display: { xs: "inline", sm: "none" } }}>
                GYM
              </Box>
            </Link>

            <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
              <ThemeToggle />
              <Button
                component={RouterLink}
                to="/login"
                variant="outlined"
                color="secondary"
                size="small"
                startIcon={<ArrowBackRounded />}
              >
                Back to Login
              </Button>
            </Stack>
          </Toolbar>
        </Container>
      </AppBar>

      {/* Main Content */}
      <Box component="main" sx={{ flex: 1 }}>
        {/* Hero Section */}
        <Box
          sx={{
            borderBottom: `1px solid ${theme.palette.divider}`,
            bgcolor: theme.palette.background.paper,
            py: { xs: 5, md: 7 },
          }}
        >
          <Container maxWidth="lg">
            <Stack spacing={2} sx={{ maxWidth: 760 }}>
              <Stack
                direction="row"
                spacing={1.5}
                sx={{ alignItems: "center", flexWrap: "wrap" }}
              >
                <Chip
                  icon={
                    <Box
                      component="span"
                      aria-hidden="true"
                      sx={{
                        display: "flex",
                        alignItems: "center",
                        color: "inherit",
                        "& svg": { fontSize: 16 },
                      }}
                    >
                      {heroIcon}
                    </Box>
                  }
                  label="Legal Document"
                  size="small"
                  sx={{
                    bgcolor: alpha(
                      theme.palette.primary.main,
                      theme.palette.mode === "dark" ? 0.16 : 0.22,
                    ),
                    color: theme.palette.custom.primaryText,
                    border: `1px solid ${alpha(theme.palette.primary.dark, 0.35)}`,
                  }}
                />
                <Typography variant="body2" color="text.secondary">
                  Effective date: <strong>{effectiveDate}</strong>
                </Typography>
              </Stack>

              <Typography
                component="h1"
                variant="h1"
                sx={{ fontSize: { xs: 28, sm: 34, md: 38 }, lineHeight: 1.2 }}
              >
                {title}
              </Typography>

              <Typography
                variant="body1"
                color="text.secondary"
                sx={{ fontSize: { xs: 14, sm: 15 }, lineHeight: 1.7 }}
              >
                {subtitle}
              </Typography>
            </Stack>
          </Container>
        </Box>

        {/* Body */}
        <Container maxWidth="lg" sx={{ py: { xs: 4, md: 6 } }}>
          <Stack
            direction={{ xs: "column", md: "row" }}
            spacing={{ xs: 0, md: 4 }}
            sx={{ alignItems: { md: "flex-start" } }}
          >
            <LegalTableOfContents sections={sections} />

            <Paper
              elevation={0}
              sx={{
                flex: 1,
                minWidth: 0,
                maxWidth: 820,
                p: { xs: 3, sm: 4, md: 5 },
                border: `1px solid ${theme.palette.divider}`,
                borderRadius: 1.5,
                bgcolor: theme.palette.background.paper,
              }}
            >
              {sections.map((section, index) => (
                <LegalSection
                  key={section.id}
                  section={section}
                  showDivider={index < sections.length - 1}
                />
              ))}

              <Divider sx={{ my: 4 }} />

              <Stack
                direction={{ xs: "column", sm: "row" }}
                spacing={2}
                sx={{
                  alignItems: { xs: "stretch", sm: "center" },
                  justifyContent: "space-between",
                }}
              >
                <Typography variant="body2" color="text.secondary">
                  Last updated: {effectiveDate}
                </Typography>

                <Button
                  type="button"
                  variant="outlined"
                  color="secondary"
                  size="small"
                  onClick={handleBackToTop}
                  startIcon={<ArrowUpwardRounded />}
                >
                  Back to top
                </Button>
              </Stack>
            </Paper>
          </Stack>
        </Container>
      </Box>

      {/* Footer */}
      <Box
        component="footer"
        sx={{
          borderTop: `1px solid ${theme.palette.divider}`,
          bgcolor: theme.palette.background.paper,
          py: 3,
          mt: 4,
        }}
      >
        <Container maxWidth="lg">
          <Stack
            direction={{ xs: "column", sm: "row" }}
            spacing={2}
            sx={{
              alignItems: { xs: "flex-start", sm: "center" },
              justifyContent: "space-between",
            }}
          >
            <Typography variant="body2" color="text.secondary">
              &copy; {new Date().getFullYear()} GYM Management System. All rights
              reserved.
            </Typography>

            <Stack
              direction="row"
              spacing={3}
              sx={{ alignItems: "center", flexWrap: "wrap" }}
            >
              <Link
                component={RouterLink}
                to="/privacy-policy"
                variant="body2"
                color={
                  canonicalPath === "/privacy-policy"
                    ? "primary"
                    : "text.secondary"
                }
                aria-current={
                  canonicalPath === "/privacy-policy" ? "page" : undefined
                }
              >
                Privacy Policy
              </Link>
              <Link
                component={RouterLink}
                to="/terms-of-service"
                variant="body2"
                color={
                  canonicalPath === "/terms-of-service"
                    ? "primary"
                    : "text.secondary"
                }
                aria-current={
                  canonicalPath === "/terms-of-service" ? "page" : undefined
                }
              >
                Terms of Service
              </Link>
              <Link
                component={RouterLink}
                to="/login"
                variant="body2"
                color="text.secondary"
              >
                Back to Login
              </Link>
            </Stack>
          </Stack>
        </Container>
      </Box>
    </Box>
  );
}
