using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.Dto;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.Repositories
{
    public class LocationRepository(CarPoolDbContext dbContext) : ILocationRepository
    {
        private readonly CarPoolDbContext _dbContext = dbContext;

        public async Task<List<LocationDto>> GetList()
        {
            return await _dbContext.Location.Select(q => new LocationDto()
            {
                Id = q.Id,
                Name = q.Name,
                Coordinates = new CoordinatesDto
                {
                    Latitude = q.Latitude,
                    Longitude = q.Longitude
                }
            }).ToListAsync();
        }
    }
}
