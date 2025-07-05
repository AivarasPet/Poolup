using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Microsoft.Extensions.Logging;

namespace Carpool.Application.Services
{
    public interface ITripArchivalService
    {
        Task ArchiveEligibleTripsAsync();
        Task<bool> IsTripEligibleForArchivalAsync(int tripId);
        bool ShouldTripBeArchived(DateTime departureDate, TripStatus status, TimeSpan? gracePeriod = null);
    }

    public class TripArchivalService : ITripArchivalService
    {
        private readonly ITripArchivalRepository _tripArchivalRepository;
        private readonly ILogger<TripArchivalService> _logger;
        
        // Default 2-hour grace period for active trips (configurable via options)
        private readonly TimeSpan _defaultGracePeriod = TimeSpan.FromHours(2);

        public TripArchivalService(
            ITripArchivalRepository tripArchivalRepository,
            ILogger<TripArchivalService> logger)
        {
            _tripArchivalRepository = tripArchivalRepository;
            _logger = logger;
        }

        public bool ShouldTripBeArchived(DateTime departureDate, TripStatus status, TimeSpan? gracePeriod = null)
        {
            var effectiveGracePeriod = gracePeriod ?? _defaultGracePeriod;
            
            // Archive if trip is completed or cancelled
            if (status == TripStatus.Completed || status == TripStatus.Cancelled)
            {
                return true;
            }

            // Archive if departure time + grace period has passed
            var archiveThreshold = departureDate.Add(effectiveGracePeriod);
            return DateTime.UtcNow > archiveThreshold;
        }

        public async Task<bool> IsTripEligibleForArchivalAsync(int tripId)
        {
            var trip = await _tripArchivalRepository.GetTripForArchivalCheckAsync(tripId);
            if (trip == null)
                return false;

            return ShouldTripBeArchived(trip.DepartureDate, trip.Status);
        }

        public async Task ArchiveEligibleTripsAsync()
        {
            var cutoffTime = DateTime.UtcNow.Subtract(_defaultGracePeriod);
            
            var tripsToArchive = await _tripArchivalRepository.GetTripsEligibleForArchivalAsync(cutoffTime);
            
            if (!tripsToArchive.Any())
            {
                _logger.LogInformation("No trips found for archival");
                return;
            }

            _logger.LogInformation($"Archiving {tripsToArchive.Count} trips");

            try
            {
                await _tripArchivalRepository.ArchiveTripsAsync(tripsToArchive);
                _logger.LogInformation($"Successfully archived {tripsToArchive.Count} trips");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to archive trips");
                throw;
            }
        }
    }
}