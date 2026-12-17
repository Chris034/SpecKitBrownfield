# MVP Quickstart

Build: `dotnet build .\ContosoDashboard\ContosoDashboard.csproj --nologo`.
Run: `dotnet run --project .\ContosoDashboard\ContosoDashboard.csproj`.
Run focused tests: `dotnet test .\ContosoDashboard.Tests\ContosoDashboard.Tests.csproj --nologo`.
Use an isolated LocalDB connection and storage directory for testing; do not
delete the shared LocalDB instance or an existing database. For example:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\MSSQLLocalDB;Database=ContosoDashboard_Lab14;Trusted_Connection=True;MultipleActiveResultSets=true'
$env:DocumentStorage__Root = 'C:\TrainingData\ContosoDashboardLab14'
dotnet run --project .\ContosoDashboard\ContosoDashboard.csproj
```

Startup adds the missing Documents table to an existing database without
deleting data; the database account needs create-table and index permissions.

Sign in as Ni Kang, open Documents, select a supported file, enter a title and
category, upload, and verify progress and the list. Test invalid type, oversized
file, authorization and restart separately. Files are not malware-scanned.

## Lab verification

The isolated browser run exercised a personal upload and download, two-file
upload, observed progress, 25 MiB acceptance, 25 MiB + 1 byte rejection,
unsupported extension rejection, owner isolation, and persistence after restart.
An isolated minimal existing-schema fixture retained its data while the
Documents table was added. Focused service tests cover validation, project access
and cleanup on metadata-save failure. Performance targets, production security
and real malware scanning were not verified.
