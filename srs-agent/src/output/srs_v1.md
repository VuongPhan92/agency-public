# Software Requirements Specification

## 1. Purpose
The purpose of the Probecard Management System is to provide a centralized, controlled platform for managing the full lifecycle and movement of probecards across production lines and storage locations. The system aims to maintain an accurate, real-time view of probecard inventory, status, and location, enforce controlled Track-In/Track-Out/Floating processes via QR code scanning, maintain an end-to-end activity history for traceability and compliance, improve availability, reduce lost time, prevent misplacement or misuse of probecards, and provide reliable data synchronization from an external authoritative SQL master data source.

## 2. Scope
The scope of the Probecard Management System includes:
- Probecard master data ingestion from an external SQL source.
- QR code-based tracking of probecards and locations.
- Operational transactions: Track-In, Track-Out, Un-Track (Floating), and status updates.
- Status, lifecycle, and condition management.
- Activity history (audit trail) for all operations and changes.
- User and role-based access control (RBAC).
- Reporting, dashboards, and alerts.
- Integration interfaces (API) and configurable rules.

Out-of-scope (initial phase, unless otherwise requested):
- MES or Equipment direct interfaces (SECS/GEM, E142) beyond basic APIs.
- Predictive maintenance or advanced analytics.
- Supplier/vendor portal for external parties.
- Financial modules (asset depreciation, cost accounting).

## 3. Functional Requirements
- Data synchronization from external SQL source every 2 hours, including create/update/retire of probecards and key attributes.
- QR code-based tracking for probecards and locations, supporting QR Model 2 and error correction.
- Track-In operation: scan probecard and location QR, validate eligibility, update status/location, record transaction, increment usage counters.
- Track-Out operation: scan probecard, validate state, update location/status, record transaction.
- Un-Track (Floating): scan probecard, set status to Floating/In Transit, start SLA timer and alerts.
- Batch operations: support sequential scanning of multiple probecards for the same location.
- Exception handling: manual entry with mandatory reason and supervisor approval for mismatches, duplicates, missing/damaged QR.
- Status and lifecycle management: configurable statuses, lifecycle events with required documentation.
- Activity history: immutable log of all changes, filterable/exportable, with full traceability.
- Inventory and location management: configurable location hierarchy, real-time counts, cycle counts with QR verification.
- Maintenance, calibration, and usage: threshold-driven alerts, block use if overdue (with override), attach certificates and notes, auto-increment counters.
- Notifications and alerts: in-app/email/(optional) Teams/Slack for calibration, floating, mismatches, exceptions, low inventory, failed sync.
- Reporting and dashboards: KPIs, self-service filters, exports, scheduled delivery.
- Integrations and APIs: inbound from SQL, optional MES/ERP; outbound REST/JSON APIs, webhooks, security via OAuth2/OpenID Connect.
- User management and security: SSO integration, RBAC, segregation of duties, audit of admin actions, password/timeout policies if local accounts.
- Data model: entities for Probecard, Location, Activity Log, Calibration/PM Record, User/Role/Permission, Reference Data, Sync Ledger.

## 4. Non-Functional Requirements
- Performance & Scale: Support 50–200 concurrent users, ≤2 seconds latency for standard transactions (p95), ≤5 seconds for scan flows, 5k–50k probecards, 10–50 activity events/card/year, ≤5 seconds for common queries.
- Availability & Reliability: ≥99.5% monthly uptime (Phase 1), hourly incremental and daily full backups (retain 30–90 days), disaster recovery RPO ≤4 hours, RTO ≤8 hours, optional offline mode with local queue and auto-sync.
- Security & Compliance: At-rest encryption (AES-256), in-transit TLS 1.2+, RBAC + SSO, least-privilege, tamper-evident logs, avoid PII beyond corporate ID/email, align with internal IT/fab security standards.
- Usability & UI/UX: Support for desktop, tablet, mobile; responsive UI; WCAG 2.1 AA where practical; English default, multi-language ready; time zone/24h format configurable; scan-first workflows with minimal taps and high contrast.
- Logging, Monitoring, & Alerting: System logs for auth, API, errors, performance; health checks; alerts to Admin on sync failures, exceptions, SLA breaches.

## 5. Constraints
- Architecture: Web app (SPA or standard), REST API, relational DB (e.g., SQL Server or PostgreSQL).
- Hosting: On-prem or private cloud per IT policy; hardened OS images.
- QR labels must be durable for fab environment (chemical/abrasion resistant); scan distances and lighting must be tested.
- Server and clients must be NTP synchronized; server authoritative for timestamps.
- Compliance with internal IT security standards and fab requirements.

## 6. Assumptions
- External SQL source is authoritative for designated probecard master data fields.
- SSO integration will be available via Azure AD/Entra ID or equivalent.
- Users will have access to devices capable of QR scanning (camera-based or USB scanners).
- Initial data load and QR issuance will be supported by field verification.
- Support and incident response will be provided during local business hours with on-call for production.

## 7. Open Questions
- TBD