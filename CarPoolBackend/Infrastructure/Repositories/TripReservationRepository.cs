using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using Carpool.Infrastructure.Entities;
using Carpool.Infrastructure.Factories;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.Repositories
{
    public class TripReservationRepository : ITripReservationRepository
    {
        private readonly CarPoolDbContext _dbContext;

        public TripReservationRepository(CarPoolDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TripReservation> GetByIdAsync(int id)
        {
            var entity = await _dbContext.TripReservation.AsNoTracking().FirstOrDefaultAsync(q => q.Id == id);

            if (entity == null)
            {
                throw new KeyNotFoundException($"No entity found with ID {id}");
            }

            return TripReservationFactory.Create(entity);
        }

        public async Task<TripReservation> SaveAsync(TripReservation domainObject)
        {
            TripReservationEntity entity = new TripReservationEntity
            {
                Id = domainObject.Id,
                ReservationDate = domainObject.ReservationDate,
                DestinationCity = domainObject.DestinationCity,
                OriginCity = domainObject.OriginCity,
                Status = domainObject.Status,
                DriverId = domainObject.DriverId,
                UserDestinationAddress = domainObject.UserDestinationAddress,
                UserDestinationLatitude = domainObject.UserDestinationLatitude,
                UserDestinationLongitude = domainObject.UserDestinationLongitude,
                UserOriginAddress = domainObject.UserOriginAddress,
                UserOriginLatitude = domainObject.UserOriginLatitude,
                UserOriginLongitude = domainObject.UserOriginLongitude,
                WillDropOffUser = domainObject.WillDropOffUser,
                WillPickUpUser = domainObject.WillPickUpUser,
                Seats = domainObject.Seats,
                UserId = domainObject.UserId,
                TripId = domainObject.TripId,
            };

            if (domainObject.IsNew)
            {
                _dbContext.TripReservation.Add(entity);
            }
            else
            {
                _dbContext.TripReservation.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();

            domainObject.UpdateIdAfterDbInsert(entity.Id);
            return domainObject;
        }

        public async Task<IEnumerable<TripReservation>> SearchAsync(
            TripReservationFilter predicate
        )
        {
            IQueryable<TripReservationEntity> queryable = _dbContext.TripReservation.Where(q =>
                (predicate.TripId == null || (predicate.TripId == q.TripId))
                && (predicate.UserId == null || predicate.UserId == q.UserId)
            );

            var results = await queryable
                .Select(entity => TripReservationFactory.Create(entity))
                .ToListAsync();

            return results;
        }
    }
}
