using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum.Exceptions;
using Carpool.Domain.Exceptions;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Services
{
    public class CarService(ICarRepository carRepository) : ICarService
    {
        private readonly ICarRepository _carRepository = carRepository;

        public async Task<Car> SaveAsync(Car domainObject) =>
            await _carRepository.SaveAsync(domainObject);

        public async Task<IEnumerable<Car>> SearchAsync(CarSearchPredicate predicate) =>
            await _carRepository.SearchAsync(predicate);

        public async Task<Car?> GetByIdAsync(int id, int userId) =>
            await _carRepository.GetByIdAsync(id, userId);

        public async Task<bool> DeleteAsync(int id) => await _carRepository.DeleteAsync(id);

        public async Task<int> GetCountAsync(int userId) =>
            await _carRepository.GetCountAsync(userId);
    }
}
