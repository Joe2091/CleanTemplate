# CleanTemplate

A .NET 10 Web API.

## Getting started

You need the .NET 10 SDK or later.

1. Check the connection string in `src/CleanTemplate.Api/appsettings.Development.json`.
2. Create the first migration:

   ```powershell
   dotnet tool restore
   dotnet ef migrations add InitialCreate --project src/CleanTemplate.Infrastructure --startup-project src/CleanTemplate.Api
   ```

3. Run the API. In development it applies new migrations when it starts.

   ```powershell
   dotnet run --project src/CleanTemplate.Api
   ```

| URL | What it is |
| --- | --- |
| <http://localhost:5077/scalar> | API reference where you can try requests (development only) |
| <http://localhost:5077/health/live> | Whether the process responds |
| <http://localhost:5077/health/ready> | Whether the database responds too |

Run the tests with `dotnet test`. They need no database.

## Structure

| Project | Contains | Depends on |
| --- | --- | --- |
| `Domain` | Entities, enums and the rules that always hold | Nothing |
| `Application` | Services, DTOs and the interfaces they need | Domain |
| `Infrastructure` | EF Core, repositories, migrations | Application |
| `Api` | Controllers, error responses, startup | Application, Infrastructure |

## Adding a feature

1. Add the entity to `Domain/Entities`, inheriting `BaseEntity`. Its id and its created and updated dates are filled in for you.
2. Add a `DbSet` to `DataContext`, a configuration in `Infrastructure/Configurations`, and a migration.
3. Add DTOs, a mapping, a service and its interface to `Application`, and register the service in its `DependencyInjection.cs`. `IRepository<YourEntity>` works without further setup.
4. Add a controller. Return `this.ToProblem(result.Error)` when a service returns a failed `Result`.
<!--#if (!NoSample) -->

The to-do feature shows each step. Search for `Todo` to find all of it, and delete it when you no longer need it.
<!--#endif -->

## Conventions

- **Expected failures**, such as something not being found, are returned as a `Result`. Anything unexpected is an exception, which clients see as a 500 without details.
- **Package versions** are all in `Directory.Packages.props`.
- **Warnings are errors**, and `dotnet format` fixes most style ones.

## Before production

- Add authentication and authorization. Every endpoint is public until you do.
- Set `ConnectionStrings__Database` in the environment, and keep secrets out of `appsettings` files.
- Run migrations as a deployment step. The API only applies them itself in development.
