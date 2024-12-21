using System.Reflection;
using Carpool.Domain.Exceptions;

namespace CarPool.Api.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                if (ex is BaseException baseException)
                {
                    Type exceptionType = ex.GetType();

                    PropertyInfo? enumProperty = exceptionType
                        .GetProperties()
                        .FirstOrDefault(p =>
                            p.PropertyType.IsEnum && p.Name.Contains("ExceptionType")
                        );

                    if (enumProperty != null)
                    {
                        var enumValue = enumProperty.GetValue(baseException);
                        if (enumValue != null)
                        {
                            await context.Response.WriteAsync(
                                $"{enumProperty.PropertyType.Name}.{enumValue}"
                            );
                            return;
                        }
                    }
                }

                // Return the response message
                await context.Response.WriteAsync("Unexpected error occured");
            }
        }
    }
}
