namespace Carpool.Domain.SearchPredicates
{
    public class CarFilter
    {
        public int? Id { get; set; }
        public int? UserId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
