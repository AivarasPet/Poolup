namespace CarPool.Api.DTOs
{
    public record VersionDto(string MinSupportedVersion, bool UpdateRequired);

}