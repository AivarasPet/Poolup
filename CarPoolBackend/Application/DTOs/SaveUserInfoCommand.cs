using System.ComponentModel.DataAnnotations;

namespace Carpool.Application.DTOs
{
    public class SaveUserInfoCommand
    {
        public int UserId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? ProfileUrl { get; set; }

        [Required]
        public DateTime BirthDate { get; set; }

        public bool? ProfileUrlOverrideOnLogin { get; set; }
    }
}