using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        public Task DeleteAsync(Guid id);

        public Task<User> GetByIdAsync(int id);

        public Task<User> SaveAsync(User domainObject);

        public Task<IEnumerable<User>> SearchAsync(UserSearchPredicate predicate);
    }
}
