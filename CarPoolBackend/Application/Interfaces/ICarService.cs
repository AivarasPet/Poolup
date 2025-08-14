using Carpool.Application.DTOs;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces
{
    public interface ICarService
    {
        public Task<IEnumerable<Car>> SearchAsync(GetCarsQuery predicate);

        public Task<CarServiceDto> SaveAsync(SaveCarCommand command);

        public Task<Car?> GetByIdAsync(int id, int userId);

        public Task<Car?> UpdateAsync(int id, int userId, Car car);

        public Task<bool> DeleteAsync(int id);

        public Task<int> GetCountAsync(int userId);
    }
}
