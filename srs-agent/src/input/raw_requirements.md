Probecard Management System – High‑Level Requirements (HLR)
1) Business Context & Objectives
Goal: Provide a centralized, controlled system to manage the full lifecycle and movement of probecards across production lines and storage, integrated with an authoritative SQL master data source.
Objectives:
Maintain an accurate, real-time view of probecard inventory, status, and location.
Enforce controlled Track-In / Track-Out / Floating (Un-Track) processes via QR code scanning.
Maintain end-to-end activity history (audit trail) for traceability and compliance.
Improve availability, reduce lost time, and prevent misplacement or mis-use of probecards.
Provide reliable data synchronization from the external SQL source every 2 hours.
2) Scope
In-scope:
Probecard master data ingestion from external SQL source.
QR code-based tracking of probecards and locations.
Operational transactions: Track-In, Track-Out, Un-Track (Floating), status updates.
Status, lifecycle, and condition management.
Activity history (audit trail) for all operations and changes.
User & role-based access control (RBAC).
Reporting, dashboards, and alerts.
Integration interfaces (API) and configurable rules.
Out-of-scope (initial phase, unless otherwise requested):
MES or Equipment direct interfaces (SECS/GEM, E142) beyond basic APIs.
Predictive maintenance or advanced analytics (Phase 2 candidate).
Supplier/vendor portal for external parties.
Financial modules (asset depreciation, cost accounting).
3) Stakeholders & User Roles
Stakeholders: Production Manager, Line Operators, Manufacturing Engineers, Equipment Engineers, Quality/QA, IT/Admin, Inventory/Stores, Planning.
User Roles (initial RBAC model):
Operator: Scan QR, execute Track-In/Track-Out/Floating, view assigned data.
Shift Lead / Supervisor: All operator rights + approve exceptions, override with reason.
Engineer: Update status/condition, set maintenance windows, define rules per product/family.
QA: Audit history, non-conformance review, lock/unlock probecard usage.
Admin (IT): Manage users/roles, reference data, integrations, configurations.
Viewer (Read-only): View dashboards/reports, no transaction rights.
4) Key Use Cases & Process Overview
Data Sync (Every 2 Hours):
System pulls probecard master data from external SQL (authoritative source).
Sync includes create/update/retire of probecards and key attributes (see §6).
Conflicts and validation errors logged; alert Admin on failures.
Track-In (to a Tool/Line/Location):
Operator scans probecard QR + location QR (or selects location).
System validates eligibility (status, capability matching, calibration valid, not already in-use).
Records transaction with timestamp, user, line/tool, lot/context (optional MES integration).
Updates probecard current location & status (e.g., “In Use”).
Track-Out (from a Tool/Line/Location):
Operator scans probecard; system validates current state.
Updates location to transit or next known location; status changes (e.g., “Available”).
Optional reason/codes (end of run, lot change, PM required, fail, etc.).
Un-Track / Floating:
For temporary removal from controlled location (e.g., in transit).
Status set to “Floating” or “In Transit” with optional expected destination/time.
Alerts if floating exceeds threshold.
Status Update / Condition Change:
Engineer/QA updates status (e.g., “Quarantined”, “Under Maintenance”, “Decommissioned”).
Requires reason code, attachments (photos/inspection report), and e-sign (optional).
Audit & Traceability:
Every change—who, when, what, where, why (reason codes)—is captured immutably.
Filterable, exportable audit log with drill-down to transactions.
5) Functional Requirements
5.1 Data Synchronization (External SQL)
Frequency: Every 2 hours (configurable window).
Mode: Pull or read replica access as provided by IT.
Data Objects: Probecard master, part/family mapping, vendor, calibration/PM due dates (if authoritative), ownership, attributes (see §6).
Conflict Handling:
External source is the system of record for designated fields (define field-level ownership).
Local-only fields (e.g., last known location) must not be overwritten by sync.
Error Handling: Retry policy, error queue, alerting to Admin; detailed sync logs.
Partial Sync: Incremental sync by delta timestamp or change flags (if available).
Data Validation: Reject malformed records with reasons; quarantine for review.
5.2 Probecard Master Data Management
Fields (non-exhaustive):
Identification: Probecard ID (unique), Serial No., Asset Tag, QR Code Value, Barcode backup.
Specifications: Technology/node, Product/Family, Pitch, Pin count, Type (cantilever/vMEMS/etc.), Orientation, Interface, Compatible Tool Models.
Lifecycle & Compliance: Date in-service, Last used, Usage counters (touchdowns/hours), Calibration due date, PM intervals, Warranty, Qualification status.
Ownership & Location: Org/Dept, Custodian, Home Location, Current Location, Status.
Quality & Condition: Damage notes, Yield impact flag, NCR/Deviation links.
Sourcing: Vendor, PO, Cost center (optional).
Custom Attributes: Configurable key-value pairs per site/business unit.
5.3 QR Code Tracking
QR Format: Unique, immutable code per probecard; support for QR Model 2; error correction level M or Q (configurable).
Location QR: Unique QR for each location (fab area, shelf, stockroom, tool or chamber).
Device Support: Camera-based scanning via browsers on tablet/phone, and USB scanners on terminals.
Scan Flow: Real-time validation, audible/visual feedback, offline queue (optional).
5.4 Track Operations
Track-In:
Inputs: Probecard QR, Location QR (tool/chamber/line), optional Lot ID/WO.
Validations: Status=eligible, not quarantined/decommissioned, compatible tool family, calibration/PM not overdue (or override with approval).
Effects: Set status “In Use”, update location, write audit activity, increment usage counters (configurable by event).
Track-Out:
Inputs: Probecard QR, from-location derived, optional to-location.
Effects: Set status “Available” (or “In Transit” if destination unknown), update location, audit record.
Un-Track (Floating):
Inputs: Probecard QR, reason code, optional expected destination/time.
Effects: Set status “Floating” or “In Transit”, start SLA timer & alerts.
Batch Operations: Support batch by scanning multiple probecards sequentially for the same location.
Exception Handling:
Mismatched locations, duplicate scans, missing QR, damaged label → manual entry with mandatory reason & supervisor approval.
5.5 Status & Lifecycle
Core Statuses (configurable): Available, In Use, In Transit/Floating, Quarantined, Under Maintenance, Calibration Due, Calibration Overdue, Damaged, Decommissioned/Scrapped.
Lifecycle Events: Commission, Qualify, Calibrate, Repair, PM, Re-Qualify, Scrap—each with required fields and documentation.
5.6 Activity History (Audit Trail)
Immutable log including: Timestamp, User, Role, Action, Before/After values, Reason/Comments, Related IDs (lot/tool), Device ID (optional).
Retention: Configurable retention with legal/compliance hold.
Export: CSV/Excel/PDF with filters (date range, card, location, action, user).
5.7 Inventory & Location Management
Location Hierarchy: Site → Area → Sub-area → Tool/Chamber → Shelf/Bin (configurable).
Views: By location, by status, by product family, by tool model, by overdue calibration/PM.
Counts: Real-time counts and stock inquiries; cycle counts with QR re-scan verification.
5.8 Maintenance, Calibration & Usage
Thresholds: Touchdowns/hours/usage count-driven alerts, calendar-driven calibration/PM.
Rules: Block use if overdue; allow override with reason + e-sign approval.
Records: Attach calibration certificates, PM checklists, repair notes, photos.
Counters: Auto-increment on track-in/out or via manual entry; import from external system (optional).
5.9 Notifications & Alerts
Scenarios: Calibration due/overdue, long-floating, location mismatch, repeated exceptions, low inventory for family, failed sync.
Channels: In-app, email, (optional) MS Teams/Slack webhook.
Frequency: Immediate + digest; configurable per role/team.
5.10 Reporting & Dashboards
KPI Examples:
Availability %, On-time calibration %, Mean time between maintenance (MTBM).
Floating time distribution, Track-in/out cycle efficiency, Exceptions rate.
Inventory by status/product/tool family, Aging by condition.
Self-Service Filters: Date, site, area, product family, tool model, status.
Exports: CSV/Excel; scheduled report delivery.
5.11 Integrations & APIs
Inbound: External SQL (authoritative master) via read; optional MES/ERP imports (lots, work orders).
Outbound: REST/JSON APIs for MES/CMMS/BI; webhooks on events (track-in/out, status change).
Security: OAuth2/OpenID Connect, API keys per service; IP allowlisting.
Idempotency: For retries on webhook delivery.
5.12 User Management & Security
SSO: Integration with corporate identity (Azure AD/Entra ID or equivalent).
RBAC: Role- and permission-based access; location scoping (site/area).
Segregation of Duties: Prevent operators from approving their own overrides.
Audit & Compliance: Admin actions fully audited; configurable password/timeout policies (if local accounts needed).
5.13 Data Model (High-Level Entities)
Probecard (1) — Status, Spec, Ownership, Attributes, Counters
Location (hierarchical)
Activity Log (append-only)
Calibration/PM Record (attachments)
User / Role / Permission
Reference Data (tool models, product families, reason codes)
Sync Ledger (source record pointers, checksum, last-seen timestamp)
6) Data Fields (Illustrative)
Probecard:
ID (PK), QR Value, Serial No., Asset Tag, Vendor, Model, Technology/Node, Product Family, Pin Count, Pitch, Type, Compatible Tool Models (list), Date Commissioned, Last Used, Usage Counts (touchdowns/hours), Calibration Due Date, Calibration Status, PM Due Date, Lifecycle Status, Home Location, Current Location, Owner Dept, Custodian, Notes, Custom Attributes (k/v), Attachments.
Location:
Location ID (PK), Name, Type (Site/Area/Tool/Chamber/Shelf), Parent Location ID, QR Value, Description, Capacity (optional), Active Flag.
Activity:
Activity ID, Timestamp, User, Role, Action (Track-In/Out/Floating/Status Change/etc.), Probecard ID, From Location, To Location, Reason Code, Comments, Before/After Snapshot (JSON), Related Lot/WO/Tool, Attachments, Device Info (optional).
7) Non-Functional Requirements (NFRs)
7.1 Performance & Scale
Users: 50–200 concurrent (configurable by site growth).
Latency: ≤ 2 seconds for standard transactions (p95) on LAN; ≤ 5 seconds for scan flows including validation.
Data Volume: 5k–50k probecards, ~10–50 activity events/card/year.
Reporting: Pre-aggregations or indexed views for dashboards; ≤ 5 seconds p95 for common queries.
7.2 Availability & Reliability
Uptime: ≥ 99.5% monthly (Phase 1), aiming 99.9% (Phase 2).
Backups: Hourly incrementals, daily full; retain 30–90 days.
Disaster Recovery: RPO ≤ 4 hours, RTO ≤ 8 hours (configurable).
Offline Mode (Optional): Local queue on client devices when network drops; auto-sync later with conflict resolution.
7.3 Security & Compliance
Data Protection: At-rest encryption (AES-256), in-transit TLS 1.2+.
Access Control: RBAC + SSO; least-privilege principle.
Audit: Tamper-evident logs; export for audits; immutable store or WORM (optional).
PII: Avoid storing PII beyond corporate ID/email.
Compliance: Align with internal IT security standards and fab requirements.
7.4 Usability & UI/UX
Devices: Desktop terminals, rugged tablets, mobile phones; responsive UI.
Accessibility: WCAG 2.1 AA guidelines where practical.
Localization: English (default) + multi-language ready; time zone & 24h format configurable.
Scan-first Workflows: Minimize taps; large buttons; high contrast; haptic/audio cues.
7.5 Logging, Monitoring, & Alerting
System Logs: Auth, API, errors, performance metrics.
Health Checks: API heartbeat, sync job status, queue depth.
Alerts: Email/Teams to Admin on sync failures, repeated exceptions, SLA breaches.
8) Rules & Validations (Examples)
Cannot Track-In if Calibration Overdue unless override with reason + Supervisor approval and e-sign.
One active location per probecard; prevent concurrent Track-In on multiple tools.
Duplicate QR detection; reject on conflict.
Floating timeout (e.g., >2 hours) triggers alert/escalation.
Compatibility check: Probecard’s tool model list must include target tool/chamber model.
Maintenance lock prevents any Track-In until cleared.
9) Error Handling & Exceptions
Scan Failure: Provide manual lookup with reason entry; log as exception.
Sync Conflict: Show conflict report; allow Admin to accept source-of-truth updates.
Partial Transactions: Use ACID transactions; roll back on failure.
Network Loss: Queue scans locally and re-apply with timestamps; idempotency keys prevent duplicates.
10) Implementation & Environment Assumptions
Architecture: Web app (SPA or standard), REST API, relational DB (e.g., SQL Server or PostgreSQL).
Hosting: On-prem or private cloud per IT policy; hardened OS images.
Labeling: QR labels durable for fab environment (chemical/abrasion); test scan distances and lighting.
Time Sync: Server and clients NTP synchronized; server authoritative timestamps.
11) Migration & Rollout
Initial Load: Import existing probecard data from current SQL into system DB; validate and reconcile IDs.
QR Issuance: Generate/print QR for any missing; field verification plan.
Pilot: 1 area/toolset first; collect feedback; then phased rollout.
12) Training & Change Management
Operator Training: Scan workflows, exceptions, and safety.
Engineer/QA Training: Status/lifecycle, reports, thresholds.
Admin Training: Sync monitoring, role management, configuration.
Job Aids: One-page scan flow, reason codes sheet.
13) Service Levels & Support
Support Hours: Local business hours + on-call for production.
Incident SLAs: P1 (system down) 1h response/8h restore; P2 4h/24h; P3 1 bus. day.
Enhancement Process: Quarterly release planning; change requests logged and prioritized.
14) Acceptance Criteria (Samples)
100% of probecards from source SQL appear in system within 2 hours + 15 minutes of change.
Track-In/Out via QR completes ≤ 2 seconds p95 with correct status/location update.
Activity log shows full trace for any probecard over last 12 months, exportable to CSV.
Calibration overdue blocks Track-In unless approved by Supervisor with reason logged.
Floating alert triggers after configured threshold and visible on dashboard & via email.

16) Glossary
Probecard: Test interface hardware used in wafer probe.
Track-In/Track-Out: Operational movement into/out of a specific location (tool/chamber/line).
Floating/Un-Track: Temporarily not tied to a specific controlled location; in transit.
Calibration/PM: Periodic calibration/preventive maintenance activities.
Authoritative Source: System of record for a given data element.