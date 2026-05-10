using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Endpoints;

public static class EndpointValidationExtensions
{
    public static RouteHandlerBuilder Validate<T>(this RouteHandlerBuilder builder, int argumentIndex = 0)
    {
        return builder.AddEndpointFilter(async (context, next) =>
        {
            if (argumentIndex < 0 || argumentIndex >= context.Arguments.Count)
            {
                return Results.Problem(
                    detail: $"Validation misconfiguration: argument index {argumentIndex} is out of range for endpoint arguments.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            if (context.Arguments[argumentIndex] is not T model)
            {
                return Results.Problem(
                    detail: $"Validation misconfiguration: argument at index {argumentIndex} is not of type {typeof(T).Name}.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            var validationResults = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                model!,
                new ValidationContext(model!),
                validationResults,
                validateAllProperties: true);

            if (isValid)
            {
                return await next(context);
            }

            var errors = validationResults
                .SelectMany(result => result.MemberNames.Select(memberName => new
                {
                    MemberName = string.IsNullOrWhiteSpace(memberName) ? "Request" : memberName,
                    result.ErrorMessage
                }))
                .GroupBy(x => x.MemberName)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(x => x.ErrorMessage ?? "The field is invalid.")
                        .ToArray());

            return Results.ValidationProblem(errors);
        });
    }
}
