# GYM Management System

## Visual Identity & Design System

**Document Type:** Frontend Design Guidelines  
**Version:** 1.0  
**Status:** Initial Design Specification

---

## 1. Overview

The GYM Management System follows a modern, professional, athletic, and minimal visual identity.

The application is designed as a professional gym management SaaS platform used by gym administrators and trainers to manage members, subscriptions, payments, attendance, and workout plans.

The interface must prioritize:

- Clarity and usability.
- Consistent visual hierarchy.
- Efficient data management.
- Professional appearance.
- Accessibility.
- Responsive behavior.

The design should feel like a polished commercial SaaS product rather than a generic admin dashboard template.

## 2. Brand Personality

The visual identity is built around five characteristics:

| Characteristic | Description                                            |
| -------------- | ------------------------------------------------------ |
| Professional   | Suitable for a commercial management platform.         |
| Modern         | Follows contemporary web application design standards. |
| Athletic       | Communicates strength, energy, and fitness.            |
| Minimal        | Avoids unnecessary visual complexity.                  |
| Functional     | Prioritizes usability and information accessibility.   |

### Design Direction

- Light theme as the primary interface.
- Dark charcoal sidebar.
- Lime green primary brand color.
- Neutral backgrounds.
- White content surfaces.
- Subtle borders and shadows.
- Moderate corner radii.
- Consistent spacing and typography.

Avoid excessive gradients, decorative animations, unnecessary visual effects, and inconsistent styling.

## 3. Color System

### 3.1 Brand Colors

| Token         | Value   |
| ------------- | ------- |
| Primary       | #A3E635 |
| Primary Dark  | #84CC16 |
| Primary Light | #D9F99D |
| Secondary     | #1E293B |
| Accent        | #65A30D |

Primary green should be reserved for important actions, active indicators, and selected visual highlights.

Do not use the primary color excessively.

Primary buttons must use dark text to maintain readability.

### 3.2 Neutral Colors

| Token             | Value   |
| ----------------- | ------- |
| Background        | #F8FAF7 |
| Surface           | #FFFFFF |
| Surface Secondary | #F1F5F0 |
| Sidebar           | #111827 |
| Sidebar Hover     | #1F2937 |
| Text Primary      | #17211B |
| Text Secondary    | #647067 |
| Text Disabled     | #9CA3AF |
| Border            | #E5EAE3 |

### 3.3 Semantic Colors

| Semantic    | Foreground | Background |
| ----------- | ---------- | ---------- |
| Success     | #15803D    | #DCFCE7    |
| Warning     | #B45309    | #FEF3C7    |
| Error       | #DC2626    | #FEE2E2    |
| Information | #2563EB    | #DBEAFE    |

Semantic colors must communicate application states consistently.

Examples:

- Active subscriptions: Success.
- Expired subscriptions: Error.
- Pending payments: Warning.
- Upcoming events: Information.

Never rely exclusively on color to communicate a status. Include descriptive text or an appropriate icon.

## 4. Typography

Primary Font: Inter.

Typography must remain readable, consistent, and suitable for data-intensive interfaces.

| Element         | Size | Weight |
| --------------- | ---- | ------ |
| Page Title      | 28px | 700    |
| Section Heading | 20px | 600    |
| Card Heading    | 16px | 600    |
| Body Text       | 14px | 400    |
| Secondary Text  | 13px | 400    |
| Caption         | 12px | 400    |
| Button Text     | 14px | 600    |

Use consistent line heights and avoid unnecessarily large text.

## 5. Layout System

The application uses a shared dashboard layout.

### 5.1 Sidebar

- Dark background: #111827.
- Expanded width: 260px.
- Collapsed width: 80px.
- Fixed positioning on desktop.
- Clear active navigation indicator.
- Consistent icon alignment.
- User profile section near the bottom.

The sidebar must support responsive navigation behavior.

### 5.2 Topbar

- Height: 64px.
- Contains page context or breadcrumbs.
- Notifications entry point.
- User account menu.
- Optional contextual actions.

### 5.3 Main Content

- Background: #F8FAF7.
- Desktop padding: 24px to 32px.
- Maximum content width: 1600px.
- Consistent spacing between sections.

### 5.4 Spacing Scale

Use an 8px-based spacing system.

| Token | Value |
| ----- | ----- |
| xs    | 4px   |
| sm    | 8px   |
| md    | 16px  |
| lg    | 24px  |
| xl    | 32px  |
| 2xl   | 48px  |
| 3xl   | 64px  |

Avoid arbitrary spacing values unless a specific layout requirement justifies them.

## 6. Component Guidelines

### 6.1 Buttons

Supported variants:

- Primary.
- Secondary.
- Outlined.
- Text.

Primary buttons represent the most important action within a context.

Specifications:

- Minimum height: 40px.
- Border radius: 8px.
- Font weight: 600.
- No unnecessary shadows.

### 6.2 Cards

Cards are primarily used for statistics, summaries, and grouped information.

Specifications:

- White background.
- 1px solid #E5EAE3 border.
- 12px border radius.
- 20px internal padding.
- No prominent shadows.

### 6.3 Data Tables

Tables are essential components of this application.

All data tables should support appropriate features such as:

- Clear column headers.
- Sorting when relevant.
- Pagination.
- Search.
- Filtering.
- Row hover states.
- Consistent row heights.
- Status indicators.
- Empty states.
- Loading states.
- Error states.

Use MUI Data Grid when advanced table functionality is required.

Avoid overcrowded tables and unnecessary columns.

### 6.4 Forms

Forms must follow consistent interaction patterns.

Requirements:

- Visible labels.
- Clear required-field indicators.
- Consistent input heights.
- Inline validation messages.
- Helpful error messages.
- Logical field grouping.
- Keyboard accessibility.

### 6.5 Dialogs

Dialogs are suitable for short and focused operations.

Examples:

- Adding a member.
- Editing member information.
- Confirming deletion.
- Updating subscription information.

Use dedicated pages for complex operations that require substantial information or multiple sections.

### 6.6 Notifications

Use Snackbar for temporary feedback.

Examples:

- Operation completed successfully.
- Failed to save changes.
- Network connection error.
- Validation-related feedback when appropriate.

Destructive operations must provide clear confirmation.

## 7. Iconography

Use Material UI Icons consistently.

Examples:

| Feature          | Icon           |
| ---------------- | -------------- |
| Dashboard        | Dashboard      |
| Members          | Groups         |
| Trainers         | FitnessCenter  |
| Membership Plans | CardMembership |
| Subscriptions    | Subscriptions  |
| Payments         | Payments       |
| Attendance       | EventAvailable |
| Workout Plans    | Assignment     |
| Settings         | Settings       |

Do not mix unrelated icon libraries or inconsistent icon styles.

Icons must have appropriate accessible labels when they do not have accompanying text.

## 8. Interaction & Motion

Animations should be subtle and functional.

Recommended transition duration: 150–200ms.

Supported interactions include:

- Button hover states.
- Sidebar navigation transitions.
- Subtle card hover effects.
- Dialog transitions.
- Loading indicators.
- Snackbar notifications.

Avoid excessive animations and decorative motion that distracts from the primary workflow.

Respect reduced-motion accessibility preferences.

## 9. Responsive Design

The application must support desktop, tablet, and mobile devices.

### Breakpoints

| Device  | Width       |
| ------- | ----------- |
| Mobile  | < 600px     |
| Tablet  | 600px–899px |
| Desktop | >= 900px    |

### Desktop

- Expanded sidebar.
- Multi-column layouts.
- Full data tables.
- Standard content spacing.

### Tablet

- Collapsible navigation.
- Reduced content padding.
- Adaptive card layouts.

### Mobile

- Drawer-based navigation.
- Single-column layouts.
- Touch-friendly controls.
- Horizontally scrollable data tables when necessary.
- Properly adapted forms and dialogs.

Do not simply scale down desktop layouts. Adapt the interface to the available screen size.

## 10. Accessibility

Accessibility is a mandatory design requirement.

Follow these principles:

- Maintain sufficient text contrast.
- Never communicate important states through color alone.
- Provide visible keyboard focus indicators.
- Support keyboard navigation.
- Use semantic HTML elements.
- Provide accessible names for icon-only buttons.
- Associate form labels with their inputs.
- Ensure interactive elements have appropriate touch targets.
- Respect reduced-motion preferences.

Aim for WCAG 2.2 AA compliance.

## 11. MUI Implementation Standards

Material UI is the primary component library.

All shared visual properties should be centralized through the MUI Theme.

The theme should define:

- Palette.
- Typography.
- Shape.
- Spacing conventions.
- Component defaults.
- Component style overrides.

Avoid duplicating global styles across individual components.

Prefer reusable theme configurations over repeated inline styling.

Use the existing MUI components whenever they satisfy the design requirements.

Do not introduce additional UI libraries without a clear technical justification.

## 12. Frontend Design Principles

Every new feature must follow these principles:

1. Consistency: Reuse existing design patterns.
2. Reusability: Prefer shared components over duplicated implementations.
3. Simplicity: Avoid unnecessary visual complexity.
4. Accessibility: Ensure all users can interact with the interface.
5. Responsiveness: Support different screen sizes.
6. Clarity: Make actions and information easy to understand.
7. Maintainability: Keep styling centralized and organized.

## 13. What to Avoid

The following design patterns should be avoided:

- Excessive gradients.
- Excessive rounded corners.
- Glassmorphism without a clear purpose.
- Heavy shadows.
- Unnecessary animations.
- Inconsistent spacing.
- Random color usage.
- Overcrowded dashboards.
- Excessive decorative elements.
- Inconsistent button and form styles.
- Unnecessary visual complexity.

## 14. Future Considerations

The following features may be considered in future iterations:

- Dark theme.
- Additional brand customization.
- Gym-specific branding.
- Advanced dashboard personalization.
- Additional accessibility refinements.

These features should not compromise the consistency of the current design system.

---

## 15. Final Design Principle

Every interface element must have a clear purpose.

The application should prioritize usability, clarity, consistency, and professional presentation over visual decoration.

When implementing a new page or component, always refer to this document before introducing new colors, typography, spacing, or interaction patterns.
