# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

CarPool is a ridesharing application built with .NET Core Web API backend and includes real-time messaging via SignalR. The system manages trips, user authentication, reservations, and conversations between users.

## Development Commands

### Building and Running
```bash
# Build the solution
cd CarPoolBackend
dotnet build

# Run the API (from CarPoolBackend directory)
dotnet run --project CarPool.Api/CarPool.Api.csproj

# Run with Docker
cd CarPoolBackend
docker build -t ecs/carpool -f ./CarPool.Api/Dockerfile .

# Start development environment (PostgreSQL + Kafka)
docker-compose up -d
```

### Testing
```bash
# No test projects currently exist
# To create tests, add xUnit test projects:
# dotnet new xunit -n CarPool.Tests
# dotnet add CarPool.Tests reference CarPool.Api/CarPool.Api.csproj
```

### Database Operations
```bash
# Add new migration
dotnet ef migrations add MigrationName --context CarPoolDbContext --project Infrastructure/Carpool.Infrastructure.csproj --startup-project CarPool.Api/CarPool.Api.csproj

# Update database
dotnet ef database update --context CarPoolDbContext --project Infrastructure/Carpool.Infrastructure.csproj --startup-project CarPool.Api/CarPool.Api.csproj
```

### Testing and Quality
The project currently lacks test projects. Any new test implementations should follow .NET testing conventions using xUnit or similar frameworks.

## Architecture

### Project Structure (Clean Architecture)
- **CarPool.Api**: Web API layer with controllers, DTOs, middleware, and SignalR hubs
- **Application**: Business logic, services, interfaces, and application handlers
- **Domain**: Domain entities, DTOs, enums, and business rules
- **Infrastructure**: Data access, repositories, Entity Framework configurations, and external services
- **Updater**: Database seeding and maintenance utilities

### Key Technologies
- **Framework**: .NET Core Web API
- **Database**: PostgreSQL with Entity Framework Core
- **Authentication**: JWT Bearer tokens with Facebook integration
- **Messaging**: Apache Kafka for external events
- **Real-time**: SignalR for live notifications
- **SMS Verification**: Vonage (formerly Nexmo)
- **Logging**: Serilog with file output
- **Caching**: In-memory cache with custom WebCache service

### Domain Entities
- **User**: User profiles with authentication and verification
- **Trip**: Ride offerings with locations, amenities, and passenger capacity
- **TripReservation**: Booking requests and confirmations
- **Car**: Vehicle information linked to users
- **Message/Conversation**: Real-time messaging between users
- **UserReview**: Rating system for user experiences

### Services Architecture
- Repository pattern with Unit of Work
- Interface-driven design for testability
- Background services for message processing and notifications
- External event publishing via Kafka
- Cached user authentication for performance

## Configuration

### Database Connection
Default connection uses PostgreSQL on port 5433 (see docker-compose.yml). Connection string in appsettings.json targets the containerized database.

### External Services
- **Vonage**: SMS verification (API key/secret in appsettings)
- **Facebook**: OAuth authentication (App ID/secret required)
- **Kafka**: Event streaming on localhost:9092
- **Google Maps**: HTTP client configured for location services

## Development Notes

### Authentication Flow
1. Phone verification via Vonage SMS
2. Optional Facebook OAuth integration
3. JWT token generation with custom claims
4. SignalR user identification for real-time features

### Real-time Features
- Message notifications via SignalR
- Background message insertion service
- User presence tracking in conversations
- Conversation participant caching

### Event-Driven Architecture
External events published to Kafka for:
- Message delivery notifications
- Trip reservation updates
- User activity tracking

### Pull Request Workflow
1. `git checkout master && git pull`
2. `git checkout feature-branch`
3. `git rebase master`
4. `git push --set-upstream origin feature-branch` (first time) or `git push --force` (updates)

### Common Issues
- Ensure PostgreSQL and Kafka are running via docker-compose before starting the API
- Database migrations apply automatically on startup
- JWT secret key should be secure in production environments
- Facebook/Vonage credentials must be configured for authentication features