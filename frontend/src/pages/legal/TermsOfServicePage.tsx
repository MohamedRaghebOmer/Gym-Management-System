import { Link as RouterLink } from "react-router";
import AccountBalanceWalletOutlined from "@mui/icons-material/AccountBalanceWalletOutlined";
import AdminPanelSettingsOutlined from "@mui/icons-material/AdminPanelSettingsOutlined";
import AssignmentTurnedInOutlined from "@mui/icons-material/AssignmentTurnedInOutlined";
import BadgeOutlined from "@mui/icons-material/BadgeOutlined";
import BlockOutlined from "@mui/icons-material/BlockOutlined";
import BuildOutlined from "@mui/icons-material/BuildOutlined";
import CancelOutlined from "@mui/icons-material/CancelOutlined";
import CopyrightOutlined from "@mui/icons-material/CopyrightOutlined";
import DeleteSweepOutlined from "@mui/icons-material/DeleteSweepOutlined";
import DescriptionOutlined from "@mui/icons-material/DescriptionOutlined";
import EmailOutlined from "@mui/icons-material/EmailOutlined";
import FactCheckOutlined from "@mui/icons-material/FactCheckOutlined";
import GavelOutlined from "@mui/icons-material/GavelOutlined";
import GroupsOutlined from "@mui/icons-material/GroupsOutlined";
import HealthAndSafetyOutlined from "@mui/icons-material/HealthAndSafetyOutlined";
import HistoryEduOutlined from "@mui/icons-material/HistoryEduOutlined";
import HowToRegOutlined from "@mui/icons-material/HowToRegOutlined";
import IntegrationInstructionsOutlined from "@mui/icons-material/IntegrationInstructionsOutlined";
import MenuBookOutlined from "@mui/icons-material/MenuBookOutlined";
import PolicyOutlined from "@mui/icons-material/PolicyOutlined";
import ScaleOutlined from "@mui/icons-material/ScaleOutlined";
import ShieldOutlined from "@mui/icons-material/ShieldOutlined";
import Link from "@mui/material/Link";
import LegalPageLayout from "../../components/legal/LegalPageLayout";
import type { LegalSectionItem } from "../../components/legal/LegalSection";

const EFFECTIVE_DATE = "January 1, 2027";

const SECTIONS: LegalSectionItem[] = [
  {
    id: "introduction-and-agreement",
    title: "1. Introduction and Agreement",
    icon: <DescriptionOutlined />,
    content: (
      <>
        <p>
          These Terms of Service (&ldquo;Terms&rdquo;) govern your access to and
          use of the <strong>GYM Management System</strong> software-as-a-service
          platform (the &ldquo;Platform&rdquo;). By creating an account,
          accessing, or using the Platform, you agree to be bound by these Terms
          and our{" "}
          <Link component={RouterLink} to="/privacy-policy">
            Privacy Policy
          </Link>
          .
        </p>
        <p>
          If you are accessing the Platform on behalf of a gym or other
          organization, you represent that you have authority to bind that
          organization to these Terms.
        </p>
        <p>
          The Platform is operated by{" "}
          <strong>
            Mohamed Ragheb Omer Ragheb El-Morsi (محمد راغب عمر راغب المرسي)
          </strong>
          , an individual developer based in Egypt (the &ldquo;Platform
          Operator&rdquo;). The Platform Operator acts in an individual
          capacity and is not a registered company or separate legal entity.
        </p>
        <p>
          <strong>Operating / service address:</strong> [Correspondence address
          to be provided prior to public launch].
        </p>
      </>
    ),
  },
  {
    id: "definitions",
    title: "2. Definitions",
    icon: <MenuBookOutlined />,
    content: (
      <>
        <ul>
          <li>
            <strong>&ldquo;Platform&rdquo;</strong> means the GYM Management
            System web application, APIs, and supporting infrastructure.
          </li>
          <li>
            <strong>&ldquo;Gym&rdquo; or &ldquo;Organization&rdquo;</strong>{" "}
            means a single tenant workspace created on the Platform to manage
            fitness facility operations.
          </li>
          <li>
            <strong>&ldquo;Administrator&rdquo;</strong> means the initial
            account creator or any authorized user granted administrative
            permissions within a Gym.
          </li>
          <li>
            <strong>&ldquo;Trainer&rdquo; / &ldquo;Staff&rdquo;</strong> means
            an authorized user assigned permissions by a Gym Administrator to
            perform operational tasks.
          </li>
          <li>
            <strong>&ldquo;Member&rdquo;</strong> means an individual whose gym
            membership, attendance, subscription, payment record, or workout
            plan is tracked by a Gym within the Platform.
          </li>
          <li>
            <strong>&ldquo;Gym Data&rdquo;</strong> means all records,
            content, and personal information entered into or generated within a
            Gym&rsquo;s workspace.
          </li>
        </ul>
      </>
    ),
  },
  {
    id: "description-of-services",
    title: "3. Description of Services",
    icon: <AssignmentTurnedInOutlined />,
    content: (
      <>
        <p>
          The Platform provides multi-tenant software tools designed to assist
          gyms with operational management, including managing members,
          trainers, membership plans, subscriptions, payment records,
          attendance, exercises, and workout plans.
        </p>
        <p>
          <strong>Free Service:</strong> The Platform is currently provided{" "}
          <strong>completely free of charge</strong>. There are currently no
          paid subscriptions, billing, external payment processing, paid plans,
          or refund terms. The Platform is offered without any guaranteed
          Service Level Agreement (SLA), uptime commitment, or guaranteed
          availability.
        </p>
        <p>
          Features may evolve over time as the Platform is developed, updated,
          or maintained. The Platform Operator reserves the right to introduce
          paid plans or additional commercial features in the future through
          appropriate updates to these Terms (or separate commercial terms)
          before any charges apply.
        </p>
      </>
    ),
  },
  {
    id: "eligibility-and-registration",
    title: "4. Eligibility and Account Registration",
    icon: <HowToRegOutlined />,
    content: (
      <>
        <p>
          To register a new Gym account, you must complete the email
          verification process, provide accurate and complete personal and
          account details, choose a password meeting the Platform&rsquo;s
          security requirements, and accept these Terms.
        </p>
        <p>
          The user who creates a new Gym workspace is automatically assigned the
          initial <strong>Administrator</strong> role for that Gym. You must
          have the legal capacity under applicable law to enter into these
          Terms.
        </p>
      </>
    ),
  },
  {
    id: "account-responsibilities",
    title: "5. Account Responsibilities",
    icon: <BadgeOutlined />,
    content: (
      <>
        <ul>
          <li>
            You are responsible for maintaining the confidentiality of your
            login credentials and for all activity occurring under your account.
          </li>
          <li>
            You must notify your Gym Administrator or the Platform Operator at{" "}
            <Link href="mailto:support@mohamedragheb.dev">
              support@mohamedragheb.dev
            </Link>{" "}
            promptly if you suspect unauthorized access to your account.
          </li>
          <li>
            Accounts are intended for authorized individuals only; do not share
            passwords across multiple users.
          </li>
        </ul>
      </>
    ),
  },
  {
    id: "gym-admin-responsibilities",
    title: "6. Gym Administrator Responsibilities",
    icon: <AdminPanelSettingsOutlined />,
    content: (
      <>
        <p>Gym Administrators are responsible for:</p>
        <ul>
          <li>
            Managing staff, trainer, and member accounts within their Gym&rsquo;s
            organizational context and assigning appropriate permissions.
          </li>
          <li>
            Ensuring that all Member and staff personal data entered into the
            Platform has been collected lawfully and with any required notices
            or consents.
          </li>
          <li>
            Revoking access promptly when a trainer or staff member leaves the
            organization or no longer requires access.
          </li>
          <li>
            Responding to Member requests regarding data controlled by the Gym.
          </li>
        </ul>
      </>
    ),
  },
  {
    id: "trainers-and-staff-responsibilities",
    title: "7. Trainers and Staff Responsibilities",
    icon: <GroupsOutlined />,
    content: (
      <>
        <p>
          Trainers and staff members may access Platform functionality only in
          accordance with permissions assigned by their Gym Administrator. They
          must use Gym Data strictly for legitimate gym operations and must not
          copy, export, or disclose member information outside their authorized
          duties.
        </p>
      </>
    ),
  },
  {
    id: "acceptable-use",
    title: "8. Acceptable Use Policy",
    icon: <PolicyOutlined />,
    content: (
      <>
        <p>
          You agree to use the Platform only for lawful gym management purposes
          and in compliance with these Terms, applicable data protection laws,
          and any internal policies established by your Gym.
        </p>
      </>
    ),
  },
  {
    id: "prohibited-activities",
    title: "9. Prohibited Activities",
    icon: <BlockOutlined />,
    content: (
      <>
        <p>You must not:</p>
        <ul>
          <li>
            Attempt to access, read, modify, or interfere with data belonging to
            another Gym or tenant.
          </li>
          <li>
            Bypass or attempt to defeat authentication, authorization, rate
            limiting, token validation, or other security controls.
          </li>
          <li>
            Use the Platform to transmit malware, spam, unlawful content, or
            abusive automated requests.
          </li>
          <li>
            Probe, scan, or load-test the Platform without explicit prior
            authorization.
          </li>
          <li>
            Impersonate another person or misrepresent your affiliation with a
            Gym.
          </li>
        </ul>
      </>
    ),
  },
  {
    id: "gym-data-and-user-content",
    title: "10. Gym Data and User Content",
    icon: <AccountBalanceWalletOutlined />,
    content: (
      <>
        <p>
          Each Gym retains ownership of the Gym Data it submits to the Platform.
          You grant us a limited, non-exclusive license to host, store, process,
          and display Gym Data solely as necessary to operate, maintain, and
          secure the Platform for your Gym.
        </p>
      </>
    ),
  },
  {
    id: "data-accuracy",
    title: "11. Data Accuracy and User Responsibilities",
    icon: <FactCheckOutlined />,
    content: (
      <>
        <p>
          You are responsible for the accuracy, quality, and legality of all
          information entered into the Platform, including member contact
          details, subscription dates, payment records, attendance logs, and
          workout plans.
        </p>
      </>
    ),
  },
  {
    id: "intellectual-property",
    title: "12. Intellectual Property",
    icon: <CopyrightOutlined />,
    content: (
      <>
        <p>
          The Platform&rsquo;s software, source code, design system, interface
          components, and documentation (excluding Gym Data) remain the property
          of the Platform Operator and its licensors. Nothing in these Terms
          transfers ownership of the Platform to you.
        </p>
      </>
    ),
  },
  {
    id: "third-party-services",
    title: "13. Third-Party Services",
    icon: <IntegrationInstructionsOutlined />,
    content: (
      <>
        <p>
          Certain Platform features depend on independent third-party service
          providers, including Resend (transactional email delivery), Cloudflare
          (frontend hosting and asset delivery), and Microsoft Azure (backend
          infrastructure, database, and caching). We are not responsible for
          outages, delays, or policy changes caused solely by independent
          third-party providers.
        </p>
      </>
    ),
  },
  {
    id: "service-availability",
    title: "14. Service Availability and Maintenance",
    icon: <BuildOutlined />,
    content: (
      <>
        <p>
          We aim to keep the Platform reliable, but we do not guarantee
          uninterrupted, timely, or error-free availability. The Platform may be
          temporarily unavailable during scheduled maintenance, upgrades,
          security patching, or unforeseen outages.
        </p>
      </>
    ),
  },
  {
    id: "suspension-and-termination",
    title: "15. Account Suspension and Termination",
    icon: <CancelOutlined />,
    content: (
      <>
        <p>
          We may suspend or terminate access to an account or Gym workspace if
          we reasonably believe there has been a material violation of these
          Terms, unlawful activity, or a security risk affecting the Platform or
          other users.
        </p>
      </>
    ),
  },
  {
    id: "data-handling-termination",
    title: "16. Data Handling Upon Account Termination",
    icon: <DeleteSweepOutlined />,
    content: (
      <>
        <p>
          Upon account deactivation or termination, access to the Platform and
          active refresh tokens may be revoked immediately.
        </p>
        <p>
          Following Gym or account closure, the following retention and
          offboarding schedule applies consistently with our{" "}
          <Link component={RouterLink} to="/privacy-policy">
            Privacy Policy
          </Link>
          :
        </p>
        <ul>
          <li>
            <strong>Data export window:</strong> Gym Data will remain available
            for export for <strong>30 days</strong> following Gym or account
            closure. Export requests may be made by the Gym owner or an
            authorized Administrator through{" "}
            <Link href="mailto:support@mohamedragheb.dev">
              support@mohamedragheb.dev
            </Link>
            .
          </li>
          <li>
            <strong>Active data deletion:</strong> Subject to any applicable
            legal retention obligation, Gym and account records held in active
            production systems will be deleted or irreversibly anonymized within{" "}
            <strong>30 days</strong> of closure.
          </li>
          <li>
            <strong>Backup expiry:</strong> Residual copies in rolling
            infrastructure backups expire or are securely overwritten within{" "}
            <strong>90 days</strong> of closure. Backups are not guaranteed to
            be individually accessible or restorable for customer export.
          </li>
          <li>
            <strong>Legal retention:</strong> Data may be retained beyond these
            periods only where required by applicable law.
          </li>
        </ul>
      </>
    ),
  },
  {
    id: "disclaimer-of-warranties",
    title: "17. Disclaimer of Warranties",
    icon: <HealthAndSafetyOutlined />,
    content: (
      <>
        <p>
          To the fullest extent permitted by applicable law, the Platform is
          provided on an &ldquo;as is&rdquo; and &ldquo;as available&rdquo;
          basis without warranties of any kind, whether express or implied.
        </p>
        <p>
          <strong>No Medical Advice:</strong> The Platform is designed solely to
          support gym administration and workout record tracking. Exercises,
          workout plans, and fitness-related information stored or displayed in
          the Platform are <strong>not</strong> medical advice, diagnosis, or
          treatment and must not replace guidance from qualified healthcare
          professionals.
        </p>
      </>
    ),
  },
  {
    id: "limitation-of-liability",
    title: "18. Limitation of Liability",
    icon: <ShieldOutlined />,
    content: (
      <>
        <p>
          To the extent permitted by applicable law, the Platform Operator will
          not be liable for indirect, incidental, special, or consequential
          damages, or for loss of profits, data, goodwill, or business
          opportunities arising out of or related to your use of the Platform.
        </p>
        <p>
          To the extent permitted by applicable law, the Platform
          Operator&rsquo;s total aggregate direct liability for any claims
          arising out of or relating to these Terms or the Platform will not
          exceed the greater of: (a) the total fees actually paid by you or your
          Gym to the Platform Operator for access to the Platform during the
          twelve (12) months immediately preceding the event giving rise to the
          claim (which is zero while the Platform is offered free of charge), or
          (b) the minimum direct liability amount required or permitted under
          applicable law.
        </p>
        <p>
          Nothing in these Terms excludes, restricts, or limits liability for
          fraud, intentional misconduct, gross fault where non-excludable, or
          any other liability that cannot be lawfully excluded or limited under
          applicable law, including the laws of the Arab Republic of Egypt.
        </p>
      </>
    ),
  },
  {
    id: "indemnification",
    title: "19. Indemnification",
    icon: <ScaleOutlined />,
    content: (
      <>
        <p>
          To the extent permitted by applicable law, you agree to indemnify and
          hold harmless the Platform Operator from claims, damages, or expenses
          arising from your unlawful use of the Platform, your breach of these
          Terms, or Gym Data submitted by you or your organization in violation
          of third-party rights or privacy laws.
        </p>
      </>
    ),
  },
  {
    id: "changes-to-terms",
    title: "20. Changes to These Terms",
    icon: <HistoryEduOutlined />,
    content: (
      <>
        <p>
          We may update these Terms as the Platform or legal requirements
          evolve. Updated Terms will be posted on this page with a revised
          effective date. Continued use of the Platform after changes take
          effect constitutes acceptance of the updated Terms.
        </p>
      </>
    ),
  },
  {
    id: "governing-law",
    title: "21. Governing Law and Dispute Resolution",
    icon: <GavelOutlined />,
    content: (
      <>
        <p>
          These Terms and any dispute or claim arising out of or in connection
          with them or the Platform shall be governed by and construed in
          accordance with the laws of the{" "}
          <strong>Arab Republic of Egypt</strong>.
        </p>
        <p>
          Any dispute arising out of or relating to these Terms or the Platform
          shall be subject to the jurisdiction of the{" "}
          <strong>competent courts of the Arab Republic of Egypt</strong>.
        </p>
      </>
    ),
  },
  {
    id: "contact-information",
    title: "22. Contact Information",
    icon: <EmailOutlined />,
    content: (
      <>
        <p>
          For general support, legal notices, privacy requests, or questions
          regarding these Terms of Service, contact the Platform Operator at{" "}
          <Link href="mailto:support@mohamedragheb.dev">
            support@mohamedragheb.dev
          </Link>
          .
        </p>
      </>
    ),
  },
];

export default function TermsOfServicePage() {
  return (
    <LegalPageLayout
      title="Terms of Service"
      documentTitle="Terms of Service | GYM Management System"
      metaDescription="Review the terms and conditions governing the use of GYM Management System."
      canonicalPath="/terms-of-service"
      subtitle="The terms and responsibilities governing access to and use of the GYM Management System platform."
      effectiveDate={EFFECTIVE_DATE}
      heroIcon={<GavelOutlined />}
      sections={SECTIONS}
    />
  );
}
