using System.ComponentModel.DataAnnotations;

namespace CarPool.Api.DTOs.UserReview
{
    public class UserReviewSaveDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "UserId must be a positive integer")]
        public int UserId { get; set; }
        
        [MaxLength(500, ErrorMessage = "Content cannot exceed 500 characters")]
        public string? Content { get; set; }
        
        [Required]
        [Range(1, 5, ErrorMessage = "Stars must be between 1 and 5")]
        public byte Stars { get; set; }
        
        [Required]
        public bool IsDriverReview { get; set; } // Alternatively - Passenger review
        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "TripId must be a positive integer")]
        public int TripId { get; set; }
    }
}
