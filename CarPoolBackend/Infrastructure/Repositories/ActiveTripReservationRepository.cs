using Carpool.Application.DTOs;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
using Carpool.Infrastructure.Factories;
using Infrastructure.BaseDbContexts;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ActiveTripReservationRepository : IActiveTripReservationRepository
    {
        private readonly CarPoolDbContext _dbContext;

        public ActiveTripReservationRepository(CarPoolDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TripReservation> SaveAsync(TripReservation domainObject)
        {
            ActiveTripReservationEntity? entity;

            if (domainObject.Id == 0)
            {
                // New reservation
                entity = new ActiveTripReservationEntity
                {
                    TripId = domainObject.TripId,
                    UserId = domainObject.UserId,
                    Seats = domainObject.Seats,
                    ReservationDate = domainObject.ReservationDate,
                    Status = domainObject.Status,
                    MessageId = domainObject.MessageId
                };

                _dbContext.ActiveTripReservation.Add(entity);
            }
            else
            {
                // Update existing reservation
                entity = await _dbContext.ActiveTripReservation.FirstAsync(r => r.Id == domainObject.Id);
                entity.Seats = domainObject.Seats;
                entity.Status = domainObject.Status;
                entity.MessageId = domainObject.MessageId;
                
                _dbContext.ActiveTripReservation.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();

            if (domainObject.Id == 0)
            {
                domainObject.UpdateIdAfterDbInsert(entity.Id);
            }

            return domainObject;
        }

        public async Task<TripReservation?> GetByIdAsync(int id)
        {
            var entity = await _dbContext.ActiveTripReservation
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entity == null)
                return null;

            return TripReservationFactory.CreateFromActive(entity);
        }

        public async Task<IEnumerable<TripReservation>> SearchAsync(GetTripReservationsQuery predicate)
        {
            var query = _dbContext.ActiveTripReservation.AsNoTracking().AsQueryable();

            if (predicate.TripId != null)
            {
                query = query.Where(r => r.TripId == predicate.TripId);
            }

            if (predicate.UserId != null)
            {
                query = query.Where(r => r.UserId == predicate.UserId);
            }

            var entities = await query.ToListAsync();

            return entities.Select(TripReservationFactory.CreateFromActive);
        }

        public async Task<TripReservationViewServiceDto?> GetViewByIdAsync(int id)
        {
            var entity = await _dbContext.ActiveTripReservation
                .Include(r => r.Trip)
                .ThenInclude(t => t.Driver)
                .ThenInclude(d => d!.Info)
                .Include(r => r.User)
                .ThenInclude(u => u!.Info)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entity == null)
                return null;

            return new TripReservationViewServiceDto
            {
                Id = entity.Id,
                TripId = entity.Trip.Id,
                DriverName = entity.Trip.Driver?.Info?.FirstName ?? "Unknown",
                Seats = entity.Seats
            };
        }

        public async Task<TripReservation?> GetMostRecentValidReservationForConversationAsync(int conversationId)
        {
            var twoHoursAgo = DateTime.UtcNow.AddHours(-2);
            
            var reservation = await _dbContext.ActiveTripReservation
                .Include(r => r.Trip)
                .Where(r => r.Status != ReservationStatus.Declined && r.Status != ReservationStatus.Revoked)
                .Where(r => r.Trip.DepartureDate > twoHoursAgo)
                .Where(r => _dbContext.ConversationParticipant
                    .Where(cp => cp.ConversationId == conversationId)
                    .Select(cp => cp.UserId)
                    .Contains(r.UserId) ||
                    _dbContext.ConversationParticipant
                    .Where(cp => cp.ConversationId == conversationId)
                    .Select(cp => cp.UserId)
                    .Contains(r.Trip.DriverId))
                .OrderByDescending(r => r.ReservationDate)
                .FirstOrDefaultAsync();

            return reservation == null ? null : TripReservationFactory.CreateFromActive(reservation);
        }

        public async Task<TripReservation?> GetMostRecentValidReservationForConversationAsync(int conversationId, int userId)
        {
            // Get conversation participants once
            var conversationUserIds = await _dbContext.ConversationParticipant
                .Where(cp => cp.ConversationId == conversationId)
                .Select(cp => cp.UserId)
                .ToListAsync();

            // Get the most recent valid reservation (Pending or Approved) for the conversation that involves the current user
            var reservation = await _dbContext.ActiveTripReservation
                .Include(r => r.Trip)
                .Where(r => r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved)
                .Where(r => conversationUserIds.Contains(r.UserId) || conversationUserIds.Contains(r.Trip.DriverId))
                .Where(r => r.UserId == userId || r.Trip.DriverId == userId)
                .OrderByDescending(r => r.ReservationDate)
                .FirstOrDefaultAsync();

            return reservation == null ? null : TripReservationFactory.CreateFromActive(reservation);
        }

        public async Task<IEnumerable<TripReservation>> ExpireReservationsByUserIdAsync(int userId)
        {
            // Load entities WITH tracking (default behavior when not using AsNoTracking)
            var entities = await _dbContext.ActiveTripReservation
                .Where(r => r.UserId == userId && r.Status != ReservationStatus.Expired)
                .ToListAsync();

            if (!entities.Any())
                return Enumerable.Empty<TripReservation>();

            // Create domain objects from current state BEFORE expiring
            var domainObjects = entities.Select(TripReservationFactory.CreateFromActive).ToList();

            // Update entity status (entities are tracked by EF)
            foreach (var entity in entities)
            {
                entity.Status = ReservationStatus.Expired;
                _dbContext.Entry(entity).State = EntityState.Modified;
            }

            // Save changes to database
            await _dbContext.SaveChangesAsync();
            return domainObjects;
        }

        public async Task<IEnumerable<TripReservation>> ExpireReservationsByTripIdAsync(int tripId)
        {
            // Load entities WITH tracking (default behavior when not using AsNoTracking)
            var entities = await _dbContext.ActiveTripReservation
                .Where(r => r.TripId == tripId && r.Status != ReservationStatus.Expired)
                .ToListAsync();

            if (!entities.Any())
                return Enumerable.Empty<TripReservation>();

            // Create domain objects from current state BEFORE expiring
            var domainObjects = entities.Select(TripReservationFactory.CreateFromActive).ToList();

            // Update entity status (entities are tracked by EF)
            foreach (var entity in entities)
            {
                entity.Status = ReservationStatus.Expired;
                _dbContext.Entry(entity).State = EntityState.Modified;
            }

            // Save changes to database
            await _dbContext.SaveChangesAsync();
            return domainObjects;
        }

    }
}