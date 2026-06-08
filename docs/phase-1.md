# MenuHub Phase 1

## Delivered

- Clean Architecture solution structure under `src/` and `tests/`.
- Domain entities for users, roles, restaurants, restaurant images, categories, menu items, QR records, restaurant views, and audit logs.
- EF Core Code First `MenuHubDbContext` with Identity integration.
- Entity configurations with primary keys, foreign keys, indexes, soft delete query filters, and audit fields.
- Repository pattern and Unit of Work contracts/implementations.
- Generic API response wrapper and global exception middleware.
- Local file storage abstraction and QR code service registration.
- SQL Server schema script and seed script for Paradise Biryani, Mehfil Restaurant, and Pista House.
- Dockerfile, docker-compose, development and production appsettings.

## Folder Structure

```text
src/
  MenuHub.Api/
  MenuHub.Application/
  MenuHub.Domain/
  MenuHub.Infrastructure/
  MenuHub.Persistence/
  MenuHub.Web/
tests/
  MenuHub.UnitTests/
  MenuHub.IntegrationTests/
database/
  001_schema.sql
  seed/001_seed_sample_restaurants.sql
```

## SQL Scripts

Run `database/001_schema.sql` first, then `database/seed/001_seed_sample_restaurants.sql`.

The seed script creates:

- Paradise Biryani
- Mehfil Restaurant
- Pista House
- 4 categories per restaurant
- 20 menu items per restaurant

## API Endpoints In This Phase

- `GET /api/health`
- Swagger UI is enabled in Development.

Full authentication, restaurant, category, menu, and QR controllers are planned for Phases 2-6.

## Deployment Notes

Set these environment variables before Docker deployment:

```powershell
$env:SA_PASSWORD = "Your_Strong_Sql_Password123!"
$env:JWT_KEY = "Your_64_Character_Minimum_Production_Jwt_Signing_Key_Value"
docker compose up --build
```

## Git Commit Message

```text
feat: scaffold MenuHub clean architecture and database foundation
```
