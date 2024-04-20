using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class Trip : BaseDomainObject<int>
    {
        public Trip(string? data, int userId) : base()
        {
            CreationDate = DateTimeOffset.UtcNow;
            Description = data;
            UserId = userId;
        }

        public Trip(int id, DateTimeOffset creationDate, string? data, int userId) : base(id)
        {
            CreationDate = creationDate;
            Description = data;
            UserId = userId;
        }

        public string? Description { get; set; }
        public DateTimeOffset CreationDate { get; set; }
        public int UserId { get; private set; }
    }
}
