# Budget Bloom

## Docker dev environment

Run the full stack (PostgreSQL + web app):

```bash
docker compose up --build
```

- **Web app**: http://localhost:5018  
- **PostgreSQL**: `localhost:5432`, database `budgetbloom`, user/password `postgres`

Run only the database (run the app locally with `dotnet run`):

```bash
docker compose up db -d
dotnet run --project BudgetBloom.Web
```

When running the app locally, it uses the connection string in `appsettings.Development.json` (host `localhost`). When running in Docker, the app uses the `ConnectionStrings__DefaultConnection` environment variable (host `db`).

Apply EF Core migrations (from repo root):

```bash
dotnet ef database update --project BudgetBloom.Infrastructure --startup-project BudgetBloom.Web
```

Create a new migration:

```bash
dotnet ef migrations add <MigrationName> --project BudgetBloom.Infrastructure --startup-project BudgetBloom.Web
```
