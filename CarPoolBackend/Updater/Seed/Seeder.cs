using Carpool.Infrastructure.Entities;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
using Carpool.Domain.Enum;

namespace Updater.Seed
{
    public class Seeder
    {
        private readonly CarPoolDbContext _context;

        public Seeder(CarPoolDbContext context)
        {
            _context = context;
        }

        public async Task SeedData()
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
            List<LocationEntity> entities = new List<LocationEntity>
            {
                new LocationEntity { Id = 1, FriendlyName = "Vilnius", Name = "Vilnius" },
                new LocationEntity { Id = 2, FriendlyName = "Kaunas", Name = "Kaunas" },
                new LocationEntity { Id = 3, FriendlyName = "Klaipeda", Name = "Klaipėda" },
                new LocationEntity { Id = 4, FriendlyName = "Akmene", Name = "Akmenė" },
                new LocationEntity { Id = 5, FriendlyName = "Alytus", Name = "Alytus" },
                new LocationEntity { Id = 6, FriendlyName = "Anyksciai", Name = "Anykščiai" },
                new LocationEntity { Id = 7, FriendlyName = "Ariogala", Name = "Ariogala" },
                new LocationEntity { Id = 8, FriendlyName = "Baltoji Voke", Name = "Baltoji Vokė" },
                new LocationEntity { Id = 9, FriendlyName = "Birstonas", Name = "Birštonas" },
                new LocationEntity { Id = 10, FriendlyName = "Birzai", Name = "Biržai" },
                new LocationEntity { Id = 11, FriendlyName = "Daugai", Name = "Daugai" },
                new LocationEntity { Id = 12, FriendlyName = "Druskininkai", Name = "Druskininkai" },
                new LocationEntity { Id = 13, FriendlyName = "Dukstas", Name = "Dūkštas" },
                new LocationEntity { Id = 14, FriendlyName = "Dusetos", Name = "Dusetos" },
                new LocationEntity { Id = 15, FriendlyName = "Eisiskes", Name = "Eišiškės" },
                new LocationEntity { Id = 16, FriendlyName = "Elektrenai", Name = "Elektrėnai" },
                new LocationEntity { Id = 17, FriendlyName = "Ezerelis", Name = "Ežerėlis" },
                new LocationEntity { Id = 18, FriendlyName = "Gargzdai", Name = "Gargždai" },
                new LocationEntity { Id = 19, FriendlyName = "Garliava", Name = "Garliava" },
                new LocationEntity { Id = 20, FriendlyName = "Gelgaudiskis", Name = "Gelgaudiškis" },
                new LocationEntity { Id = 21, FriendlyName = "Grigiskes", Name = "Grigiškės" },
                new LocationEntity { Id = 22, FriendlyName = "Ignalina", Name = "Ignalina" },
                new LocationEntity { Id = 23, FriendlyName = "Jieznas", Name = "Jieznas" },
                new LocationEntity { Id = 24, FriendlyName = "Jonava", Name = "Jonava" },
                new LocationEntity { Id = 25, FriendlyName = "Joniskeliai", Name = "Joniškėlis" },
                new LocationEntity { Id = 26, FriendlyName = "Joniskis", Name = "Joniškis" },
                new LocationEntity { Id = 27, FriendlyName = "Jurbarkas", Name = "Jurbarkas" },
                new LocationEntity { Id = 28, FriendlyName = "Kaisiadorys", Name = "Kaišiadorys" },
                new LocationEntity { Id = 29, FriendlyName = "Kalvarija", Name = "Kalvarija" },
                new LocationEntity { Id = 30, FriendlyName = "Kedainiai", Name = "Kėdainiai" },
                new LocationEntity { Id = 31, FriendlyName = "Kelme", Name = "Kelmė" },
                new LocationEntity { Id = 32, FriendlyName = "Kybartai", Name = "Kybartai" },
                new LocationEntity { Id = 33, FriendlyName = "Kretinga", Name = "Kretinga" },
                new LocationEntity { Id = 34, FriendlyName = "Kudirkos Naumiestis", Name = "Kudirkos Naumiestis" },
                new LocationEntity { Id = 35, FriendlyName = "Kupiskis", Name = "Kupiškis" },
                new LocationEntity { Id = 36, FriendlyName = "Kursenai", Name = "Kuršėnai" },
                new LocationEntity { Id = 37, FriendlyName = "Lazdijai", Name = "Lazdijai" },
                new LocationEntity { Id = 38, FriendlyName = "Lentvaris", Name = "Lentvaris" },
                new LocationEntity { Id = 39, FriendlyName = "Linkuva", Name = "Linkuva" },
                new LocationEntity { Id = 40, FriendlyName = "Marijampole", Name = "Marijampolė" },
                new LocationEntity { Id = 41, FriendlyName = "Mazeikiai", Name = "Mažeikiai" },
                new LocationEntity { Id = 42, FriendlyName = "Moletai", Name = "Molėtai" },
                new LocationEntity { Id = 43, FriendlyName = "Naujoji Akmene", Name = "Naujoji Akmenė" },
                new LocationEntity { Id = 44, FriendlyName = "Nemencine", Name = "Nemenčinė" },
                new LocationEntity { Id = 45, FriendlyName = "Neringa", Name = "Neringa" },
                new LocationEntity { Id = 46, FriendlyName = "Obeliai", Name = "Obeliai" },
                new LocationEntity { Id = 47, FriendlyName = "Pabrade", Name = "Pabradė" },
                new LocationEntity { Id = 48, FriendlyName = "Pagegiai", Name = "Pagėgiai" },
                new LocationEntity { Id = 49, FriendlyName = "Pakruojis", Name = "Pakruojis" },
                new LocationEntity { Id = 50, FriendlyName = "Palanga", Name = "Palanga" }
            };


            foreach (var entity in entities)
            {
                bool exists = await _context.Location
                    .AnyAsync(e => e.FriendlyName == entity.FriendlyName);

                if (!exists)
                {
                    _context.Location.Add(entity);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
