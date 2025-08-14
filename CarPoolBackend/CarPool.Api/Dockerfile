#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["CarPool.Api/CarPool.Api.csproj", "CarPool.Api/"]
COPY ["Application/Carpool.Application.csproj", "Application/"]
COPY ["Domain/Carpool.Domain.csproj", "Domain/"]
COPY ["Infrastructure/Carpool.Infrastructure.csproj", "Infrastructure/"]
RUN dotnet restore "./CarPool.Api/CarPool.Api.csproj"
COPY . .
WORKDIR "/src/CarPool.Api"
RUN dotnet build "./CarPool.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
ENV BUILD_CONFIGURATION=${BUILD_CONFIGURATION}
RUN dotnet publish "./CarPool.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CarPool.Api.dll"]