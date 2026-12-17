# Document Contracts

The authenticated Blazor page submits each selected file with title, category,
optional description, tags and project. The server validates each file, identity
and project access and reports per-file success or a specific error.

`GET /documents/{id}/download` requires authentication, ownership and current
project access if applicable. Success streams the original file as an attachment;
unknown or unauthorized documents must not expose file contents or disk paths.
