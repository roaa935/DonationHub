using System.Diagnostics;
using DonationHub.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Common.Errors;

public static class ApiProblemDetails
{
    public static ProblemDetails Create(
        Error error,
        HttpContext context)
    {
        var statusCode = error.StatusCode;

        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.io/{statusCode}",
            Title = error.Message,
            Status = statusCode,
            Instance = context.Request.Path
        };

        problem.Extensions["code"] = error.Code;

        problem.Extensions["traceId"] =
            Activity.Current?.Id ?? context.TraceIdentifier;

        return problem;
    }
}