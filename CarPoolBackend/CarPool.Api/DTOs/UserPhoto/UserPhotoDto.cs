namespace CarPool.Api.DTOs.UserPhoto
{
    public class UserPhotoDto
    {
        public int UserId { get; set; }
        public required byte[] UserPhoto { get; set; }
    }
}
