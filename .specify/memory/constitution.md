<!--
Sync impact: template -> 1.0.0; principles established for training, security,
offline operation, simplicity, and verification. Existing spec, plan, and tasks
templates remain applicable; no template amendments required.
-->
# ContosoDashboard Constitution

## Core Principles

### I. Training, Not Production
Clearly identify mock authentication and any unimplemented security controls.
Never present training safeguards as production compliance.

### II. Authorized Access
Require authentication on protected pages and enforce access to individual
resources on the server, including project membership and document ownership.

### III. Offline First
Use the existing Blazor Server, EF Core and LocalDB architecture. Local file
storage must remain outside the web root and use an interface for migration.
Do not require cloud services for training.

### IV. Simple, Scoped Changes
Build against an approved specification. Reuse existing patterns, limit
abstraction to justified boundaries, and preserve existing behavior and data.

### V. Verification
Exercise new behavior with focused automated tests and realistic manual
acceptance checks. Report failed and unperformed checks honestly.

## Additional Constraints

Do not delete existing databases to establish test state. Protect stored files
from direct public access and use generated names rather than user paths.
Do not claim files were malware scanned unless a real scanner performed it.

## Development Workflow

Specify and clarify requirements, record design and tasks, implement the
approved MVP, and mark only verified tasks complete. Preserve later stories.

## Governance

Amend principles explicitly and update affected templates. Version changes
follow semantic versioning; review changes against this constitution.

**Version**: 1.0.0 | **Ratified**: 2026-12-16 | **Last Amended**: 2026-12-16
