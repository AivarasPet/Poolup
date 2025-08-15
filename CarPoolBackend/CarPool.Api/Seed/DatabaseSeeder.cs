using Carpool.Infrastructure.Entities;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
using Carpool.Domain.Enum;
using System.Text.Json;

namespace CarPool.Api.Seed
{
    public class CoordinatesDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public class CityDto
    {
        public int Id { get; set; }
        public string City { get; set; } = string.Empty;
        public CoordinatesDto Coordinates { get; set; } = new();
    }

    public class CitiesRootDto
    {
        public List<CityDto> Places { get; set; } = new();
    }

    public class DatabaseSeeder
    {
        private readonly CarPoolDbContext _context;

        public DatabaseSeeder(CarPoolDbContext context)
        {
            _context = context;
        }

        public async Task SeedDataAsync()
        {
            await SeedLocationsAsync(); 
        }

        // Amenities are now enum-based, no database seeding required
        // The enum provides all available amenity options

        public async Task SeedLocationsAsync()
        {
            string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Seed", "lt_cities.json");
            
            if (!File.Exists(jsonFilePath))
            {
                throw new FileNotFoundException($"Lithuanian cities JSON file not found at: {jsonFilePath}");
            }

            string jsonContent = await File.ReadAllTextAsync(jsonFilePath);
            var citiesRoot = JsonSerializer.Deserialize<CitiesRootDto>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (citiesRoot == null)
            {
                throw new InvalidOperationException("Failed to deserialize root cities object from JSON file");
            }

            var cities = citiesRoot.Places;

            if (cities == null || cities.Count == 0)
            {
                throw new InvalidOperationException("No cities found in JSON file");
            }

            var entities = cities.Select(city => new LocationEntity
            {
                Id = city.Id,
                Name = city.City,
                FriendlyName = city.City, // Temporary value, will be updated by PostgreSQL
                Latitude = city.Coordinates.Latitude,
                Longitude = city.Coordinates.Longitude
            }).ToList();

            foreach (var entity in entities)
            {
                bool exists = await _context.Location
                    .AnyAsync(e => e.Id == entity.Id);

                if (!exists)
                {
                    _context.Location.Add(entity);
                }
            }

            await _context.SaveChangesAsync();

            // Create unaccent extension if it doesn't exist
            await _context.Database.ExecuteSqlRawAsync(
                "CREATE EXTENSION IF NOT EXISTS unaccent;"
            );

            // Update FriendlyName using PostgreSQL unaccent function after seeding
            await _context.Database.ExecuteSqlRawAsync(
                "UPDATE \"location\" SET \"friendly_name\" = unaccent(\"name\")"
            );
        }
    }
}