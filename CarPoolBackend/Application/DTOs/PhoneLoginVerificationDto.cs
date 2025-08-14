namespace Carpool.Application.DTOs
{
    public class PhoneLoginVerificationDto
    {
        public required string Code { get; set; }
        public required string PhoneNumber { get; set; }
    }
}
