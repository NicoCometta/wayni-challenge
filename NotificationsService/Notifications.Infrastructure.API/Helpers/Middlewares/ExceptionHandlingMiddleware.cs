namespace Notifications.Infrastructure.API.Helpers.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ArgumentNullException argNullEx)
            {
                _logger.LogWarning(argNullEx, "Argument null exception occurred");
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";
                var errorResponse = new
                {
                    success = false,
                    message = "A required argument was null.",
                    detail = argNullEx.Message
                };
                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (ArgumentException argEx)
            {
                _logger.LogWarning(argEx, "Argument exception occurred");
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";
                var errorResponse = new
                {
                    success = false,
                    message = "An argument exception occurred.",
                    detail = argEx.Message
                };
                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (UnauthorizedAccessException unauthorizedEx)
            {
                _logger.LogWarning(unauthorizedEx, "Unauthorized access exception occurred");
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                var errorResponse = new
                {
                    success = false,
                    message = "You do not have permission to access this resource.",
                    detail = unauthorizedEx.Message
                };
                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (FileNotFoundException fileNotFoundEx)
            {
                _logger.LogWarning(fileNotFoundEx, "File not found exception occurred");
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                context.Response.ContentType = "application/json";
                var errorResponse = new
                {
                    success = false,
                    message = "The requested file was not found.",
                    detail = fileNotFoundEx.Message
                };
                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "HTTP request exception occurred");
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "application/json";
                var errorResponse = new
                {
                    success = false,
                    message = "Service unavailable. Please try again later.",
                    detail = httpEx.Message
                };
                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred");

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                var errorResponse = new
                {
                    success = false,
                    message = "An unexpected error occurred.",
                    detail = ex.Message
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
        }
    }
}
