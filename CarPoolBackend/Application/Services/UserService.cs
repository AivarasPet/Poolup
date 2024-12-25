using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<User>> SearchAsync(UserSearchPredicate predicate)
        {
            return await _userRepository.SearchAsync(predicate);
        }

        public async Task<User> SaveAsync(User domainObject)
        {
            if (domainObject.IsNew)
            {
                domainObject.Password = HashPassword(domainObject.Password);
            }
            return await _userRepository.SaveAsync(domainObject);
        }

        public async Task<(bool isValid, User user)> ValidateCredentialsAsync(
            string username,
            string password
        )
        {
            IEnumerable<User> users = await _userRepository.SearchAsync(
                new UserSearchPredicate() { Username = username }
            );

            var user = users.FirstOrDefault();

            bool isValid = user != null && VerifyPassword(password, user.Password);

            return (isValid, user);
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string inputPassword, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(inputPassword, hashedPassword);
        }

        public async Task<User> GetByIdAsync(int id)
            => await _userRepository.GetByIdAsync(id);
    }
}
