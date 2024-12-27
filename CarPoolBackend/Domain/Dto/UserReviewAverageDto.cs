namespace Carpool.Domain.Dto
{
    public class UserReviewAverageDto
    {
        public double DriverRating { get; set; }
        public int DriverRatingCount { get; set; }  
        public double PassengerRating { get; set; }  
        public int PassengerRatingCount { get; set; }  
    }
}
