namespace DonationHub.Api.Common.Configurations
{
    public class RateLimitOptions
    {
        public const string SectionName = "RateLimit";

        public int GlobalPermitLimit { get; set; } = 100;

        public int AuthPermitLimit { get; set; } = 10;

        public int DonationsPermitLimit { get; set; } = 20;

        public int WindowInMinutes { get; set; } = 1;
    }
}
