using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum.Exceptions;
using Carpool.Domain.Exceptions;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Services
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;
        private readonly IUserTokenService _userTokenService;

        public CarService(ICarRepository carRepository, IUserTokenService userTokenService)
        {
            _carRepository = carRepository;
            _userTokenService = userTokenService;
        }

        public async Task<Car> SaveAsync(Car domainObject)
        {
            if (!domainObject.IsNew)
            {
                Car current = await _carRepository.GetByIdAsync(domainObject.Id);
                if (domainObject.UserId != current.UserId)
                {
                    throw new CarException(CarExceptionType.UserHasNoAccessToThisCar);
                }
            }
            else
            {
                domainObject.UserId = _userTokenService.UserId;
            }

            Car savedCar = await _carRepository.SaveAsync(domainObject);
            return savedCar;
        }

        public async Task<IEnumerable<Car>> SearchAsync(CarSearchPredicate predicate) =>
            await _carRepository.SearchAsync(predicate);
    }
}
