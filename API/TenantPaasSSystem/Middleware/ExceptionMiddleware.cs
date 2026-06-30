using TenantPaaSSystem.Application.Exceptions;

namespace TenantPaasSSystem.Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (UnauthorizedException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unauthorized access. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    StatusCodes.Status401Unauthorized,
                    ex.Message);
            }
            catch (BadRequestException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Bad request. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    StatusCodes.Status400BadRequest,
                    ex.Message);
            }
            catch (NotFoundException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Resource not found. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    StatusCodes.Status404NotFound,
                    ex.Message);
            }
            catch (TooManyRequestsException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Rate limit exceeded. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    StatusCodes.Status429TooManyRequests,
                    ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unhandled exception occurred. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.");
            }
        }
        private static async Task HandleExceptionAsync(HttpContext context,int statusCode,string message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(
                new
                {
                    statusCode,
                    message,
                    timestamp = DateTime.UtcNow
                });
        }
    }
}
