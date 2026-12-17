# Technical Plan: Document Uploads

## Context and Constitution Check

Extend the existing .NET 8 Blazor Server app, EF Core SQL Server LocalDB and
cookie-based mock authentication. This is training software, not production.
Authorization occurs server-side. No cloud dependency is introduced.

## Design

Use an EF Document entity, a local filesystem implementation of
`IFileStorageService`, and a document service for validation, project access,
upload ordering, cleanup, and owner-only listing/downloads. The page uses
`InputFile`, captures metadata before copying its stream, resets with `@key`,
and reports progress and individual errors. The download endpoint checks access.

Existing databases created by `EnsureCreated` require a non-destructive,
documented schema upgrade; never delete existing data or a LocalDB instance.
Use a dedicated database and storage directory for validation.

## Verification

Build the existing project and run focused document tests; verify uploads, lists,
errors, isolation and persistence in a browser using dedicated test data.
Record any unperformed checks. Later user stories remain unimplemented.
