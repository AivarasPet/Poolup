namespace Carpool.Domain.Dto
{
    public class LatLngDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public override string ToString()
        {
            return $"{this.Latitude},{this.Longitude}";
        }
    }
}
