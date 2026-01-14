using System.ComponentModel.DataAnnotations;

namespace CardApp.Endpoints.Filters;

public class ValidateModelFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext ctx,
        EndpointFilterDelegate next)
    {
        var model = ctx.Arguments.OfType<T>().FirstOrDefault();
        if (model is null)
            return await next(ctx);

        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, true);

        if (results.Count > 0)
        {
            return Results.BadRequest(new
            {
                errors = results.Select(r => r.ErrorMessage)
            });
        }

        return await next(ctx);
    }
}
