using Carpool.Domain.DomainObjects;
using Carpool.Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories
{
    public class CarFactory
    {
        public static Car Create(CarEntity entity)
        {
            return new Car(entity.Id, entity.Maker, entity.Model, entity.Year);
        }
    }
}
