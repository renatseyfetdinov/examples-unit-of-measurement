# Unit of Measurement (UoM) Microservice

A contract-first .NET 10 microservice for managing Units of Measurement with PostgreSQL, Keycloak authentication, Docker support, and comprehensive unit tests.

## Table of Contents

- [Overview](#overview)
- [Prerequisites](#prerequisites)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Running with Docker](#running-with-docker)
- [Database Migrations](#database-migrations)
- [Keycloak Setup](#keycloak-setup)
- [Obtaining Access Tokens](#obtaining-access-tokens)
- [Running Tests](#running-tests)
- [API Endpoints](#api-endpoints)
- [Sample API Calls](#sample-api-calls)
- [Environment Variables](#environment-variables)
- [Troubleshooting](#troubleshooting)

## Overview

This microservice provides a RESTful API for managing Units of Measurement master data. It follows a contract-first approach, strictly adhering to the OpenAPI specification.

**Key Features:**
- .NET 10 Web API
- PostgreSQL database with EF Core
- Keycloak JWT authentication
- Role-based authorization (uom.read, uom.write)
- Docker and docker-compose support
- Comprehensive unit tests
- Health check endpoint
- Swagger/OpenAPI documentation

## Prerequisites

- **.NET 10 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Docker Desktop** - [Download](https://www.docker.com/products/docker-desktop)
- **Docker Compose** - Included with Docker Desktop
- **PostgreSQL** (optional, if running without Docker)
- **Keycloak** (optional, if running without Docker)

## Project Structure

```
.
├── UomApi/                    # Main API project
│   ├── Controllers/          # API controllers
│   └── Program.cs            # Application entry point
├── UomApi.Services/          # Service layer (business logic)
│   ├── Models/              # DTOs and request models
│   └── UomService.cs        # Service implementation
├── UomApi.Data/              # Data access layer
│   ├── Entities/            # EF Core entities
│   ├── Migrations/          # Database migrations
│   └── UomDbContext.cs     # DbContext
├── UomApi.Tests/             # Unit tests
├── openapi.yaml              # OpenAPI specification
├── Dockerfile                # API container definition
├── docker-compose.yml        # Multi-service orchestration
└── README.md                 # This file
```

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd "Unit of Measurement"
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Build the Solution

```bash
dotnet build
```

## Running with Docker

The easiest way to run the entire stack is using Docker Compose:

### Start All Services

```bash
docker-compose up -d
```

This will start:
- **PostgreSQL** on port 5432
- **Keycloak** on port 9090
- **UoM API** on port 5000

### View Logs

```bash
docker-compose logs -f uom-api
```

### Stop All Services

```bash
docker-compose down
```

### Stop and Remove Volumes

```bash
docker-compose down -v
```

## Database Migrations

### Apply Migrations (Docker)

If running in Docker, migrations should be applied automatically. To apply manually:

```bash
docker-compose exec uom-api dotnet ef database update --project UomApi.Data/UomApi.Data.csproj --startup-project UomApi/UomApi.csproj
```

### Apply Migrations (Local)

```bash
dotnet ef database update --project UomApi.Data/UomApi.Data.csproj --startup-project UomApi/UomApi.csproj
```

### Create a New Migration

```bash
dotnet ef migrations add MigrationName --project UomApi.Data/UomApi.Data.csproj --startup-project UomApi/UomApi.csproj
```

## Keycloak Setup

### Initial Setup

1. Access Keycloak Admin Console: http://localhost:9090
2. Login with:
   - Username: `admin`
   - Password: `admin`

3. Follow the detailed setup guide in [keycloak-setup.md](keycloak-setup.md)

### Quick Setup Summary

1. Create realm: `uom-realm`
2. Create client: `uom-api` (confidential)
3. Create roles: `uom.read`, `uom.write`
4. Create test user (optional)
5. Assign roles to user/client

See [keycloak-setup.md](keycloak-setup.md) for complete instructions.

## Obtaining Access Tokens

### Using Client Credentials Flow

```bash
curl -X POST http://localhost:9090/realms/uom-realm/protocol/openid-connect/token \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=client_credentials" \
  -d "client_id=uom-api" \
  -d "client_secret=<your-client-secret>"
```

### Using Password Flow (User Authentication)

```bash
curl -X POST http://localhost:9090/realms/uom-realm/protocol/openid-connect/token \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=password" \
  -d "client_id=uom-api" \
  -d "client_secret=<your-client-secret>" \
  -d "username=testuser" \
  -d "password=<user-password>"
```

The response will contain an `access_token`:

```json
{
  "access_token": "eyJhbGciOiJSUzI1NiIsInR5cCIgOiAiSldUIiwia2lkIiA6ICJ...",
  "expires_in": 300,
  "token_type": "Bearer"
}
```

## Running Tests

### Run All Tests

```bash
dotnet test
```

### Run Tests with Coverage

```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Run Specific Test Project

```bash
dotnet test UomApi.Tests/UomApi.Tests.csproj
```

## API Endpoints

### Base URL

- **Docker**: http://localhost:5000
- **Local**: http://localhost:5000 (or configured port)

### Endpoints

| Method | Endpoint | Description | Required Role |
|--------|----------|-------------|---------------|
| GET | `/api/uom` | Get all units of measurement | uom.read |
| GET | `/api/uom/{id}` | Get unit by ID | uom.read |
| POST | `/api/uom` | Create new unit | uom.write |
| PUT | `/api/uom/{id}` | Update unit | uom.write |
| DELETE | `/api/uom/{id}` | Delete unit | uom.write |
| GET | `/health` | Health check | None |

### Swagger UI

Access Swagger documentation at:
- http://localhost:5000/swagger

## Sample API Calls

### 1. Get All Units of Measurement

```bash
curl -X GET http://localhost:5000/api/uom \
  -H "Authorization: Bearer <access_token>"
```

### 2. Get Unit by ID

```bash
curl -X GET http://localhost:5000/api/uom/{id} \
  -H "Authorization: Bearer <access_token>"
```

### 3. Create New Unit

```bash
curl -X POST http://localhost:5000/api/uom \
  -H "Authorization: Bearer <access_token>" \
  -H "Content-Type: application/json" \
  -d '{
    "code": "KG",
    "name": "Kilogram",
    "isActive": true
  }'
```

### 4. Update Unit

```bash
curl -X PUT http://localhost:5000/api/uom/{id} \
  -H "Authorization: Bearer <access_token>" \
  -H "Content-Type: application/json" \
  -d '{
    "code": "MT",
    "name": "Metric Ton",
    "isActive": true
  }'
```

### 5. Delete Unit

```bash
curl -X DELETE http://localhost:5000/api/uom/{id} \
  -H "Authorization: Bearer <access_token>"
```

### 6. Health Check

```bash
curl -X GET http://localhost:5000/health
```

## Environment Variables

### API Configuration

| Variable | Description | Default |
|----------|-------------|---------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string | `Host=postgres;Port=5432;Database=uomdb;Username=postgres;Password=postgres` |
| `Keycloak__Authority` | Keycloak authority URL | `http://keycloak:8080/realms/uom-realm` |
| `Keycloak__Audience` | Keycloak client audience | `uom-api` |
| `ASPNETCORE_ENVIRONMENT` | Environment (Development/Production) | `Development` |
| `ASPNETCORE_URLS` | API URLs | `http://+:8080` |

### Docker Environment Variables

Environment variables are configured in `docker-compose.yml`. To override:

```bash
docker-compose up -d --env-file .env
```

## Troubleshooting

### API Won't Start

1. **Check Docker services are running:**
   ```bash
   docker-compose ps
   ```

2. **Check API logs:**
   ```bash
   docker-compose logs uom-api
   ```

3. **Verify database connection:**
   - Ensure PostgreSQL is accessible
   - Check connection string in `appsettings.json` or environment variables

### Database Migration Issues

1. **Ensure EF Core tools are installed:**
   ```bash
   dotnet tool install --global dotnet-ef
   ```

2. **Check migration status:**
   ```bash
   dotnet ef migrations list --project UomApi.Data/UomApi.Data.csproj --startup-project UomApi/UomApi.csproj
   ```

### Keycloak Authentication Issues

1. **401 Unauthorized:**
   - Verify token is valid and not expired
   - Check Keycloak authority URL matches configuration
   - Ensure token includes required roles

2. **403 Forbidden:**
   - Verify user/client has `uom.read` or `uom.write` roles
   - Check role mapping in Keycloak

3. **Invalid token:**
   - Ensure Keycloak realm and client are configured correctly
   - Verify token was issued by the correct Keycloak instance

### Port Conflicts

If ports are already in use, modify `docker-compose.yml`:

```yaml
ports:
  - "5001:8080"  # Change 5000 to 5001
```

## Development

### Running Locally (Without Docker)

1. **Start PostgreSQL:**
   ```bash
   # Using Docker
   docker run -d -p 5432:5432 -e POSTGRES_PASSWORD=postgres postgres:16-alpine
   ```

2. **Start Keycloak:**
   ```bash
   # Using Docker
   docker run -d -p 9090:8080 -e KEYCLOAK_ADMIN=admin -e KEYCLOAK_ADMIN_PASSWORD=admin quay.io/keycloak/keycloak:latest start-dev
   ```

3. **Update appsettings.json:**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=uomdb;Username=postgres;Password=postgres"
     },
     "Keycloak": {
       "Authority": "http://localhost:9090/realms/uom-realm",
       "Audience": "uom-api"
     }
   }
   ```

4. **Apply migrations:**
   ```bash
   dotnet ef database update --project UomApi.Data/UomApi.Data.csproj --startup-project UomApi/UomApi.csproj
   ```

5. **Run the API:**
   ```bash
   dotnet run --project UomApi/UomApi.csproj
   ```

## License

[Specify your license here]

## Support

For issues and questions, please [create an issue](link-to-issues) or contact the development team.

