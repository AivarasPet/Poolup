namespace Carpool.Infrastructure.Options
{
    public class GoogleMapsOptions
    {
        public required string ApiKey { get; set; }
        public static string LocationPredictionsCacheKey = "loc_preds:";
    }
}
