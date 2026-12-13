using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace DonationHub.Api.Common.Configurations
{
    public static class RateLimitingConfiguration
    {
        public static IServiceCollection AddDonationHubRateLimiting(
        this IServiceCollection services,
        RateLimitOptions settings)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode =
                    StatusCodes.Status429TooManyRequests;

                // Global policy
                options.GlobalLimiter =
                    PartitionedRateLimiter.Create<HttpContext, string>(
                        httpContext =>
                        {
                            var ip = httpContext.Connection.RemoteIpAddress?
                                .ToString() ?? "unknown";

                            return RateLimitPartition.GetFixedWindowLimiter(ip,_ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = settings.GlobalPermitLimit,
                                Window = TimeSpan.FromMinutes(
                                    settings.WindowInMinutes),
                                QueueLimit = 0,
                                AutoReplenishment = true
                            });
                        });
                // Auth policy
                options.AddPolicy("auth", httpContext =>
                {
                    var ip = httpContext.Connection.RemoteIpAddress?
                        .ToString() ?? "unknown";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        ip,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = settings.AuthPermitLimit,
                            Window = TimeSpan.FromMinutes(
                                settings.WindowInMinutes),
                            QueueLimit = 0,
                            AutoReplenishment = true
                        });
                });

                // Donations policy
                options.AddPolicy("donations", httpContext =>
                {
                    var userId = httpContext.User.FindFirstValue(
                        ClaimTypes.NameIdentifier);

                    var partitionKey = userId ??
                        $"ip:{httpContext.Connection.RemoteIpAddress}";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = settings.DonationsPermitLimit,
                            Window = TimeSpan.FromMinutes(
                                settings.WindowInMinutes),
                            QueueLimit = 0,
                            AutoReplenishment = true
                        });
                });

                // Rejection response
                options.OnRejected = async (context, cancellationToken) =>
                {
                    var response = context.HttpContext.Response;

                    response.StatusCode =
                        StatusCodes.Status429TooManyRequests;

                    var retryAfterSeconds = 60;

                    if (context.Lease.TryGetMetadata(
                        MetadataName.RetryAfter,
                        out var retryAfter))
                    {
                        retryAfterSeconds = (int)Math.Ceiling(
                            retryAfter.TotalSeconds);
                    }

                    response.Headers.RetryAfter =
                        retryAfterSeconds.ToString();

                    var problemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Too Many Requests",
                        Detail = "You have exceeded the allowed request limit."
                    };

                    problemDetails.Extensions["code"] =
                        "Common.RateLimited";

                    await response.WriteAsJsonAsync(
                        problemDetails,
                        cancellationToken);
                };
            });

            return services;
        }
    }
}
