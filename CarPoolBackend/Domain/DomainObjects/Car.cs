using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class Car : BaseDomainObject<int>
    {
        public Car(string maker, string model, int year)
            : base()
        {
            Maker = maker;
            Model = model;
            Year = year;
        }

        public Car(int id, string maker, string model, int year)
            : base(id)
        {
            Maker = maker;
            Model = model;
            Year = year;
        }

        public string Maker { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int UserId { get; set; }
    }
}
