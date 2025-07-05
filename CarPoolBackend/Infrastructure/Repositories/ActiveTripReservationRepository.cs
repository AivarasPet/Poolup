using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;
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

        public async Task<IEnumerable<TripReservation>> SearchAsync(TripReservationFilter predicate)
        {
            var query = _dbContext.ActiveTripReservation.AsQueryable();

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

        public async Task<TripReservationViewDto?> GetViewByIdAsync(int id)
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

            return TripReservationFactory.CreateView(entity.Trip, entity);
        }
    }
}