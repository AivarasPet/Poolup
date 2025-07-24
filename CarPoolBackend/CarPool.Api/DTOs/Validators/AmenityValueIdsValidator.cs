using System.ComponentModel.DataAnnotations;

namespace CarPool.Api.DTOs.Validators
{
    /// <summary>
    /// Custom validation attribute for amenity value IDs to ensure they are positive integers
    /// and within reasonable bounds for future extensibility
    /// </summary>
    public class AmenityValueIdsValidator : ValidationAttribute
    {
        private const int MaxAmenityValueId = 10000; // Future-proof upper bound
        
        public override bool IsValid(object? value)
        {
            if (value is not List<int> amenityValueIds)
            {
                return false;
            }

            // Check for empty list (handled by MinLength attribute)
            if (!amenityValueIds.Any())
            {
                return true; // Let MinLength handle this
            }

            // Validate each ID is non-negative and within bounds
            foreach (var id in amenityValueIds)
            {
                if (id < 0 || id > MaxAmenityValueId)
                {
                    ErrorMessage = $"Amenity value ID {id} is invalid. Must be between 0 and {MaxAmenityValueId}.";
                    return false;
                }
            }

            // Check for duplicates (user shouldn't send same value twice)
            if (amenityValueIds.Count != amenityValueIds.Distinct().Count())
            {
                ErrorMessage = "Duplicate amenity value IDs are not allowed.";
                return false;
            }

            return true;
        }
    }
}