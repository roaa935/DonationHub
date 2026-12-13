using Microsoft.Extensions.Options;

namespace DonationHub.Api.Common.Configurations;

public static class CorsConfiguration
{
    public const string PolicyName = "Frontend";

    public static IServiceCollection AddDonationHubCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var corsOptions = configuration
            .GetSection(CorsOptions.SectionName)
            .Get<CorsOptions>() ?? new CorsOptions();

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                policy
                    .WithOrigins(corsOptions.AllowedOrigins)
                    .WithMethods(
                        "GET",
                        "POST",
                        "PUT",
                        "PATCH",
                        "DELETE")
                    .WithHeaders(
                        "Authorization",
                        "Content-Type",
                        "Accept");
            });
        });

        return services;
    }
}