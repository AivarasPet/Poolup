using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ITripArchivalRepository
    {
        Task<Trip?> GetTripForArchivalCheckAsync(int tripId);
        Task<List<Trip>> GetTripsEligibleForArchivalAsync(DateTime cutoffTime);
        Task ArchiveTripsAsync(List<Trip> trips);
    }
}