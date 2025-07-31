using CarPool.Api.Mappers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CarPool.Api.Filters
{
    public class ModelStateValidationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .SelectMany(x => x.Value?.Errors.Select(e => e.ErrorMessage) ?? Enumerable.Empty<string>())
                    .Where(msg => !string.IsNullOrEmpty(msg))
                    .ToList();
                
                var errorMessage = errors.Any() 
                    ? string.Join(". ", errors)
                    : "Invalid request data";

                var errorResponse = ErrorResponseFactory.Get(
                    Enum.CarpoolApiErrorCodes.InvalidModel, 
                    errorMessage);

                context.Result = new BadRequestObjectResult(errorResponse);
                return;
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // No implementation needed
        }
    }
}