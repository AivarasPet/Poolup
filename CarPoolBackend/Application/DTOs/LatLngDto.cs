namespace Carpool.Application.DTOs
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
