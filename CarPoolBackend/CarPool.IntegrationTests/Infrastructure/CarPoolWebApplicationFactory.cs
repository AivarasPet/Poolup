using Infrastructure.BaseDbContexts;
using Carpool.Infrastructure.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace CarPool.IntegrationTests.Infrastructure;

public class CarPoolWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Set test environment first
        builder.UseEnvironment("Testing");
        
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration to avoid provider conflict
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<CarPoolDbContext>));
            if (dbContextDescriptor != null)
                services.Remove(dbContextDescriptor);

            var dbContextServiceDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(CarPoolDbContext));
            if (dbContextServiceDescriptor != null)
                services.Remove(dbContextServiceDescriptor);

            // Add InMemory database for testing with consistent naming
            var databaseName = $"TestDatabase_{GetHashCode()}"; // Use factory hash instead of random GUID
            services.AddDbContext<CarPoolDbContext>(options =>
            {
                options.UseInMemoryDatabase(databaseName)
                       .EnableSensitiveDataLogging()
                       .EnableDetailedErrors();
            });

            // Mock external services for testing
            services.RemoveAll(typeof(Carpool.Application.Interfaces.IUserVerifier));
            services.AddScoped<Carpool.Application.Interfaces.IUserVerifier, MockVonageService>();

            // Mock phone authentication service for testing (accepts "1111" as OTP)
            services.RemoveAll(typeof(Carpool.Application.Interfaces.IPhoneAuthService));
            services.AddScoped<Carpool.Application.Interfaces.IPhoneAuthService, Carpool.Application.Services.PhoneOtpServiceDevelopment>();

            // Mock Kafka event producer
            services.RemoveAll(typeof(Carpool.Application.Interfaces.Services.IExternalEventProducer<Carpool.Domain.DomainObjects.Message>));
            services.AddScoped<Carpool.Application.Interfaces.Services.IExternalEventProducer<Carpool.Domain.DomainObjects.Message>, MockExternalEventProducer>();
            
            // Mock ID generator
            services.RemoveAll(typeof(Carpool.Application.Interfaces.Services.IBigIntIdGenerator));
            services.AddScoped<Carpool.Application.Interfaces.Services.IBigIntIdGenerator, MockBigIntIdGenerator>();
            
            // Mock conversation repository to simplify complex conversation logic
            services.RemoveAll(typeof(Carpool.Application.Interfaces.Repositories.IConversationRepository));
            services.AddScoped<Carpool.Application.Interfaces.Repositories.IConversationRepository, MockConversationRepository>();
            
            // Mock UnitOfWork to avoid transaction issues with InMemory database
            services.RemoveAll(typeof(Carpool.Application.Interfaces.IUnitOfWork));
            services.AddScoped<Carpool.Application.Interfaces.IUnitOfWork, MockUnitOfWork>();
            
            // Don't mock the main repositories - let them use the in-memory database
            // This allows us to test the real business logic and relationships
            
            // Mock TripArchivalHostedService for health checks
            services.RemoveAll(typeof(CarPool.Api.HostedServices.TripArchivalHostedService));
            services.AddSingleton<CarPool.Api.HostedServices.TripArchivalHostedService, MockTripArchivalHostedService>();
            
            // Configure TripArchival options for testing
            services.Configure<CarPool.Api.Options.TripArchivalOptions>(options =>
            {
                options.GracePeriodHours = 24;
                options.RunOnStartup = false;
                options.Enabled = false;
            });
            
            // Remove background/hosted services that might interfere with testing
            var hostedServices = services.Where(s => s.ServiceType == typeof(Microsoft.Extensions.Hosting.IHostedService)).ToList();
            foreach (var service in hostedServices)
            {
                services.Remove(service);
            }
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        
        // Seed test data
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CarPoolDbContext>();
        context.Database.EnsureCreated();
        SeedTestData(context);
        
        return host;
    }

    private static void SeedTestData(CarPoolDbContext context)
    {
        try
        {
            // Seed test locations manually
            if (!context.Location.Any())
            {
                // Create LocationEntity objects directly
                var location1 = new LocationEntity
                {
                    Id = 1,
                    Name = "Vilnius",
                    FriendlyName = "Vilnius",
                    Latitude = 54.6872,
                    Longitude = 25.2797
                };
                
                var location2 = new LocationEntity
                {
                    Id = 2,
                    Name = "Kaunas", 
                    FriendlyName = "Kaunas",
                    Latitude = 54.8985,
                    Longitude = 23.9036
                };
                
                var location3 = new LocationEntity
                {
                    Id = 3,
                    Name = "Klaipėda",
                    FriendlyName = "Klaipėda", 
                    Latitude = 55.7172,
                    Longitude = 21.1175
                };
                
                context.Location.AddRange(location1, location2, location3);
            }
            
            context.SaveChanges();
        }
        catch (Exception ex)
        {
            // Log the exception but don't fail the tests
            Console.WriteLine($"Database seeding failed: {ex.Message}");
        }

    }
}