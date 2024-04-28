using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Services
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;

        public CarService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<Car> SaveAsync(Car domainObject) =>
            await _carRepository.SaveAsync(domainObject);
        
        public async Task<IEnumerable<Car>> SearchAsync(CarSearchPredicate predicate) =>
            await _carRepository.SearchAsync(predicate);
    }
}
