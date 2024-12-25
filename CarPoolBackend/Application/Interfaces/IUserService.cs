using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces
{
    public interface IUserService
    {
        public Task<(bool isValid, User user)> ValidateCredentialsAsync(
            string username,
            string password
        );
        public Task<IEnumerable<User>> SearchAsync(UserSearchPredicate predicate);
        public Task<User> SaveAsync(User domainObject);
        public Task<User> GetByIdAsync(int id);
    }
}
