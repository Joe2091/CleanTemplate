# CleanTemplate

A `dotnet new` template for .NET 10 Web APIs with a clean architecture. It creates a complete solution under the name you choose.

## Create a project

Install the template once, from the root of this repository:

```powershell
dotnet new install .
```

Then, in the folder where you keep your projects:

```powershell
dotnet new clean-api --name MyProject
```

`MyProject` replaces `CleanTemplate` in every file name, namespace and setting. Characters that C# does not allow in a namespace become underscores, so `My-App` gives `My_App`. The new project has its own README with the next steps.

| Option | Values | Default |
| --- | --- | --- |
| `--database` | `sqlite`, `sqlserver`, `postgres` | `sqlite` |
| `--no-sample` | Leaves out the sample to-do feature | Sample included |

## Change the template

This repository is itself a working solution, so you can open, run and test it like any other project. `dotnet new install .` points at this folder, so new projects pick up your changes without reinstalling.

- `.template.config/template.json` defines the options and which files are copied.
- `README.project.md` becomes the README of new projects.
- `#if` blocks such as `#if (UseSqlServer)` mark code that depends on an option. Here in the repository, the code for SQLite with the sample is what compiles.
- Files with `Todo` in their name are left out by `--no-sample`.
- `.github/workflows/template.yml` creates, builds and tests a project for every combination of options.
