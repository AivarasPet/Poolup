using Carpool.Domain.Enum;
using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class Car : BaseDomainObject<int>
    {
        public Car()
            : base() { }

        public Car(int id)
            : base(id) { }

        public required string LicenseNumber { get; set; }

        public required string Maker { get; set; }
        public string? Model { get; set; }
        public required int Year { get; set; }
        public CarColorEnum Color { get; set; }
        public required int UserId { get; set; }
    }
}
