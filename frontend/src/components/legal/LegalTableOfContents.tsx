import { useEffect, useState } from "react";
import ExpandMoreRounded from "@mui/icons-material/ExpandMoreRounded";
import FormatListBulletedRounded from "@mui/icons-material/FormatListBulletedRounded";
import Accordion from "@mui/material/Accordion";
import AccordionDetails from "@mui/material/AccordionDetails";
import AccordionSummary from "@mui/material/AccordionSummary";
import Box from "@mui/material/Box";
import List from "@mui/material/List";
import ListItemButton from "@mui/material/ListItemButton";
import ListItemText from "@mui/material/ListItemText";
import Paper from "@mui/material/Paper";
import Typography from "@mui/material/Typography";
import { alpha, useTheme } from "@mui/material/styles";
import type { LegalSectionItem } from "./LegalSection";

interface LegalTableOfContentsProps {
  sections: LegalSectionItem[];
}

function prefersReducedMotion(): boolean {
  return (
    typeof window !== "undefined" &&
    window.matchMedia("(prefers-reduced-motion: reduce)").matches
  );
}

export default function LegalTableOfContents({
  sections,
}: LegalTableOfContentsProps) {
  const theme = useTheme();
  const [activeId, setActiveId] = useState<string>(sections[0]?.id ?? "");
  const [mobileOpen, setMobileOpen] = useState(false);

  useEffect(() => {
    if (sections.length === 0 || typeof IntersectionObserver === "undefined") {
      return;
    }

    const elements = sections
      .map((section) => document.getElementById(section.id))
      .filter((element): element is HTMLElement => element !== null);

    if (elements.length === 0) return;

    const visibleMap = new Map<string, IntersectionObserverEntry>();

    const observer = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          if (entry.isIntersecting) {
            visibleMap.set(entry.target.id, entry);
          } else {
            visibleMap.delete(entry.target.id);
          }
        }

        if (visibleMap.size > 0) {
          const topmost = [...visibleMap.values()].sort(
            (a, b) => a.boundingClientRect.top - b.boundingClientRect.top,
          )[0];
          if (topmost) {
            setActiveId(topmost.target.id);
          }
        }
      },
      {
        rootMargin: "-96px 0px -65% 0px",
        threshold: [0, 0.1, 0.5, 1],
      },
    );

    for (const element of elements) {
      observer.observe(element);
    }

    return () => observer.disconnect();
  }, [sections]);

  const handleNavigate = (id: string) => {
    const target = document.getElementById(id);
    if (!target) return;

    const behavior: ScrollBehavior = prefersReducedMotion()
      ? "auto"
      : "smooth";
    target.scrollIntoView({ behavior, block: "start" });
    window.history.replaceState(null, "", `#${id}`);
    setMobileOpen(false);
  };

  const navList = (
    <List
      component="ul"
      disablePadding
      sx={{ display: "flex", flexDirection: "column", gap: 0.25 }}
    >
      {sections.map((section) => {
        const isActive = activeId === section.id;

        return (
          <Box component="li" key={section.id} sx={{ listStyle: "none" }}>
            <ListItemButton
              component="a"
              href={`#${section.id}`}
              aria-current={isActive ? "location" : undefined}
              onClick={(event) => {
                event.preventDefault();
                handleNavigate(section.id);
              }}
              sx={{
                borderRadius: 1,
                py: 0.75,
                px: 1.5,
                borderLeft: `2px solid ${
                  isActive ? theme.palette.primary.main : "transparent"
                }`,
                bgcolor: isActive
                  ? alpha(
                      theme.palette.primary.main,
                      theme.palette.mode === "dark" ? 0.14 : 0.18,
                    )
                  : "transparent",
                color: isActive
                  ? theme.palette.custom.primaryText
                  : theme.palette.text.secondary,
                "&:hover": {
                  bgcolor: theme.palette.action.hover,
                  color: theme.palette.text.primary,
                },
                "&.Mui-focusVisible": {
                  outline: `2px solid ${theme.palette.primary.dark}`,
                  outlineOffset: -2,
                },
              }}
            >
              <ListItemText
                primary={section.title}
                slotProps={{
                  primary: {
                    variant: "body2",
                    sx: {
                      fontWeight: isActive ? 600 : 400,
                      lineHeight: 1.4,
                    },
                  },
                }}
              />
            </ListItemButton>
          </Box>
        );
      })}
    </List>
  );

  return (
    <>
      {/* Mobile / Tablet collapsible ToC */}
      <Box
        component="nav"
        aria-label="Table of contents"
        sx={{ display: { xs: "block", md: "none" }, mb: 3 }}
      >
        <Accordion
          expanded={mobileOpen}
          onChange={(_, expanded) => setMobileOpen(expanded)}
          elevation={0}
          sx={{
            border: `1px solid ${theme.palette.divider}`,
            borderRadius: "12px !important",
            bgcolor: theme.palette.background.paper,
            "&::before": { display: "none" },
          }}
        >
          <AccordionSummary
            expandIcon={<ExpandMoreRounded />}
            aria-controls="legal-toc-mobile-content"
            id="legal-toc-mobile-header"
          >
            <Box sx={{ display: "flex", alignItems: "center", gap: 1 }}>
              <FormatListBulletedRounded
                fontSize="small"
                sx={{ color: theme.palette.custom.primaryText }}
              />
              <Typography variant="h6">On this page</Typography>
            </Box>
          </AccordionSummary>
          <AccordionDetails id="legal-toc-mobile-content" sx={{ pt: 0 }}>
            {navList}
          </AccordionDetails>
        </Accordion>
      </Box>

      {/* Desktop sticky sidebar ToC */}
      <Box
        component="nav"
        aria-label="Table of contents"
        sx={{
          display: { xs: "none", md: "block" },
          position: "sticky",
          top: 88,
          alignSelf: "flex-start",
          width: 280,
          flexShrink: 0,
        }}
      >
        <Paper
          elevation={0}
          sx={{
            p: 2,
            border: `1px solid ${theme.palette.divider}`,
            borderRadius: 1.5,
            bgcolor: theme.palette.background.paper,
            maxHeight: "calc(100vh - 112px)",
            overflowY: "auto",
          }}
        >
          <Box
            sx={{
              display: "flex",
              alignItems: "center",
              gap: 1,
              mb: 1.5,
              px: 1,
            }}
          >
            <FormatListBulletedRounded
              fontSize="small"
              sx={{ color: theme.palette.custom.primaryText }}
            />
            <Typography variant="h6">On this page</Typography>
          </Box>
          {navList}
        </Paper>
      </Box>
    </>
  );
}
