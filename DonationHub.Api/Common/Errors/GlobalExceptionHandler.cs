
using System.Diagnostics;
using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace DonationHub.Api.Common.Errors;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IStringLocalizer<SharedResource> localizer)
    {
        _logger = logger;
        _localizer = localizer;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId =
            Activity.Current?.Id ?? httpContext.TraceIdentifier;

        if (exception is ValidationException validationException)
        {
            _logger.LogInformation(
                "Validation failed. TraceId: {TraceId}",
                traceId);

            var errors = validationException.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(error => error.ErrorMessage)
                        .Distinct()
                        .ToArray());

            var problem = new ValidationProblemDetails(errors)
            {
                Type = "https://httpstatuses.io/400",
                Title = _localizer["Validation.Failed"].Value,
                Detail = _localizer["Validation.Failed"].Value,
                Status = StatusCodes.Status400BadRequest,
                Instance = httpContext.Request.Path
            };

            problem.Extensions["code"] = "Validation.Failed";
            problem.Extensions["traceId"] = traceId;

            httpContext.Response.StatusCode =
                StatusCodes.Status400BadRequest;

            httpContext.Response.ContentType =
                "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(
                problem,
                cancellationToken);

            return true;
        }

        _logger.LogError(
            exception,
            "An unhandled exception occurred. TraceId: {TraceId}",
            traceId);

        var unexpectedProblem = new ProblemDetails
        {
            Type = "https://httpstatuses.io/500",
            Title = _localizer["Common.InternalServerError"].Value,
            Detail = _localizer["Common.UnexpectedError"].Value,
            Status = StatusCodes.Status500InternalServerError,
            Instance = httpContext.Request.Path
        };

        unexpectedProblem.Extensions["code"] =
            "System.InternalServerError";

        unexpectedProblem.Extensions["traceId"] = traceId;

        httpContext.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        httpContext.Response.ContentType =
            "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(
            unexpectedProblem,
            cancellationToken);

        return true;
    }
}
