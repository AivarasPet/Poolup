namespace CarPool.Api.DTOs.UserReview
{
    public class UserReviewSaveDto
    {
        public int UserId { get; set; }
        public string? Content { get; set; }
        public byte Stars { get; set; }
        public bool IsDriverReview { get; set; } // Alternatively - Passenger review
        public int TripId { get; set; }
    }
}
