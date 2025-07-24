using System.ComponentModel.DataAnnotations;

namespace CarPool.Api.DTOs.Validators
{
    /// <summary>
    /// Custom validation attribute for location IDs to ensure they are non-negative integers
    /// and within reasonable bounds for future extensibility
    /// </summary>
    public class LocationIdsValidator : ValidationAttribute
    {
        private const int MaxLocationId = 10000; // Future-proof upper bound
        
        public override bool IsValid(object? value)
        {
            if (value is not List<int> locationIds)
            {
                return false;
            }

            // Check for empty list (handled by MinLength attribute)
            if (!locationIds.Any())
            {
                return true; // Let MinLength handle this
            }

            // Validate each ID is non-negative and within bounds
            foreach (var id in locationIds)
            {
                if (id < 0 || id > MaxLocationId)
                {
                    ErrorMessage = $"Location ID {id} is invalid. Must be between 0 and {MaxLocationId}.";
                    return false;
                }
            }

            // Check for duplicates (user shouldn't send same location twice)
            if (locationIds.Count != locationIds.Distinct().Count())
            {
                ErrorMessage = "Duplicate location IDs are not allowed.";
                return false;
            }

            return true;
        }
    }
}