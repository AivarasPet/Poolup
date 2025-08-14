using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IActiveTripRepository
    {
        Task<Trip?> GetByIdAsync(int id);
        Task<TripViewDto?> GetViewByIdAsync(int id);
        Task<Trip> SaveAsync(Trip domainObject);
        Task<PagedListDto<TripListItemDto>> SearchAsync(SearchTripsQuery tripFilter);
        Task<List<Amenity>> GetAmenities();
        Task DeleteAsync(int id, int userId);
        Task<List<UserTripDto>> GetUserUpcomingTripsAsync(int userId);
        Task<MyUpcomingTripsDto> GetMyUpcomingTripsAsync(int userId);
    }
}