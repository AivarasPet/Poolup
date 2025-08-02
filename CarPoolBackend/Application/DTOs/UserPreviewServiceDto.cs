namespace Carpool.Application.DTOs
{
    public class UserPreviewServiceDto
    {
        public UserPreviewServiceDto(int id, UserInfoServiceDto info, UserRatingServiceDto rating)
        {
            Id = id;
            Info = info;
            Rating = rating;
        }

        public int Id { get; set; }
        public UserInfoServiceDto Info { get; set; }
        public UserRatingServiceDto Rating { get; set; }
    }
}