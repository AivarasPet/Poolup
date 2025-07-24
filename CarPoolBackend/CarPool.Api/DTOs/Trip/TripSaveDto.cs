using System.ComponentModel.DataAnnotations;
using Carpool.Domain.Enum;
using CarPool.Api.DTOs.Validators;

namespace CarPool.Api.DTOs.Trip
{
    public class TripSaveDto
    {
        public int Id { get; set; }
        
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }
        
        public DateTime DepartureDate { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative.")]
        public double Price { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "CarId must be greater than 0.")]
        public int CarId { get; set; }
        
        [Range(1, 7, ErrorMessage = "Total seats must be between 1 and 7.")]
        public int TotalSeats { get; set; }
        
        [Required(ErrorMessage = "Amenity values list is required.")]
        [MinLength(1, ErrorMessage = "At least one amenity value must be specified.")]
        [AmenityValueIdsValidator]
        public required List<int> AmenityValueIds { get; set; }
        
        [Required(ErrorMessage = "Locations list is required.")]
        [MinLength(2, ErrorMessage = "At least two locations (origin and destination) must be specified.")]
        [LocationIdsValidator]
        public required List<int> Locations { get; set; }
    }
}
