using Golazo.Backend.Presentation.Responses;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Golazo.Backend.Presentation.Extensions
{
    public static class ApiErrorExtensions
    {
        /// <summary>Makes automatic model-binding/validation failures use the standard error shape.</summary>
        public static IMvcBuilder AddApiErrorResponses(this IMvcBuilder builder) =>
            builder.ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(entry => entry.Value is { Errors.Count: > 0 })
                        .ToDictionary(
                            entry => entry.Key,
                            entry => entry.Value!.Errors
                                .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "The value is invalid." : e.ErrorMessage)
                                .ToArray());

                    return new ObjectResult(ErrorResponseWriter.Create(context.HttpContext, StatusCodes.Status400BadRequest, "Validation failed.", errors))
                    {
                        StatusCode = StatusCodes.Status400BadRequest
                    };
                };
            });

        /// <summary>Gives bare 4xx/5xx responses (401, 403, 404, 405, ...) the standard error body.</summary>
        public static IApplicationBuilder UseApiStatusCodePages(this IApplicationBuilder app) =>
            app.UseStatusCodePages(context => ErrorResponseWriter.WriteAsync(context.HttpContext, context.HttpContext.Response.StatusCode));
    }
}
