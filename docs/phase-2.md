# MenuHub Phase 2

## Delivered

- ASP.NET Core Identity registration and login endpoints.
- JWT token generation with role claims.
- Email confirmation endpoint and token generation.
- Forgot/reset password endpoints using Identity token providers.
- Role-based self-registration limited to `RestaurantOwner` and `Customer`.
- Required role seeding helper for development startup.
- FluentValidation request validators for all auth commands.
- Swagger-visible `AuthController` endpoints.
- Unit tests for auth validation.
- Stable SDK pin through `global.json` to avoid preview SDK build failures.

## Folder Structure

```text
src/MenuHub.Application/Auth/
  AuthRequests.cs
  AuthResponses.cs
  AuthValidators.cs

src/MenuHub.Application/Common/Interfaces/
  IJwtTokenService.cs

src/MenuHub.Api/Controllers/
  AuthController.cs

src/MenuHub.Api/Services/
  JwtTokenService.cs
  IdentityRoleSeeder.cs

tests/MenuHub.UnitTests/
  AuthValidatorTests.cs

database/
  002_auth_seed.sql
```

## SQL Scripts

Run after Phase 1 schema:

```powershell
sqlcmd -S localhost,1433 -d MenuHub -U sa -P $env:SA_PASSWORD -i database/002_auth_seed.sql
```

The script idempotently ensures `SuperAdmin`, `RestaurantOwner`, and `Customer`.

## API Endpoints In This Phase

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/forgot-password`
- `POST /api/auth/reset-password`
- `POST /api/auth/confirm-email`

Registration returns an email confirmation token until an SMTP/email provider is added. Login requires confirmed email.

## Deployment Notes

Set JWT configuration in environment-specific configuration or environment variables:

```powershell
$env:Jwt__Issuer = "MenuHub"
$env:Jwt__Audience = "MenuHub.Web"
$env:Jwt__Key = "Your_64_Character_Minimum_Production_Jwt_Signing_Key_Value"
$env:Jwt__ExpiresMinutes = "120"
```

Run `database/002_auth_seed.sql` during deployment before allowing registrations.

## Verification

```powershell
dotnet build src/MenuHub.Api/MenuHub.Api.csproj --no-restore -m:1 -nr:false -p:UseSharedCompilation=false
dotnet test tests/MenuHub.UnitTests/MenuHub.UnitTests.csproj --no-restore -m:1 -nr:false -p:UseSharedCompilation=false
dotnet test tests/MenuHub.IntegrationTests/MenuHub.IntegrationTests.csproj --no-restore -m:1 -nr:false -p:UseSharedCompilation=false
```

## Git Commit Message

```text
feat: implement authentication module
```
