using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Infrastructure.Factories;
using Infrastructure.BaseDbContexts;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TripArchivalRepository : ITripArchivalRepository
    {
        private readonly CarPoolDbContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;

        public TripArchivalRepository(CarPoolDbContext dbContext, IUnitOfWork unitOfWork)
        {
            _dbContext = dbContext;
            _unitOfWork = unitOfWork;
        }

        public async Task<Trip?> GetTripForArchivalCheckAsync(int tripId)
        {
            var activeTrip = await _dbContext.ActiveTrip
                .Where(t => t.Id == tripId)
                .FirstOrDefaultAsync();

            if (activeTrip == null)
                return null;

            // Convert to domain object for business logic
            return new Trip(activeTrip.Id, activeTrip.CreationDate, new List<TripAmenity>(), new List<TripLocation>())
            {
                DepartureDate = activeTrip.DepartureDate,
                Status = activeTrip.Status,
                DriverId = activeTrip.DriverId
            };
        }

        public async Task<List<Trip>> GetTripsEligibleForArchivalAsync(DateTime cutoffTime)
        {
            var activeTrips = await _dbContext.ActiveTrip
                .Include(t => t.TripLocations)
                    .ThenInclude(tl => tl.Location)
                .Include(t => t.TripAmenities)
                    .ThenInclude(ta => ta.AmenityValue)
                        .ThenInclude(av => av.Amenity)
                .Where(t => 
                    t.Status == TripStatus.Completed || 
                    t.Status == TripStatus.Cancelled ||
                    t.DepartureDate < cutoffTime)
                .ToListAsync();

            return activeTrips.Select(t => ActiveTripFactory.Create(t)).ToList();
        }

        public async Task ArchiveTripsAsync(List<Trip> trips)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                foreach (var trip in trips)
                {
                    await ArchiveSingleTripAsync(trip);
                }

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        private async Task ArchiveSingleTripAsync(Trip trip)
        {
            // Get the active trip with all related data
            var activeTrip = await _dbContext.ActiveTrip
                .Include(t => t.TripLocations)
                .Include(t => t.TripAmenities)
                .Include(t => t.Reservations)
                .FirstAsync(t => t.Id == trip.Id);

            // Create archived trip
            var archivedTrip = new ArchivedTripEntity
            {
                Id = activeTrip.Id,
                DriverId = activeTrip.DriverId,
                CreationDate = activeTrip.CreationDate,
                DepartureDate = activeTrip.DepartureDate,
                Price = activeTrip.Price,
                CarId = activeTrip.CarId,
                TotalSeats = activeTrip.TotalSeats,
                TakenSeats = activeTrip.TakenSeats,
                Description = activeTrip.Description,
                Status = activeTrip.Status,
                ArchivedDate = DateTime.UtcNow
            };

            // Archive trip locations
            var archivedLocations = activeTrip.TripLocations.Select(tl => new ArchivedTripLocationEntity
            {
                TripId = tl.TripId,
                LocationId = tl.LocationId,
                Priority = tl.Priority
            }).ToList();

            // Archive trip amenities
            var archivedAmenities = activeTrip.TripAmenities.Select(ta => new ArchivedTripAmenityEntity
            {
                TripId = ta.TripId,
                AmenityValueId = ta.AmenityValueId
            }).ToList();

            // Archive reservations
            var archivedReservations = activeTrip.Reservations?.Select(r => new ArchivedTripReservationEntity
            {
                Id = r.Id,
                TripId = r.TripId,
                UserId = r.UserId,
                Seats = r.Seats,
                ReservationDate = r.ReservationDate,
                Status = r.Status,
                MessageId = r.MessageId
            }).ToList() ?? new List<ArchivedTripReservationEntity>();

            // Add to archived tables
            _dbContext.ArchivedTrip.Add(archivedTrip);
            _dbContext.ArchivedTripLocation.AddRange(archivedLocations);
            _dbContext.ArchivedTripAmenity.AddRange(archivedAmenities);
            _dbContext.ArchivedTripReservation.AddRange(archivedReservations);

            // Remove from active tables
            _dbContext.ActiveTripLocation.RemoveRange(
                _dbContext.ActiveTripLocation.Where(tl => tl.TripId == activeTrip.Id));
            _dbContext.ActiveTripAmenity.RemoveRange(
                _dbContext.ActiveTripAmenity.Where(ta => ta.TripId == activeTrip.Id));
            _dbContext.ActiveTripReservation.RemoveRange(
                _dbContext.ActiveTripReservation.Where(r => r.TripId == activeTrip.Id));
            _dbContext.ActiveTrip.Remove(activeTrip);

            await _dbContext.SaveChangesAsync();
        }
    }
}