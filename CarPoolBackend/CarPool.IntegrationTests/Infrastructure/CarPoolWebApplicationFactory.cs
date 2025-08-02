using Infrastructure.BaseDbContexts;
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

            // Add InMemory database for testing
            services.AddDbContext<CarPoolDbContext>(options =>
            {
                options.UseInMemoryDatabase($"TestDatabase_{Guid.NewGuid()}")
                       .EnableSensitiveDataLogging()
                       .EnableDetailedErrors();
            });

            // Mock external services for testing
            services.RemoveAll(typeof(Carpool.Application.Interfaces.IUserVerifier));
            services.AddScoped<Carpool.Application.Interfaces.IUserVerifier, MockVonageService>();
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
        // Seed essential data for tests
        if (!context.Location.Any())
        {
            context.Location.AddRange(
                new Carpool.Infrastructure.Entities.LocationEntity 
                { 
                    Id = 1, 
                    Name = "Test Location 1",
                    FriendlyName = "Test Loc 1", 
                    Latitude = 54.6872, 
                    Longitude = 25.2797 
                },
                new Carpool.Infrastructure.Entities.LocationEntity 
                { 
                    Id = 2, 
                    Name = "Test Location 2",
                    FriendlyName = "Test Loc 2", 
                    Latitude = 54.6892, 
                    Longitude = 25.2817 
                }
            );
        }

        if (!context.AmenityValue.Any())
        {
            context.AmenityValue.AddRange(
                new Carpool.Infrastructure.Entities.AmenityValueEntity 
                { 
                    Id = 1, 
                    Name = "Air Conditioning",
                    AmenityId = 1,
                    Value = 1
                },
                new Carpool.Infrastructure.Entities.AmenityValueEntity 
                { 
                    Id = 2, 
                    Name = "Music System",
                    AmenityId = 1,
                    Value = 2
                }
            );
        }

        if (!context.Amenity.Any())
        {
            context.Amenity.AddRange(
                new Carpool.Infrastructure.Entities.AmenityEntity 
                { 
                    Id = 1, 
                    Name = "Comfort"
                }
            );
        }

        context.SaveChanges();
    }
}