namespace Carpool.Domain.DomainObjects
{
    public class UserInfo
    {
        private DateTime _birthDate;
        public int UserId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? ProfileUrl { get; set; }
        public required DateTime BirthDate
        {
            get { return _birthDate; }
            set {
                _birthDate = DateTime.SpecifyKind(value, DateTimeKind.Utc);
            }
        }
        public bool UserConfirmedInfo { get; set; } = false;
        public bool ProfileUrlOverrideOnLogin { get; set; } = true;
    }
}
