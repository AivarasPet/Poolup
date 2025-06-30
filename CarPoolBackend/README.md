# CarPool Backend

A .NET Core Web API backend for the CarPool ridesharing application with real-time messaging and Facebook Limited Login authentication.

## Quick Start

```bash
# Clone and navigate to backend
cd CarPoolBackend

# Start dependencies (PostgreSQL + Kafka)
docker-compose up -d

# Build and run
dotnet build
dotnet run --project CarPool.Api/CarPool.Api.csproj
```

## 🔐 Facebook Limited Login Testing

For testing Facebook Limited Login integration:

- **📖 [Complete Testing Guide](docs/FACEBOOK_LIMITED_LOGIN_TESTING.md)** - Detailed instructions and setup

### Testing Requirements

**Important**: Facebook Limited Login can only be tested through:
- iOS native apps with Facebook SDK
- React Native applications
- Physical iOS devices or Xcode simulator

Browser-based testing is not supported for Limited Login tokens.

## Architecture

- **Clean Architecture** with Domain, Application, Infrastructure layers
- **Entity Framework Core** with PostgreSQL
- **SignalR** for real-time messaging
- **JWT Authentication** with Facebook Limited Login
- **Apache Kafka** for event publishing
- **Vonage SMS** for phone verification

## Development

```bash
# Database migrations
dotnet ef migrations add MigrationName --context CarPoolDbContext --project Infrastructure/Carpool.Infrastructure.csproj --startup-project CarPool.Api/CarPool.Api.csproj

# Update database
dotnet ef database update --context CarPoolDbContext --project Infrastructure/Carpool.Infrastructure.csproj --startup-project CarPool.Api/CarPool.Api.csproj

# Run with Docker
docker build -t ecs/carpool -f ./CarPool.Api/Dockerfile .
```

## Configuration

Update `appsettings.json` with your credentials:

```json
{
  "FacebookApp": {
    "AppId": "your-facebook-app-id",
    "AppSecret": "your-facebook-app-secret"
  },
  "VonageOptions": {
    "ApiKey": "your-vonage-api-key",
    "ApiSecret": "your-vonage-api-secret"
  }
}
```

## API Endpoints

- `POST /api/auth/login-facebook` - Facebook Limited Login authentication (iOS/React Native only)
- `POST /api/auth/phone-login` - Phone number authentication
- `GET /api/trips` - Search available trips
- `POST /api/trips` - Create new trip
- `GET /api/conversations` - User conversations
- Real-time messaging via SignalR at `/notifyHub`

## Testing

Currently no test projects exist. To add tests:

```bash
dotnet new xunit -n CarPool.Tests
dotnet add CarPool.Tests reference CarPool.Api/CarPool.Api.csproj
```