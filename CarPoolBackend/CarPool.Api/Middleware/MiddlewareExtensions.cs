using Carpool.Api.Middleware;

namespace InquiryAPI.Middleware
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseUserIdMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserIdMiddleware>();
        }
    }
}
