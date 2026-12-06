using System.Reflection;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Auth.Api.Filters;

public sealed class FluentValidationFilter(IServiceProvider services) : IAsyncActionFilter
{
    private static readonly MethodInfo ValidateMethod = typeof(FluentValidationFilter)
        .GetMethod(nameof(ValidateTypedAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var failures = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        foreach (var model in context.ActionArguments.Values.Where(value => value is not null))
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(model!.GetType());
            if (services.GetService(validatorType) is not object validator)
                continue;

            var validate = ValidateMethod.MakeGenericMethod(model.GetType());
            var validationTask = (Task<ValidationResult>)validate.Invoke(
                null,
                [validator, model, context.HttpContext.RequestAborted])!;
            var result = await validationTask;

            foreach (var error in result.Errors)
            {
                if (!failures.TryGetValue(error.PropertyName, out var messages))
                    failures[error.PropertyName] = messages = [];
                messages.Add(error.ErrorMessage);
            }
        }

        if (failures.Count > 0)
        {
            context.Result = new BadRequestObjectResult(new ValidationProblemDetails(
                failures.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray()))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "La solicitud contiene datos no válidos."
            });
            return;
        }

        await next();
    }

    private static Task<ValidationResult> ValidateTypedAsync<T>(
        IValidator<T> validator,
        object model,
        CancellationToken cancellationToken) =>
        validator.ValidateAsync((T)model, cancellationToken);
}
