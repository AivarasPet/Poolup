using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Repositories
{
    public class LocationPredictionRepository : ILocationPredictionRepository
    {
        private readonly CarPoolDbContext _context;
        private readonly ILogger<LocationPredictionRepository> _logger;

        public LocationPredictionRepository(CarPoolDbContext context, ILogger<LocationPredictionRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<LocationPrediction>> GetAll()
        {
            return await _context.LocationPrediction.ToListAsync();
        }

        public async Task DeleteOldLocationPredictions(DateTime cutOffDate)
        {
            await _context.LocationPrediction
                   .Where(p => p.LastUpdate < cutOffDate)
                   .ExecuteDeleteAsync();
        }

        public async Task UpdateOrInsertLocationPredictions(IEnumerable<LocationPrediction> locationPredictions)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var predictionKeys = locationPredictions.Select(p => p.Key).ToList();

                var predictionsToUpdate = await _context.LocationPrediction
                    .Where(p => predictionKeys.Contains(p.Key))
                    .ToListAsync();

                foreach (var prediction in predictionsToUpdate)
                {
                    var matchingPrediction = locationPredictions.FirstOrDefault(lp => lp.Key == prediction.Key);
                    if (matchingPrediction != null)
                    {
                        prediction.Prediction = matchingPrediction.Prediction;
                        prediction.LastUpdate = DateTime.UtcNow;
                    }
                }

                var existingKeys = await _context.LocationPrediction
                    .Where(p => predictionKeys.Contains(p.Key))
                    .Select(p => p.Key)
                    .ToListAsync();

                var newPredictions = locationPredictions
                    .Where(lp => !existingKeys.Contains(lp.Key))
                    .GroupBy(lp => lp.Key)  // Group by Key to ensure uniqueness
                    .Select(g => g.First()) // Take the first occurrence for each Key
                    .ToList();


                if (newPredictions.Any())
                {
                    await _context.LocationPrediction.AddRangeAsync(newPredictions);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error occurred while updating location predictions");
                throw;
            }
        }
    }
}
