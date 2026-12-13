
using DonationHub.Application.Common.Localization;
using DonationHub.Application.Common.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace DonationHub.Api.Common.Errors;

public static class ResultExtensions
{
    public static IResult ToProblem(
        this Error error,
        HttpContext context)
    {
        var localizer = context.RequestServices
            .GetRequiredService<IStringLocalizer<SharedResource>>();

        var problem = ApiProblemDetails.Create(
            error,
            context,
            localizer);

        return Results.Problem(
            type: problem.Type,
            title: problem.Title,
            detail: problem.Detail,
            statusCode: problem.Status,
            instance: problem.Instance,
            extensions: problem.Extensions);
    }
}
