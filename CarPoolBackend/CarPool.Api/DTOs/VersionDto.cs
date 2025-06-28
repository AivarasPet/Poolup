namespace CarPool.Api.DTOs
{
    public class VersionDto
    {
        public string MinSupportedVersion { get; set; }
        public string CurrentVersion { get; set; }
        public bool UpdateRequired { get; set; }
    }
}