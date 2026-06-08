# MenuHub

A comprehensive restaurant management platform built with ASP.NET Core 8, Clean Architecture, and modern development practices.

## Project Description

MenuHub is a sophisticated SaaS platform designed to help restaurant owners manage their dining establishments efficiently. The application provides comprehensive features for restaurant information management, menu creation, QR code generation, and much more.

## Architecture Overview

MenuHub follows **Clean Architecture** principles with clear separation of concerns:

```
MenuHub.Domain/           - Domain entities and business logic
MenuHub.Application/      - Application services, CQRS, validators, DTOs
MenuHub.Persistence/      - EF Core DbContext, repositories, seeding
MenuHub.Infrastructure/   - External services, email, storage
MenuHub.Api/             - API endpoints and controllers
MenuHub.Web/             - Web UI (if applicable)
MenuHub.UnitTests/       - Unit tests
MenuHub.IntegrationTests/ - Integration tests
```

### Key Patterns Implemented

- **CQRS** (Command Query Responsibility Segregation)
- **Repository Pattern** with Unit of Work
- **Dependency Injection** using Microsoft.Extensions.DependencyInjection
- **FluentValidation** for input validation
- **AutoMapper** for object mapping
- **MediatR** for command/query handling
- **JWT** for authentication
- **Soft Delete** support for data integrity
- **Pagination** and filtering capabilities

## Completed Phases

### Phase 1: Architecture, Domain Models, EF Core, Database
- ✅ Solution structure with Clean Architecture
- ✅ Domain entities and models
- ✅ EF Core configuration and DbContext
- ✅ Database migrations
- ✅ Repository pattern implementation

### Phase 2: Authentication, Identity, JWT, Roles
- ✅ ASP.NET Core Identity integration
- ✅ User and Role entities
- ✅ JWT token generation and validation
- ✅ Role-based authorization
- ✅ Secure password hashing

### Phase 3: Restaurant Management Module
- ✅ Restaurant domain entity with comprehensive properties
- ✅ EF Core configuration and migrations
- ✅ Repository interfaces and implementations
- ✅ DTOs for requests and responses
- ✅ FluentValidation validators
- ✅ CQRS Commands and Queries
- ✅ Command and Query handlers
- ✅ AutoMapper profiles
- ✅ API controller with endpoints
- ✅ JWT protection and authorization
- ✅ Soft delete support
- ✅ Pagination and search capabilities
- ✅ Seed data for demo restaurants
- ✅ Unit and integration tests

## Technology Stack

### Backend
- **Framework**: ASP.NET Core 8
- **ORM**: Entity Framework Core 8
- **Database**: SQL Server
- **Authentication**: JWT (JSON Web Tokens)
- **Identity**: ASP.NET Core Identity
- **API Documentation**: Swagger/OpenAPI
- **Validation**: FluentValidation
- **Mapping**: AutoMapper
- **Command Bus**: MediatR
- **Logging**: Serilog
- **Testing**: xUnit, NSubstitute

### Tools & Services
- **Version Control**: Git
- **CI/CD**: GitHub Actions
- **Containerization**: Docker
- **API Testing**: Thunder Client / Postman

## Setup Instructions

### Prerequisites
- .NET 8 SDK or later
- SQL Server (LocalDB or SQL Server Express)
- Git

### Development Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/MenuHub.git
   cd MenuHub
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Configure the database**
   - Update connection string in `appsettings.Development.json` if needed
   - Default: LocalDB with database name `MenuHub_Dev`

5. **Apply migrations**
   ```bash
   cd src/MenuHub.Api
   dotnet ef database update
   ```

6. **Run the API**
   ```bash
   cd src/MenuHub.Api
   dotnet run
   ```

7. **Access the API**
   - Swagger UI: `https://localhost:7001/swagger`
   - Health Check: `https://localhost:7001/api/health`

## Docker Instructions

### Build Docker Image
```bash
docker build -f Dockerfile -t menuhub:latest .
```

### Run Docker Container
```bash
docker run -p 7001:8080 \
  -e "ConnectionStrings__DefaultConnection=Server=host.docker.internal;Database=MenuHub_Docker;User Id=sa;Password=YourPassword@123;TrustServerCertificate=True" \
  -e "Jwt__Key=YourSuperSecretKeyThatIsAtLeast32CharactersLong" \
  -e "Jwt__Issuer=MenuHub" \
  -e "Jwt__Audience=MenuHubUsers" \
  menuhub:latest
```

### Using Docker Compose
```bash
docker-compose up -d
```

Access the API at `http://localhost:7001/swagger`

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login and get JWT token
- `POST /api/auth/refresh-token` - Refresh access token

### Restaurants
- `POST /api/restaurants` - Create restaurant (RestaurantOwner/SuperAdmin)
- `PUT /api/restaurants/{id}` - Update restaurant (Owner/SuperAdmin)
- `DELETE /api/restaurants/{id}` - Delete restaurant (Owner/SuperAdmin)
- `GET /api/restaurants` - List all published restaurants
- `GET /api/restaurants/{id}` - Get restaurant by ID
- `GET /api/restaurants/slug/{slug}` - Get restaurant by slug

## Environment Configuration

### appsettings.Development.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MenuHub_Dev;Integrated Security=true;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong",
    "Issuer": "MenuHub",
    "Audience": "MenuHubUsers",
    "ExpirationMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

## Testing

### Run Unit Tests
```bash
dotnet test tests/MenuHub.UnitTests
```

### Run Integration Tests
```bash
dotnet test tests/MenuHub.IntegrationTests
```

### Run All Tests
```bash
dotnet test
```

## Database Schema

### Key Tables
- **Users** - Application users (from AspNetUsers)
- **Roles** - Role definitions (from AspNetRoles)
- **UserRoles** - User-role associations
- **Restaurants** - Restaurant information with soft delete support

## Contributing

1. Create a feature branch: `git checkout -b feature/your-feature`
2. Commit changes: `git commit -m 'Add your feature'`
3. Push to branch: `git push origin feature/your-feature`
4. Open a Pull Request

## Development Branches

- `main` - Production-ready code
- `develop` - Development branch
- `feature/restaurant-management` - Restaurant features
- `feature/category-management` - Menu category features
- `feature/menu-management` - Menu item management
- `feature/qr-management` - QR code generation and management

## License

This project is proprietary and confidential.

## Support

For issues and feature requests, please open an issue on GitHub or contact the development team.

## Authors

- **Development Team** - Initial implementation
- **You** - Contributing developer

---

**Last Updated**: June 2026  
**Current Version**: 1.0.0-alpha
