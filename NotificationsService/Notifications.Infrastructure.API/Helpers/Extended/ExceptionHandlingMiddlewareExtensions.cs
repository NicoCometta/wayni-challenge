using Notifications.Infrastructure.API.Helpers.Middlewares;

namespace Notifications.Infrastructure.API.Helpers.Extended
{
    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
