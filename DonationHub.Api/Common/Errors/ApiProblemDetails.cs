
using DonationHub.Application.Common.Localization;
using DonationHub.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Diagnostics;

namespace DonationHub.Api.Common.Errors;

public static class ApiProblemDetails
{
    public static ProblemDetails Create(
        Error error,
        HttpContext context,
        IStringLocalizer<SharedResource> localizer)
    {
        var statusCode = error.StatusCode;

        var localizedMessage = localizer[error.Code];

        var message = localizedMessage.ResourceNotFound
            ? error.Message
            : localizedMessage.Value;

        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.io/{statusCode}",
            Title = message,
            Detail = message,
            Status = statusCode,
            Instance = context.Request.Path
        };

        problem.Extensions["code"] = error.Code;

        problem.Extensions["traceId"] =
            Activity.Current?.Id ?? context.TraceIdentifier;

        return problem;
    }
}
