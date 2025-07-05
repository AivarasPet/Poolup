namespace CarPool.Api.Options
{
    public class TripArchivalOptions
    {
        public const string SectionName = "TripArchival";

        /// <summary>
        /// Interval in minutes between archival runs
        /// Default: 60 minutes (1 hour)
        /// </summary>
        public int IntervalMinutes { get; set; } = 60;

        /// <summary>
        /// Whether the archival service is enabled
        /// Default: true
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Grace period in hours after departure before archiving
        /// Default: 2 hours
        /// </summary>
        public int GracePeriodHours { get; set; } = 2;

        /// <summary>
        /// Maximum number of trips to archive in a single batch
        /// Default: 100
        /// </summary>
        public int BatchSize { get; set; } = 100;

        /// <summary>
        /// Whether to run archival immediately on startup
        /// Default: false
        /// </summary>
        public bool RunOnStartup { get; set; } = false;
    }
}