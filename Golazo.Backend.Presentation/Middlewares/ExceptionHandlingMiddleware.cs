using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Presentation.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Golazo.Backend.Presentation.Middlewares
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

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, message, errors) = exception switch
            {
                ModelValidationException e => (StatusCodes.Status400BadRequest, "Validation failed.", e.Errors),
                NotFoundException e => (StatusCodes.Status404NotFound, e.Message, null),
                ForbiddenException e => (StatusCodes.Status403Forbidden, e.Message, null),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Access denied.", null),
                CustomException e => (e.StatusCode, e.Message, null),
                ArgumentNullException => (StatusCodes.Status400BadRequest, "Invalid input provided.", null),
                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid argument provided.", null),
                InvalidOperationException e => (StatusCodes.Status400BadRequest, e.Message, null),
                BadHttpRequestException e => (StatusCodes.Status400BadRequest, e.Message, null),
                _ => (StatusCodes.Status500InternalServerError, "An internal server error occurred.", null)
            };

            _logger.Log(GetLogLevel(exception), exception, "Exception occurred: {Message}", exception.Message);

            if (context.Response.HasStarted)
            {
                return;
            }

            context.Response.Clear();
            await ErrorResponseWriter.WriteAsync(context, statusCode, message, errors);
        }

        private static LogLevel GetLogLevel(Exception ex) =>
            ex switch
            {
                ModelValidationException or ArgumentException => LogLevel.Information,
                NotFoundException or ForbiddenException or UnauthorizedAccessException => LogLevel.Warning,
                _ => LogLevel.Error
            };
    }
}
