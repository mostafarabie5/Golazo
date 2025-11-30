using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Presentation.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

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
                await HandleExceptionAsync(context, ex, _logger);
            }
        }

        private static LogLevel GetLogLevel(Exception ex) =>
            ex switch
            {
                ArgumentNullException or ArgumentException => LogLevel.Information,
                NotFoundException => LogLevel.Warning,
                UnauthorizedAccessException => LogLevel.Warning,
                _ => LogLevel.Error
            };
        private static async Task HandleExceptionAsync(HttpContext context, Exception exception, ILogger<ExceptionHandlingMiddleware> logger)
        {
            context.Response.ContentType = "application/json";

            ApiResponse<string> errorResponse;

            if (exception is ModelValidationException validationEx)
            {
                context.Response.StatusCode = 400;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    success = false,
                    statusCode = 400,
                    errors = validationEx.Errors
                };
                await context.Response.WriteAsJsonAsync(response);
            }
            else
            {
                var (statusCode, message) = exception switch
                {
                    NotFoundException notFoundEx => (HttpStatusCode.NotFound, notFoundEx.Message),
                    ArgumentNullException argNullEx => (HttpStatusCode.BadRequest, "Invalid input provided."),
                    ArgumentException argEx => (HttpStatusCode.BadRequest, "Invalid argument provided."),
                    UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Access denied."),
                    InvalidOperationException invalidOpEx => (HttpStatusCode.BadRequest, invalidOpEx.Message),
                    BadHttpRequestException badRequest => (HttpStatusCode.BadRequest, badRequest.Message),
                    _ => (HttpStatusCode.InternalServerError, "An internal server error occurred.")
                };

                errorResponse = ApiResponse<string>.Failure(message, (int)statusCode);
                context.Response.StatusCode = (int)statusCode;

                logger.Log(GetLogLevel(exception), exception, "Exception occurred: {Message}", exception.Message);

                var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                await context.Response.WriteAsync(jsonResponse);
            }
        }
    }
}
