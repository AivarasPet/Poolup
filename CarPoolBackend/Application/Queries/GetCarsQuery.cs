namespace Carpool.Application.Queries
{
    public class GetCarsQuery
    {
        public int? UserId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}