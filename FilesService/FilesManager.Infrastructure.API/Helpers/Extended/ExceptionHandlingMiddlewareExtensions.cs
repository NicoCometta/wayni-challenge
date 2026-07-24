using FilesManager.Infrastructure.API.Helpers.Middlewares;

namespace FilesManager.Infrastructure.API.Helpers.Extended
{
    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
