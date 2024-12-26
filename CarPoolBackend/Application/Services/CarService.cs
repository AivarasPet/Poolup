using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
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

        public async Task<ServiceResult<Car>> SaveAsync(Car domainObject)
        {
            if (!domainObject.IsNew)
            {
                Car current = await _carRepository.GetByIdAsync(domainObject.Id);
                if (domainObject.UserId != current.UserId)
                {
                    return new ServiceResult<Car>()
                    {
                        Error = SystemErrorCodes.UserHasNoAccessToThisCar
                    };
                }
            }
            else
            {
                domainObject.UserId = _userTokenService.UserId;
            }

            var result = await _carRepository.SaveAsync(domainObject);

            return result;
        }

        public async Task<IEnumerable<Car>> SearchAsync(CarFilter predicate) =>
            await _carRepository.SearchAsync(predicate);
    }
}
