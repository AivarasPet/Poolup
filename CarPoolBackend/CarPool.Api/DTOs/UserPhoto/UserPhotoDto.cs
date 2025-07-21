namespace CarPool.Api.DTOs.UserPhoto
{
    public class UserPhotoDto
    {
        public int UserId { get; set; }
        public required string PhotoUrl { get; set; }
    }
}
