namespace InquiryAPI.Configuration
{
    public class AppConfiguration
    {
        public required string ConnectionString { get; set; }
        public required string JwtSecretKey { get; set; }
        public int StatusSetterWorkerDelayInMs { get; set; }
        public int StatusChangeDelayInS { get; set; }
    }
}
