using AutoMapper;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;

namespace Carpool.Application.Services
{
    public class CarService(ICarRepository carRepository, IMapper mapper) : ICarService
    {
        private readonly ICarRepository _carRepository = carRepository;
        private readonly IMapper _mapper = mapper;

        public async Task<CarServiceDto> SaveAsync(SaveCarCommand command)
        {
            var car = _mapper.Map<Car>(command);
            var savedCar = await _carRepository.SaveAsync(car);
            return _mapper.Map<CarServiceDto>(savedCar);
        }

        public async Task<IEnumerable<Car>> SearchAsync(GetCarsQuery predicate) =>
            await _carRepository.SearchAsync(predicate);

        public async Task<Car?> GetByIdAsync(int id, int userId) =>
            await _carRepository.GetByIdAsync(id, userId);

        public async Task<Car?> UpdateAsync(int id, int userId, Car car) =>
            await _carRepository.UpdateAsync(id, userId, car);

        public async Task<bool> DeleteAsync(int id) => await _carRepository.DeleteAsync(id);

        public async Task<int> GetCountAsync(int userId) =>
            await _carRepository.GetCountAsync(userId);
    }
}
