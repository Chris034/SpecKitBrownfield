# Document Upload and Management

## User Scenarios & Testing

### US1: Upload and view my documents (P1, MVP)

Given a signed-in employee, when they select supported files of up to 25 MiB
each and supply a title and category, then each successful upload appears in
their own document list with category, upload date, size and optional project.
The employee sees progress and a result for each file.

Given missing metadata, unsupported files, oversized files, an inaccessible
project, or a storage failure, when the employee uploads, then the affected file
is rejected with a clear error and no successful metadata record is created.

Given a document owned by the employee, when they request its download, then it
is returned only if they still have access to its associated project, if any.
Other users cannot download the document in this MVP.

### US2: Project documents, search and organization (future)

Project members can browse project documents, and authorized users can search,
sort by title, upload date, category or size, and filter by category, project or
date range. Search covers title, description, tags, uploader and project and
returns only authorized results. Search and lists target two seconds for 500
documents.

### US3: Manage and share documents (future)

Authorized users can preview, edit metadata, replace, delete and share documents;
recipients are notified and see a Shared with Me list. Preview covers PDF and
images. Owners may delete after confirmation; project managers may delete their
project documents. Team leads manage team documents, and administrators have
audit access. Sharing can target specific users or teams.

### US4: Integrations and audit (future)

Attach documents to tasks, show recent documents and counts on the dashboard,
notify project members of new project documents, log uploads, downloads,
deletions and shares, and provide administrator reports on document types,
uploaders and access patterns. Task uploads inherit the task project; the
dashboard widget shows five recent uploads.

## Requirements

- Accept PDF, Word, Excel, PowerPoint, text, JPEG and PNG files up to
  25 MiB each; support multiple files with per-file results.
- Require title and category: Project Documents, Team Resources, Personal Files,
  Reports, Presentations, or Other. Description, project and tags are optional.
- Record uploader, upload time, original name, size and MIME type.
- Require authentication and server-side authorization for uploads and downloads.
- Work offline with local storage and do not expose stored files publicly.
- **Training exception:** malware scanning is not implemented. Disclose this
  explicitly; production deployment requires genuine scanning before storage.
- Future targets: upload 25 MiB within 30 seconds; preview within three seconds;
  70% adoption, 90% categorized and zero access incidents after launch.

## Clarifications

- A project upload requires current manager or member status, checked on the
  server. Removal from the project removes download access in this MVP.
- Filenames are display metadata only, never filesystem paths.
- Failures are reported per file; successfully uploaded files remain available.
- This MVP does not claim production security or malware detection.
- Project deletion, sharing and related retention are future design decisions.

## Success Criteria

- An employee can upload and subsequently list their own valid document.
- Invalid files and unauthorized project access produce clear errors.
- Uploaded data persists after restart and is unavailable without authorization.
- Existing dashboard capabilities continue to work.

## Assumptions and Exclusions

Mock authentication and local disk are training-only. Collaboration, version
history, quotas, recovery, external integrations and mobile apps are excluded.
