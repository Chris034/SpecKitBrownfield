# Tasks: Document Uploads

## Implementation Strategy

**MVP first: T001–T012**: setup, foundation and US1 only. Later stories
remain unchecked and are not part of this lab implementation.

## Setup

- [x] T001 Record constitution in `.specify/memory/constitution.md`.
- [x] T002 Record specification and checklist in `specs/001-document-uploads/`.
- [x] T003 Record design, contracts and quickstart in `specs/001-document-uploads/`.

## Foundation

- [x] T004 Add document metadata and non-destructive schema upgrade in `ContosoDashboard/Data/` and `ContosoDashboard/Program.cs`.
- [x] T005 Add local storage abstraction in `ContosoDashboard/Services/`.
- [x] T006 Add project authorization and upload orchestration in `ContosoDashboard/Services/`.
- [x] T007 Register services and authenticated download endpoint in `ContosoDashboard/Program.cs`.
- [x] T008 Add focused automated coverage in `ContosoDashboard.Tests/`.

## US1: Upload and view own documents

- [x] T009 [US1] Create upload and listing UI in `ContosoDashboard/Pages/Documents.razor`.
- [x] T010 [US1] Add navigation and required identity claims in `ContosoDashboard/`.
- [x] T011 [US1] Document setup, schema upgrade and unscanned-file warning in `README.md`.
- [x] T012 [US1] Verify build, tests and browser acceptance in `specs/001-document-uploads/quickstart.md`.

## Future Stories

- [ ] T013 [US2] Add authorized project browsing, filtering and search in `ContosoDashboard/Pages/`.
- [ ] T014 [US3] Add preview, metadata editing, replacement, deletion and sharing in `ContosoDashboard/`.
- [ ] T015 [US4] Add task and dashboard integration, notifications and audit reporting in `ContosoDashboard/`.
- [ ] T016 Add real malware scanning and verify performance targets before production in `ContosoDashboard/`.
