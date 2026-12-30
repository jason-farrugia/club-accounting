# ClubAccounting

Backend for club accounting. Install .NET SDK 11.0.101 or a later 11.0 feature band (see `global.json`). See [local database and API setup](../Readme.md) for runtime prerequisites.

```sh
dotnet restore
dotnet build
dotnet test
```

`ClubAccounting.slnx` groups the API, Application, Infrastructure and Domain under `src/` and xUnit projects under `tests/`. `.gitignore` excludes build and IDE files. `Directory.Build.props` sets net11.0 and enforces `.editorconfig` style; warnings fail the build.

To add a library (or use `xunit` under `tests/`):

```sh
dotnet new classlib -o src/ClubAccounting.Example --no-restore
dotnet sln add src/ClubAccounting.Example
```

Remove template properties inherited from shared props. Use `dotnet add <project> package <name>` to maintain versions in `Directory.Packages.props` and versionless `PackageReference` entries in projects.
