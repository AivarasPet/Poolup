using System.ComponentModel.DataAnnotations;
using CarPool.Api.DTOs.Validators;

namespace CarPool.Api.DTOs.User
{
    public class UserInfoSaveDto
    {
        [Required]
        [MaxLength(100)]
        public required string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public required string LastName { get; set; }
        public string? ProfileUrl { get; set; }

        [Required]
        [CustomValidation(typeof(BirthDateValidator), nameof(BirthDateValidator.ValidateBirthDate))]
        public required DateTime BirthDate { get; set; }
    }
}
