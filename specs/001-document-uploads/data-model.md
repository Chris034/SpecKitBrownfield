# Data Model

## Document (MVP)

`DocumentId` integer primary key; `Title` and text `Category` required;
`Description`, `Tags` and `ProjectId` optional; `UserId` required; original
`FileName`, relative unique `FilePath`, MIME `FileType` (maximum 255), `FileSize`
in bytes, and UTC `UploadedAt` required. Project and user foreign keys reference
existing entities. Files are created before records and deleted on failed save.

Document shares and task links belong to future stories, not the MVP schema.
