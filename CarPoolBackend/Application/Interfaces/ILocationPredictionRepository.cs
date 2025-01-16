using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces
{
    public interface ILocationPredictionRepository
    {
        public Task<List<LocationPrediction>> GetAll();
        public Task DeleteOldLocationPredictions(DateTime cutOffDate);
        public Task UpdateOrInsertLocationPredictions(IEnumerable<LocationPrediction> locationPredictions);
    }
}
