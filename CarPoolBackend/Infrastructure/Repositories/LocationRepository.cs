using AutoMapper;
using AutoMapper.QueryableExtensions;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces.Repositories;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly CarPoolDbContext _dbContext;
        private readonly IMapper _mapper;

        public LocationRepository(CarPoolDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<List<LocationServiceDto>> GetList()
        {
            return await _dbContext.Location
                .ProjectTo<LocationServiceDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
    }
}
