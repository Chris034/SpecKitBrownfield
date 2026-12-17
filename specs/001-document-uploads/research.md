# Research and Decisions

- **Existing stack:** preserve .NET 8, Blazor Server, EF Core and LocalDB;
  changing SDK targets or database providers is unnecessary for this machine.
- **Identity:** reuse the cookie claims and `IProjectService`; mock identity is
  not suitable for production.
- **Storage:** generated relative paths outside `wwwroot` through
  `IFileStorageService`; do not use browser filenames as disk paths.
- **Persistence:** write the file before metadata; clean up on database failure.
  Existing `EnsureCreated` databases need a non-destructive table upgrade.
- **Malware:** no offline scanner is provided; display an explicit warning and
  defer real pre-storage scanning. A no-op scan must not imply a clean result.
- **Uploads:** copy each browser stream while it is valid; reset the input key
  after completion and handle failures individually.
