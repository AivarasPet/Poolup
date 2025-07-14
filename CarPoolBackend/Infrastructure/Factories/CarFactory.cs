using Carpool.Domain.DomainObjects;
using Carpool.Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories
{
    public class CarFactory
    {
        public static Car Create(CarEntity entity)
        {
            return new Car(entity.Id)
            {
                LicenseNumber = entity.LicenseNumber,
                Maker = entity.Maker,
                Model = entity.Model,
                Year = entity.Year,
                Color = entity.Color,
                UserId = entity.UserId,
            };
        }
    }
}
