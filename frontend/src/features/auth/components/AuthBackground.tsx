import { useId, type ReactNode } from "react";

import { alpha, styled, type SxProps, type Theme } from "@mui/material/styles";

// ==========================================
// Speed Stripes Config
// ==========================================

/** [gradient start opacity, gradient end opacity] */
type OpacityPair = readonly [start: number, end: number];

interface StripeConfig {
  polygon: string;
  light: OpacityPair;
  dark: OpacityPair;
}

interface StripeGroupConfig {
  id: string;
  /** Gradient direction — starts strong at the screen corner */
  angle: string;
  placement: SxProps<Theme>;
  stripes: readonly StripeConfig[];
}

const STRIPE_GROUPS: readonly StripeGroupConfig[] = [
  {
    id: "top-left",
    angle: "135deg",
    placement: {
      top: { xs: "-8rem", md: "-9rem" },
      left: { xs: "-17rem", md: "-9rem" },
    },
    stripes: [
      {
        polygon: "35% 0, 59% 0, 0 67%, 0 40%",
        light: [0.45, 0.12],
        dark: [0.24, 0.05],
      },
      {
        polygon: "61% 0, 63.5% 0, 0 77%, 0 74%",
        light: [0.9, 0.15],
        dark: [0.75, 0.1],
      },
      {
        polygon: "66% 0, 86% 0, 25% 100%, 0 100%, 0 82%",
        light: [0.3, 0.06],
        dark: [0.15, 0.03],
      },
    ],
  },
  {
    id: "bottom-right",
    angle: "315deg",
    placement: {
      right: { xs: "-17rem", md: "-9rem" },
      bottom: { xs: "-9rem", md: "-10rem" },
    },
    stripes: [
      {
        polygon: "100% 0, 100% 35%, 35% 100%, 8% 100%",
        light: [0.42, 0.1],
        dark: [0.22, 0.05],
      },
      {
        polygon: "100% 40%, 100% 43%, 43% 100%, 39% 100%",
        light: [0.9, 0.15],
        dark: [0.75, 0.1],
      },
      {
        polygon: "100% 48%, 100% 79%, 80% 100%, 52% 100%",
        light: [0.5, 0.15],
        dark: [0.26, 0.06],
      },
    ],
  },
];

// ==========================================
// Heart-rate Pulse Path (viewBox 1200 x 160)
// ==========================================

const BEAT =
  "h40 l12 -16 l10 16 h14 l8 10 l14 -78 l14 100 l10 -32 h18 l14 -12 l14 12 h40";

const PULSE_PATH = `M0 100 H150 ${BEAT} H842 ${BEAT} H1200`;

// ==========================================
// Styled Components
// ==========================================

const Root = styled("div")(({ theme }) => ({
  position: "relative",
  width: "100%",
  minHeight: "100vh",
  "@supports (min-height: 100svh)": { minHeight: "100svh" },

  display: "flex",
  alignItems: "center",
  justifyContent: "center",

  boxSizing: "border-box",
  overflow: "hidden",
  isolation: "isolate",

  backgroundColor: theme.palette.background.default,
  padding: theme.spacing(3, 2),

  [theme.breakpoints.up("sm")]: {
    padding: theme.spacing(4, 3),
  },
}));

const DecorLayer = styled("div")({
  position: "absolute",
  inset: 0,
  zIndex: 0,
  overflow: "hidden",
  pointerEvents: "none",
});

/** Lime energy glow behind the auth card */
const Glow = styled("div")(({ theme }) => {
  const isLight = theme.palette.mode === "light";

  return {
    position: "absolute",
    inset: 0,
    background: `radial-gradient(ellipse 50% 42% at 50% 50%, ${alpha(
      theme.palette.primary.main,
      isLight ? 0.2 : 0.12,
    )}, transparent 70%)`,
  };
});

/** Barbell knurling crosshatch texture */
const Knurling = styled("div")(({ theme }) => {
  const isLight = theme.palette.mode === "light";
  const line = alpha(theme.palette.text.primary, isLight ? 0.05 : 0.06);
  const mask =
    "radial-gradient(ellipse 65% 55% at 50% 50%, #000 15%, transparent 72%)";

  return {
    position: "absolute",
    inset: 0,
    backgroundImage: [
      `repeating-linear-gradient(45deg, ${line} 0 1px, transparent 1px 14px)`,
      `repeating-linear-gradient(-45deg, ${line} 0 1px, transparent 1px 14px)`,
    ].join(", "),
    maskImage: mask,
    WebkitMaskImage: mask,
  };
});

/** Weight plate emerging from the top-right corner */
const PlateSvg = styled("svg")(({ theme }) => {
  const isLight = theme.palette.mode === "light";

  return {
    position: "absolute",
    top: "-11rem",
    right: "-11rem",
    width: "28rem",
    height: "28rem",

    color: isLight ? theme.palette.primary.dark : theme.palette.primary.main,
    opacity: isLight ? 0.4 : 0.2,

    [theme.breakpoints.up("md")]: {
      top: "-13rem",
      right: "-13rem",
      width: "36rem",
      height: "36rem",
    },
  };
});

const StripeGroup = styled("div")(({ theme }) => ({
  position: "absolute",
  width: "34rem",
  height: "29rem",

  [theme.breakpoints.up("md")]: {
    width: "44rem",
    height: "36rem",
  },
}));

const Stripe = styled("div", {
  shouldForwardProp: (prop) => prop !== "config" && prop !== "angle",
})<{ config: StripeConfig; angle: string }>(({ theme, config, angle }) => {
  const [start, end] =
    theme.palette.mode === "light" ? config.light : config.dark;

  return {
    position: "absolute",
    inset: 0,
    clipPath: `polygon(${config.polygon})`,
    background: `linear-gradient(${angle}, ${alpha(
      theme.palette.primary.main,
      start,
    )}, ${alpha(theme.palette.primary.dark, end)})`,
  };
});

/** ECG heart-rate line crossing behind the card */
const PulseSvg = styled("svg")(({ theme }) => {
  const isLight = theme.palette.mode === "light";

  return {
    position: "absolute",
    left: 0,
    top: "62%",
    width: "100%",
    height: 160,
    transform: "translateY(-50%)",

    display: "none",
    color: isLight ? theme.palette.primary.dark : theme.palette.primary.main,
    opacity: isLight ? 0.6 : 0.5,

    [theme.breakpoints.up("sm")]: {
      display: "block",
    },
  };
});

/** Edge vignette for depth */
const Vignette = styled("div")(({ theme }) => {
  const isLight = theme.palette.mode === "light";
  const edge = isLight
    ? alpha(theme.palette.secondary.main, 0.07)
    : alpha(theme.palette.common.black, 0.45);

  return {
    position: "absolute",
    inset: 0,
    background: `radial-gradient(ellipse 85% 75% at 50% 45%, transparent 55%, ${edge} 100%)`,
  };
});

const Content = styled("div")({
  position: "relative",
  zIndex: 1,
  width: "100%",

  display: "flex",
  alignItems: "center",
  justifyContent: "center",
});

// ==========================================
// Decorations
// ==========================================

function WeightPlate() {
  return (
    <PlateSvg
      viewBox="0 0 400 400"
      fill="none"
      stroke="currentColor"
      focusable="false"
    >
      <circle cx="200" cy="200" r="196" strokeWidth="3" />
      <circle
        cx="200"
        cy="200"
        r="178"
        strokeWidth="12"
        pathLength={120}
        strokeDasharray="0.5 2.5"
      />
      <circle cx="200" cy="200" r="150" strokeWidth="18" strokeOpacity="0.45" />
      <circle cx="200" cy="200" r="118" strokeWidth="1.5" />
      <circle cx="200" cy="200" r="62" strokeWidth="2" />
      <circle
        cx="200"
        cy="200"
        r="30"
        strokeWidth="2"
        fill="currentColor"
        fillOpacity="0.2"
      />
    </PlateSvg>
  );
}

function HeartRatePulse() {
  // useId may contain ":" — sanitize for safe url(#id) references
  const gradientId = `pulse-${useId().replace(/[^a-zA-Z0-9_-]/g, "")}`;
  const stroke = `url(#${gradientId})`;

  return (
    <PulseSvg
      viewBox="0 0 1200 160"
      preserveAspectRatio="none"
      fill="none"
      focusable="false"
    >
      <defs>
        <linearGradient id={gradientId} x1="0" y1="0" x2="1" y2="0">
          <stop offset="0" stopColor="currentColor" stopOpacity="0" />
          <stop offset="0.18" stopColor="currentColor" stopOpacity="1" />
          <stop offset="0.82" stopColor="currentColor" stopOpacity="1" />
          <stop offset="1" stopColor="currentColor" stopOpacity="0" />
        </linearGradient>
      </defs>

      {/* Soft glow */}
      <path
        d={PULSE_PATH}
        stroke={stroke}
        strokeWidth={8}
        strokeOpacity={0.25}
        strokeLinecap="round"
        strokeLinejoin="round"
        vectorEffect="non-scaling-stroke"
      />

      {/* Main line */}
      <path
        d={PULSE_PATH}
        stroke={stroke}
        strokeWidth={2}
        strokeLinecap="round"
        strokeLinejoin="round"
        vectorEffect="non-scaling-stroke"
      />
    </PulseSvg>
  );
}

// ==========================================
// Component
// ==========================================

interface AuthBackgroundProps {
  children: ReactNode;
}

export default function AuthBackground({ children }: AuthBackgroundProps) {
  return (
    <Root>
      <DecorLayer aria-hidden="true">
        <Glow />
        <Knurling />
        <WeightPlate />

        {STRIPE_GROUPS.map((group) => (
          <StripeGroup key={group.id} sx={group.placement}>
            {group.stripes.map((stripe) => (
              <Stripe
                key={stripe.polygon}
                config={stripe}
                angle={group.angle}
              />
            ))}
          </StripeGroup>
        ))}

        <HeartRatePulse />
        <Vignette />
      </DecorLayer>

      <Content>{children}</Content>
    </Root>
  );
}
