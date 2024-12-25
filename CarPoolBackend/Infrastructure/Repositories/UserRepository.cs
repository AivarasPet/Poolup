using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using Infrastructure.BaseDbContexts;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly CarPoolDbContext _dbContext;

        public UserRepository(CarPoolDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _dbContext.User.FindAsync(id);
            if (entity != null)
            {
                _dbContext.User.Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<User> GetByIdAsync(int id)
        {
            IEnumerable<User> users = await SearchAsync(new UserSearchPredicate() { Id = id });
            return users.First();
        }



        public async Task<User> SaveAsync(User domainObject)
        {
            UserEntity entity = new UserEntity
            {
                Id = domainObject.Id,
                Username = domainObject.Username,
                Password = domainObject.Password,
            };

            if (domainObject.IsNew)
            {
                _dbContext.User.Add(entity);
            }
            else
            {
                _dbContext.User.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();

            domainObject.UpdateIdAfterDbInsert(entity.Id);
            return domainObject;
        }

        public async Task<IEnumerable<User>> SearchAsync(UserSearchPredicate predicate)
        {
            IQueryable<UserEntity> queryable = _dbContext.User.Where(q =>
                (predicate.Id == null || predicate.Id == q.Id)
                && (predicate.Username == null || predicate.Username == q.Username)
                && (predicate.Password == null || predicate.Password == q.Password)
            );

            return await queryable
                .Select(entity => new User(entity.Id)
                {
                    Username = entity.Username,
                    Password = entity.Password,
                })
                .ToListAsync();
        }
    }
}
