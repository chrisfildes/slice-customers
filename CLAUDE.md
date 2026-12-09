# SliceCustomers

A modular monolith on Sharpwork.Common. See `README.md` for the layout and how to run it.

- Use the `sharpwork` plugin skills to add to this solution: `add-module`, `add-entity`, `add-endpoint`, `add-outbox`, `add-inbox`, `add-http-client`.
- Every environment value and secret goes in the git-ignored local settings (`.env`, `appsettings.*.local.json`). Tracked files get only the setting's shape (an empty value) and a `${NAME}` placeholder in the `*.example` file. Never commit a password, connection string, token or environment URL.
- A module never references another module's project, only its `Contracts` project.
- Every change builds with no warnings (`TreatWarningsAsErrors`) and passes `dotnet format --verify-no-changes`.
