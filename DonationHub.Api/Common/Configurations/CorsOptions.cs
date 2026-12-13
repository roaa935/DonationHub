namespace DonationHub.Api.Common.Configurations
{
    public class CorsOptions
    {
        public const string SectionName = "Cors";

        public string[] AllowedOrigins { get; set; } = [];
    }
}
