using Carpool.Api.Middleware;
using CarPool.Api.Middleware;

namespace InquiryAPI.Middleware
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseUserIdMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserIdMiddleware>();
        }

        public static IApplicationBuilder UseErrorHandlingMiddleware(
            this IApplicationBuilder builder
        )
        {
            return builder.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}
