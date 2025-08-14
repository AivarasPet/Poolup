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
            await SeedAmenitiesAsync();
            await SeedLocationsAsync(); 
        }

        public async Task SeedAmenitiesAsync()
        {
            var existingAmenities = await _context.Amenity.Include(a => a.Values).ToListAsync();
            var amenitiesToSeed = new List<AmenityEntity>
            {
                new AmenityEntity
                {
                    Id = (byte)Amenities.PetsAllowed,
                    IsBoolean = true,
                    Name = "Pets allowed",
                    Values = new List<AmenityValueEntity>
                    {
                        new() { AmenityId = (byte)Amenities.PetsAllowed, Name = "Yes", Value = 1 },
                        new() { AmenityId = (byte)Amenities.PetsAllowed, Name = "No", Value = 0 },
                    }
                },
                new AmenityEntity
                {
                    Id = (byte)Amenities.Music,
                    IsBoolean = true,
                    Name = "Music",
                    Values = new List<AmenityValueEntity>
                    {
                        new() { AmenityId = (byte)Amenities.Music, Name = "Yes", Value = 1 },
                        new() { AmenityId = (byte)Amenities.Music, Name = "No", Value = 0 },
                    }
                },
                new AmenityEntity
                {
                    Id = (byte)Amenities.Talking,
                    IsBoolean = true,
                    Name = "Talking",
                    Values = new List<AmenityValueEntity>
                    {
                        new() { AmenityId = (byte)Amenities.Talking, Name = "Yes", Value = 1 },
                        new() { AmenityId = (byte)Amenities.Talking, Name = "No", Value = 0 },
                    }
                },
                new AmenityEntity
                {
                    Id = (byte)Amenities.Smoking,
                    IsBoolean = true,
                    Name = "Smoking",
                    Values = new List<AmenityValueEntity>
                    {
                        new() { AmenityId = (byte)Amenities.Smoking, Name = "Yes", Value = 1 },
                        new() { AmenityId = (byte)Amenities.Smoking, Name = "No", Value = 0 },
                    }
                },
                new AmenityEntity
                {
                    Id = (byte)Amenities.GenderPreference,
                    IsBoolean = false,
                    Name = "Gender Preference",
                    Values = new List<AmenityValueEntity>
                    {
                        new() { AmenityId = (byte)Amenities.GenderPreference, Name = "Any", Value = (byte)GenderAmenity.Any },
                        new() { AmenityId = (byte)Amenities.GenderPreference, Name = "Women only", Value = (byte)GenderAmenity.WomenOnly },
                        new() { AmenityId = (byte)Amenities.GenderPreference, Name = "Men only", Value = (byte)GenderAmenity.MenOnly },
                    }
                },
                new AmenityEntity
                {
                    Id = (byte)Amenities.Luggage,
                    IsBoolean = true,
                    Name = "Luggage",
                    Values = new List<AmenityValueEntity>
                    {
                        new() { AmenityId = (byte)Amenities.Luggage, Name = "Yes", Value = 1 },
                        new() { AmenityId = (byte)Amenities.Luggage, Name = "No", Value = 0 },
                    }
                }
            };

            foreach (var amenity in amenitiesToSeed)
            {
                var existingAmenity = existingAmenities.FirstOrDefault(a => a.Id == amenity.Id);
                if (existingAmenity != null)
                {
                    existingAmenity.Name = amenity.Name;
                    existingAmenity.IsBoolean = amenity.IsBoolean;

                    foreach (var newValue in amenity.Values)
                    {
                        var existingValue = existingAmenity.Values.FirstOrDefault(v => v.Value == newValue.Value);
                        if (existingValue == null)
                        {
                            existingAmenity.Values.Add(newValue);
                        }
                        else
                        {
                            existingValue.Name = newValue.Name;
                        }
                    }
                }
                else
                {
                    _context.Amenity.Add(amenity);
                }
            }

            await _context.SaveChangesAsync();
        }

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