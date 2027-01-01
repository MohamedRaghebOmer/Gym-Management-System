import { Link as RouterLink } from "react-router";
import AccountCircleOutlined from "@mui/icons-material/AccountCircleOutlined";
import BalanceOutlined from "@mui/icons-material/BalanceOutlined";
import ChildCareOutlined from "@mui/icons-material/ChildCareOutlined";
import CloudOutlined from "@mui/icons-material/CloudOutlined";
import CookieOutlined from "@mui/icons-material/CookieOutlined";
import DeleteOutlineRounded from "@mui/icons-material/DeleteOutlineRounded";
import EmailOutlined from "@mui/icons-material/EmailOutlined";
import GppGoodOutlined from "@mui/icons-material/GppGoodOutlined";
import GroupsOutlined from "@mui/icons-material/GroupsOutlined";
import HistoryEduOutlined from "@mui/icons-material/HistoryEduOutlined";
import InfoOutlined from "@mui/icons-material/InfoOutlined";
import LockOutlined from "@mui/icons-material/LockOutlined";
import PublicOutlined from "@mui/icons-material/PublicOutlined";
import SecurityOutlined from "@mui/icons-material/SecurityOutlined";
import ShareOutlined from "@mui/icons-material/ShareOutlined";
import StorageOutlined from "@mui/icons-material/StorageOutlined";
import Link from "@mui/material/Link";
import LegalPageLayout from "../../components/legal/LegalPageLayout";
import type { LegalSectionItem } from "../../components/legal/LegalSection";

const EFFECTIVE_DATE = "January 1, 2027";

const SECTIONS: LegalSectionItem[] = [
  {
    id: "introduction",
    title: "1. Introduction",
    icon: <InfoOutlined />,
    content: (
      <>
        <p>
          This Privacy Policy explains how{" "}
          <strong>GYM Management System</strong> (the &ldquo;Platform&rdquo;,
          &ldquo;we&rdquo;, &ldquo;us&rdquo;, or &ldquo;our&rdquo;) collects,
          uses, stores, and protects personal information when you access or use
          our multi-tenant gym management web application and related API
          services.
        </p>
        <p>
          This policy applies to gym administrators, trainers, staff members,
          and other authorized users who interact with the Platform. Please read
          it together with our{" "}
          <Link component={RouterLink} to="/terms-of-service">
            Terms of Service
          </Link>
          .
        </p>
        <p>
          The Platform is operated by{" "}
          <strong>
            Mohamed Ragheb Omer Ragheb El-Morsi (محمد راغب عمر راغب المرسي)
          </strong>
          , an individual developer based in Egypt (the &ldquo;Platform
          Operator&rdquo;). The Platform Operator acts in an individual
          capacity and is not a registered company or separate legal entity. The
          Platform Operator is responsible for Platform-level account
          administration and security processing. Each gym remains responsible
          for the personal information it decides to collect and manage about
          its members and staff, as described below.
        </p>
        <p>
          <strong>Operating / service address:</strong> [Correspondence address
          to be provided prior to public launch].
        </p>
      </>
    ),
  },
  {
    id: "information-we-collect",
    title: "2. Information We Collect",
    icon: <AccountCircleOutlined />,
    content: (
      <>
        <p>
          Depending on how you use the Platform, the following categories of
          information may be collected or stored:
        </p>
        <ul>
          <li>
            <strong>Personal information:</strong> Full name, email address,
            phone number, date of birth, gender, and optional residential
            address provided during account registration or profile management.
          </li>
          <li>
            <strong>Account information:</strong> Username, assigned role (such
            as gym Administrator or Trainer), account status (active or
            deactivated), email verification status, and account timestamps.
          </li>
          <li>
            <strong>Gym and member information:</strong> Operational records
            entered by a gym organization, including member profiles, trainer
            records, membership plans, subscriptions, payment records,
            attendance entries, exercises, and workout plans.
          </li>
          <li>
            <strong>Authentication and pending registration information:</strong>{" "}
            Password hashes (generated using BCrypt), hashed refresh tokens with
            expiration and revocation metadata, and short-lived hashed tokens
            stored in Redis for email verification, registration completion, and
            password recovery. During pending email-first registration, Redis
            also temporarily stores the user&rsquo;s email address alongside its
            hash and verification/registration token hashes until verification
            is completed or the entry expires.
          </li>
          <li>
            <strong>Technical information:</strong> Standard request and
            operational telemetry generated when interacting with the web API
            and frontend (such as HTTP request logs, error logs, origin headers,
            network metadata processed by hosting infrastructure, and browser
            preferences like Light or Dark theme mode).
          </li>
        </ul>
        <p>
          Plaintext passwords, plaintext refresh tokens, plaintext email
          verification tokens, and plaintext password reset tokens are not
          intentionally stored in the database or Redis.
        </p>
      </>
    ),
  },
  {
    id: "how-we-use-information",
    title: "3. How We Use Your Information",
    icon: <GppGoodOutlined />,
    content: (
      <>
        <p>
          We use collected information to operate and maintain the Platform:
        </p>
        <ul>
          <li>
            Create, verify, authenticate, and manage user accounts and gym
            organizations.
          </li>
          <li>
            Send transactional emails required for email verification and
            password recovery.
          </li>
          <li>
            Provide gym management features including member tracking, trainer
            management, membership plans, subscriptions, payment recording,
            attendance, and workout plans.
          </li>
          <li>
            Enforce authentication, authorization, role-based access, and
            rate-limiting safeguards (such as resend cooldowns and API request
            limits).
          </li>
          <li>
            Diagnose technical issues, maintain service reliability, and respond
            to security or operational incidents.
          </li>
          <li>
            Meet applicable legal or regulatory obligations where required.
          </li>
        </ul>
      </>
    ),
  },
  {
    id: "gym-and-member-data",
    title: "4. Gym and Member Data",
    icon: <GroupsOutlined />,
    content: (
      <>
        <p>
          The Platform uses a <strong>multi-tenant architecture</strong> in
          which records are scoped to an individual gym organization identifier
          (<code>GymId</code>). Each gym creator becomes the initial
          Administrator of that gym organization.
        </p>
        <ul>
          <li>
            <strong>Platform-level data:</strong> Information required to create
            and secure user accounts, verify email addresses, authenticate
            sessions, and manage access to the Platform.
          </li>
          <li>
            <strong>Gym-managed data:</strong> Information entered by gym
            administrators, trainers, or authorized staff about their own gym
            members, attendance, subscriptions, payment records, and workout
            plans.
          </li>
          <li>
            <strong>Controller and processor roles:</strong> Where applicable
            under data protection laws, each individual gym generally determines
            the purposes and means of processing its member data (acting as a
            data controller), while the Platform processes that data on the
            gym&rsquo;s behalf to provide the requested software features
            (acting as a data processor). For platform account administration
            and security, the Platform Operator acts as a data controller.
          </li>
        </ul>
        <p>
          Gym administrators are responsible for ensuring they have a valid
          legal basis and required notices or consents before entering member or
          staff personal information into the Platform. While application logic
          applies tenant scoping based on authenticated claims, no software
          system can guarantee absolute isolation against every conceivable
          misconfiguration or threat.
        </p>
      </>
    ),
  },
  {
    id: "authentication-and-security",
    title: "5. Authentication and Account Security",
    icon: <LockOutlined />,
    content: (
      <>
        <p>
          The Platform currently implements the following authentication
          mechanisms:
        </p>
        <ul>
          <li>
            <strong>Email and password authentication:</strong> Users can sign
            in with a username or email address and password. Passwords are
            hashed using BCrypt prior to persistence.
          </li>
          <li>
            <strong>Email-first registration and verification:</strong> New
            accounts require email verification before permanent Gym, Person,
            and User records are created. Verification uses short-lived,
            single-use tokens whose hashes are stored in Redis with a 30-minute
            expiration and resend throttling (60-second cooldown, up to 5
            attempts per hour). Pending registration records in Redis also
            temporarily hold the submitted email address until completion or
            expiry.
          </li>
          <li>
            <strong>Password recovery:</strong> Password reset requests issue
            single-use, time-limited tokens (15-minute expiration) stored as
            hashes in Redis. Resetting a password revokes existing active
            refresh tokens for that user.
          </li>
          <li>
            <strong>Access and refresh tokens:</strong> Authenticated sessions
            use short-lived JWT access tokens signed with asymmetric RSA keys
            and rotating refresh tokens stored as SHA-256 hashes in PostgreSQL.
          </li>
          <li>
            <strong>Google OAuth:</strong> A placeholder button may appear on
            the sign-in screen; however, Google OAuth sign-in is{" "}
            <strong>not currently active</strong>. If Google OAuth is enabled in
            the future, this Privacy Policy will be updated before launch.
          </li>
        </ul>
      </>
    ),
  },
  {
    id: "cookies-and-sessions",
    title: "6. Cookies and Session Management",
    icon: <CookieOutlined />,
    content: (
      <>
        <p>
          The Platform uses essential cookies and browser storage required for
          authentication, security, and interface functionality:
        </p>
        <ul>
          <li>
            <strong>HttpOnly refresh token cookie:</strong> Used to maintain and
            refresh authenticated sessions without exposing the refresh token to
            client-side JavaScript. It is scoped to the authentication endpoint
            path (<code>/api/v1/auth</code>), marked <code>Secure</code> by
            default, and uses <code>SameSite=Lax</code> in production.
          </li>
          <li>
            <strong>
              Session storage (<code>sessionStorage</code>):
            </strong>{" "}
            Temporarily holds single-use registration session tokens or password
            reset tokens within the current browser tab so flows survive a page
            refresh without keeping sensitive tokens in the URL address bar.
            These entries are cleared after completion, invalidation, or closing
            the tab.
          </li>
          <li>
            <strong>
              Local storage (<code>localStorage</code>):
            </strong>{" "}
            Used to store essential user interface preferences such as the
            selected Light or Dark theme mode.
          </li>
        </ul>
        <p>
          Disabling essential cookies may prevent session refresh and sign-in
          features from working properly.
        </p>
      </>
    ),
  },
  {
    id: "third-party-services",
    title: "7. Third-Party Services",
    icon: <CloudOutlined />,
    content: (
      <>
        <p>
          The Platform relies on the following external infrastructure and
          service providers:
        </p>
        <ul>
          <li>
            <strong>Resend (Transactional Email):</strong> Used to send account
            verification and password-reset emails through the Resend API from
            the <code>mail.mohamedragheb.dev</code> domain. The configured
            sending region is Ireland (<code>eu-west-1</code>). Resend states
            that customer data, including message content, delivery logs,
            webhook payloads, and account records, is stored in the United
            States regardless of the selected sending region, and that email and
            log data are retained for 30 days on its Free, Pro, and Scale plans.
            You can review{" "}
            <Link
              href="https://resend.com/security/gdpr"
              target="_blank"
              rel="noopener noreferrer"
            >
              Resend&rsquo;s data residency and privacy information
            </Link>
            .
          </li>
          <li>
            <strong>Cloudflare (Frontend Hosting and Assets):</strong> The
            Platform&rsquo;s frontend web application is configured for hosting
            and asset delivery through Cloudflare Workers/Assets. Cloudflare
            serves the frontend application only and does not host the backend
            API, database, or cache services. When you access the frontend,
            Cloudflare processes standard network and request metadata (such as
            IP addresses and HTTP request details) to deliver and protect the
            site. You can review{" "}
            <Link
              href="https://www.cloudflare.com/privacypolicy/"
              target="_blank"
              rel="noopener noreferrer"
            >
              Cloudflare&rsquo;s Privacy Policy
            </Link>
            .
          </li>
          <li>
            <strong>Microsoft Azure (Backend Infrastructure):</strong> The
            Platform&rsquo;s backend infrastructure—including the API services,
            PostgreSQL database, and Redis caching services—is hosted on
            Microsoft Azure. Docker is used to package application services and
            is not itself a hosting provider. Specific storage and processing
            locations depend on the deployed Azure resource configuration.
            Microsoft provides information about its{" "}
            <Link
              href="https://azure.microsoft.com/en-us/explore/global-infrastructure/data-residency/"
              target="_blank"
              rel="noopener noreferrer"
            >
              Azure data-residency commitments
            </Link>{" "}
            and its{" "}
            <Link
              href="https://www.microsoft.com/licensing/docs/view/Microsoft-Products-and-Services-Data-Protection-Addendum-DPA"
              target="_blank"
              rel="noopener noreferrer"
            >
              Products and Services Data Protection Addendum
            </Link>
            .
          </li>
          <li>
            <strong>Google OAuth:</strong> Google Sign-In is{" "}
            <strong>not currently active</strong> on the Platform. Although a
            placeholder button may appear on the sign-in screen, no live Google
            authentication data is sent to or received from Google. If Google
            Sign-In is introduced in the future, this Privacy Policy will be
            updated before launch.
          </li>
          <li>
            <strong>Payment providers:</strong> No external third-party payment
            processor is currently integrated into the Platform. The Platform is
            currently free to use, and any payment entries recorded by gyms are
            managed internally for recordkeeping purposes.
          </li>
        </ul>
      </>
    ),
  },
  {
    id: "data-sharing",
    title: "8. Data Sharing and Disclosure",
    icon: <ShareOutlined />,
    content: (
      <>
        <p>We may disclose personal information only in limited cases:</p>
        <ul>
          <li>
            To service providers necessary to operate the Platform, including
            Resend (transactional email delivery), Cloudflare (frontend hosting
            and asset delivery), and Microsoft Azure (backend infrastructure,
            database, and caching).
          </li>
          <li>
            Within a gym organization, to authorized users (such as
            Administrators and Trainers) according to their assigned role and
            permissions.
          </li>
          <li>
            When required to comply with applicable law, court order, or lawful
            government request, or to protect the rights, safety, and security
            of users and the Platform.
          </li>
        </ul>
        <p>
          We do not sell personal information or gym member records to third
          parties for advertising or marketing purposes.
        </p>
      </>
    ),
  },
  {
    id: "data-security",
    title: "9. Data Security",
    icon: <SecurityOutlined />,
    content: (
      <>
        <p>
          We apply technical and organizational safeguards designed to reduce
          unauthorized access and misuse, including:
        </p>
        <ul>
          <li>Password hashing with BCrypt.</li>
          <li>
            SHA-256 hashing for stored refresh tokens, email verification
            tokens, and password reset tokens.
          </li>
          <li>
            Constant-time comparisons for token hash validation and Redis
            locking/atomic Lua scripts to prevent concurrent token reuse.
          </li>
          <li>
            CORS origin validation restricting production requests to the
            Platform&rsquo;s authorized frontend origin (
            <code>https://gym.mohamedragheb.dev</code>), a global API
            sliding-window rate limiter, and rate limiting for
            verification/reset email resends.
          </li>
          <li>
            Asymmetric RSA signing for short-lived JWT access tokens and
            HttpOnly cookies for refresh tokens.
          </li>
        </ul>
        <p>
          No online service can guarantee absolute security. If you discover a
          suspected security issue, please report it to{" "}
          <Link href="mailto:support@mohamedragheb.dev">
            support@mohamedragheb.dev
          </Link>
          .
        </p>
      </>
    ),
  },
  {
    id: "data-retention",
    title: "10. Data Retention and Deletion",
    icon: <DeleteOutlineRounded />,
    content: (
      <>
        <p>Temporary authentication artifacts in Redis expire automatically:</p>
        <ul>
          <li>
            Pending email-first registration data (including the submitted email
            address, its hash, and verification token hashes) expires
            automatically after <strong>30 minutes</strong>.
          </li>
          <li>
            Verified registration completion sessions and password reset tokens
            expire automatically after <strong>15 minutes</strong>.
          </li>
          <li>
            Resend cooldown keys expire after <strong>60 seconds</strong>, and
            hourly resend attempt counters expire after <strong>1 hour</strong>.
          </li>
        </ul>
        <p>
          The following retention and offboarding schedule applies to Platform
          data:
        </p>
        <ul>
          <li>
            <strong>Active account and gym records:</strong> Retained while the
            relevant account or gym workspace remains active and the records are
            needed to provide the service.
          </li>
          <li>
            <strong>Data export window after closure:</strong> Following Gym or
            account closure, Gym Data will remain available for export to the
            Gym owner or an authorized Administrator for{" "}
            <strong>30 days</strong>.
          </li>
          <li>
            <strong>Deletion after closure or a verified request:</strong>{" "}
            Subject to applicable legal retention duties, records held in the
            Platform&rsquo;s active production systems will be deleted or
            irreversibly anonymized within <strong>30 days</strong> after the
            account or gym is closed or a valid deletion request is verified.
            Processing may be completed sooner where required by applicable law.
          </li>
          <li>
            <strong>Backups:</strong> Residual copies in rolling infrastructure
            backups expire or are securely overwritten within{" "}
            <strong>90 days</strong> after closure or deletion from active
            production systems. Backups are not guaranteed to be individually
            accessible or restorable for customer export and are not used as an
            ordinary source of active processing.
          </li>
          <li>
            <strong>Security and application logs:</strong> Daily rolling
            application and security log files are retained for up to{" "}
            <strong>30 days</strong> from creation, then removed automatically,
            unless a limited subset must be retained longer to investigate a
            security incident, establish or defend a legal claim, or comply with
            applicable law.
          </li>
          <li>
            <strong>Refresh-token records:</strong> Revoked or expired refresh
            token records and related security metadata are removed within{" "}
            <strong>90 days</strong> after revocation or expiration, unless
            temporarily required for an active security investigation or legal
            obligation.
          </li>
          <li>
            <strong>Gym-managed business records:</strong> The relevant gym
            determines the business and legal retention period for its member,
            attendance, subscription, and payment-entry records prior to closure
            and may instruct the Platform Operator to delete those records,
            subject to any applicable legal retention obligations.
          </li>
        </ul>
        <p>
          The Platform does not currently offer an automated self-service
          account-deletion feature. To request an export or deletion of
          Platform-level account data, email{" "}
          <Link href="mailto:support@mohamedragheb.dev">
            support@mohamedragheb.dev
          </Link>
          . For gym-managed member records, contact the relevant gym
          Administrator first. Data is retained beyond the periods above only
          when required by applicable law.
        </p>
      </>
    ),
  },
  {
    id: "privacy-rights",
    title: "11. Your Privacy Rights",
    icon: <BalanceOutlined />,
    content: (
      <>
        <p>
          Depending on your location and applicable law—including{" "}
          <strong>
            Egypt&rsquo;s Personal Data Protection Law No. 151 of 2020
          </strong>{" "}
          where applicable—you may have rights to:
        </p>
        <ul>
          <li>Request access to the personal information held about you.</li>
          <li>Request correction of inaccurate or incomplete information.</li>
          <li>
            Request restriction of processing or deletion of your personal
            information, subject to legal and contractual retention obligations.
          </li>
          <li>
            Withdraw consent where processing is based on your consent, or
            object to certain types of processing.
          </li>
          <li>
            Lodge a complaint with the relevant data protection supervisory
            authority.
          </li>
        </ul>
        <p>
          If your data is managed by a specific gym (for example, as a member),
          please contact that gym&rsquo;s administrator first, as they control
          their gym&rsquo;s member records. This document does not represent a
          certification of compliance with any specific statute and should be
          reviewed by qualified legal counsel.
        </p>
      </>
    ),
  },
  {
    id: "childrens-privacy",
    title: "12. Children's Privacy",
    icon: <ChildCareOutlined />,
    content: (
      <>
        <p>
          The Platform is designed for use by gym businesses, administrators,
          and authorized staff rather than directly by young children.
        </p>
        <p>
          Where a gym chooses to record information about minor members, the gym
          administrator is solely responsible for obtaining any legally required
          parental or guardian consent and complying with applicable child
          privacy laws.
        </p>
      </>
    ),
  },
  {
    id: "international-transfers",
    title: "13. International Data Transfers",
    icon: <PublicOutlined />,
    content: (
      <>
        <p>
          Personal information may be processed outside the country in which it
          was collected when external service providers are used:
        </p>
        <ul>
          <li>
            <strong>Resend:</strong> Transactional emails are sent through
            Resend using the Ireland sending region (<code>eu-west-1</code>).
            This is a sending location only: Resend states that customer data,
            including message content and delivery logs, is stored in the United
            States regardless of the selected sending region. Resend currently
            states that email and log data are retained for 30 days on its Free,
            Pro, and Scale plans and that remaining customer data is deleted
            within 90 days after account termination. See{" "}
            <Link
              href="https://resend.com/security/gdpr"
              target="_blank"
              rel="noopener noreferrer"
            >
              Resend&rsquo;s privacy and data-residency notice
            </Link>
            .
          </li>
          <li>
            <strong>Cloudflare:</strong> Because the frontend web application is
            hosted on Cloudflare Workers/Assets, static asset delivery and
            frontend request traffic may be routed through Cloudflare&rsquo;s
            global network. Cloudflare does not host the backend API, database,
            or cache services. See{" "}
            <Link
              href="https://www.cloudflare.com/privacypolicy/"
              target="_blank"
              rel="noopener noreferrer"
            >
              Cloudflare&rsquo;s Privacy Policy
            </Link>
            .
          </li>
          <li>
            <strong>Microsoft Azure:</strong> Backend infrastructure, including
            the PostgreSQL database and Redis caching services, is hosted on
            Microsoft Azure. Actual storage and processing locations depend on
            the specific Azure products, configured deployment regions, and
            backup/replication settings. See{" "}
            <Link
              href="https://azure.microsoft.com/en-us/explore/global-infrastructure/data-residency/"
              target="_blank"
              rel="noopener noreferrer"
            >
              Microsoft Azure data-residency information
            </Link>
            .
          </li>
        </ul>
        <p>
          Where Egypt&rsquo;s Personal Data Protection Law No. 151 of 2020 and
          its Executive Regulations (Ministerial Decree No. 816 of 2025) apply,
          cross-border transfers are subject to the applicable statutory
          requirements, including any advance licence, permit, adequacy,
          safeguard, or statutory-exception conditions administered by the
          Egyptian Personal Data Protection Center. This policy does not state
          or imply that any such licence, permit, approval, or consent has
          already been obtained. Further information is available from the{" "}
          <Link
            href="https://pdpc.gov.eg"
            target="_blank"
            rel="noopener noreferrer"
          >
            Egyptian Personal Data Protection Center
          </Link>
          .
        </p>
      </>
    ),
  },
  {
    id: "policy-changes",
    title: "14. Changes to This Privacy Policy",
    icon: <HistoryEduOutlined />,
    content: (
      <>
        <p>
          We may update this Privacy Policy from time to time to reflect changes
          to the Platform, our third-party services, or applicable legal
          requirements. When we make updates, we will revise the effective date
          at the top of this page.
        </p>
      </>
    ),
  },
  {
    id: "contact-information",
    title: "15. Contact Information",
    icon: <EmailOutlined />,
    content: (
      <>
        <p>
          If you have questions about this Privacy Policy or wish to submit a
          privacy-related request concerning Platform-level account data,
          contact the Platform Operator at{" "}
          <Link href="mailto:support@mohamedragheb.dev">
            support@mohamedragheb.dev
          </Link>
          . Please include enough information for your request to be identified
          and verified, but do not send your password or authentication tokens.
        </p>
        <p>
          For personal information entered and managed by a particular gym,
          contact that gym&rsquo;s Administrator first. The Platform Operator
          may assist the gym in responding to a request where appropriate.
        </p>
      </>
    ),
  },
];

export default function PrivacyPolicyPage() {
  return (
    <LegalPageLayout
      title="Privacy Policy"
      documentTitle="Privacy Policy | GYM Management System"
      metaDescription="Learn how GYM Management System collects, uses, and protects personal information."
      canonicalPath="/privacy-policy"
      subtitle="How GYM Management System collects, uses, stores, and safeguards personal information across our multi-tenant platform."
      effectiveDate={EFFECTIVE_DATE}
      heroIcon={<StorageOutlined />}
      sections={SECTIONS}
    />
  );
}
