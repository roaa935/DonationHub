using DonationHub.Application.Common.Results;

namespace DonationHub.Api.Common.Errors;

public static class ResultExtensions
{
    public static IResult ToProblem(
        this Error error,
        HttpContext context)
    {
        var problem = ApiProblemDetails.Create(error, context);

        return Results.Problem(
            type: problem.Type,
            title: problem.Title,
            statusCode: problem.Status,
            instance: problem.Instance,
            extensions: problem.Extensions);
    }
}