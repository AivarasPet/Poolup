namespace Carpool.Domain.DomainObjects
{
    public class UserPhoto
    {
        public int UserId { get; set; }

        public required byte[] Photo { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    }
}
