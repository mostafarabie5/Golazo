using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using System.Diagnostics;
using System.Text.Json;

namespace Golazo.Backend.Presentation.Responses
{
    /// <summary>
    /// The single place that builds and writes an API error. Every error returned by the API
    /// (exceptions, model validation, 401/403/404 and other bare status codes) goes through here
    /// and has the shape of <see cref="ApiResponse{T}"/>:
    /// { success: false, statusCode, message, data: null, errors?, traceId }.
    /// </summary>
    public static class ErrorResponseWriter
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public static ApiResponse<object> Create(HttpContext context, int statusCode, string? message = null, IDictionary<string, string[]>? errors = null)
        {
            var response = ApiResponse<object>.Failure(message ?? DefaultMessage(statusCode), statusCode);
            response.Errors = errors;
            response.TraceId = Activity.Current?.Id ?? context.TraceIdentifier;
            return response;
        }

        public static Task WriteAsync(HttpContext context, int statusCode, string? message = null, IDictionary<string, string[]>? errors = null)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(JsonSerializer.Serialize(Create(context, statusCode, message, errors), JsonOptions));
        }

        private static string DefaultMessage(int statusCode) => statusCode switch
        {
            StatusCodes.Status401Unauthorized => "Authentication is required or the token is invalid.",
            StatusCodes.Status403Forbidden => "You do not have permission to perform this action.",
            StatusCodes.Status404NotFound => "The requested resource was not found.",
            StatusCodes.Status500InternalServerError => "An internal server error occurred.",
            _ => ReasonPhrases.GetReasonPhrase(statusCode) is { Length: > 0 } phrase ? phrase : "The request failed."
        };
    }
}
