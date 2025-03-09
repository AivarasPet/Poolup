using System;
using System.ComponentModel.DataAnnotations;

namespace CarPool.Api.DTOs.Validators
{
    public static class BirthDateValidator
    {
        public static ValidationResult? ValidateBirthDate(DateTime birthDate, ValidationContext _)
        {
            var today = DateTime.UtcNow.Date;
            var minDate = today.AddYears(-14);

            if (birthDate > minDate)
            {
                return new ValidationResult($"User must be at least 14 years old.");
            }

            return ValidationResult.Success;
        }
    }
}
