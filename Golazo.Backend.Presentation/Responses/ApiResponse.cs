using System.Text.Json.Serialization;

namespace Golazo.Backend.Presentation.Responses
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public int? StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IDictionary<string, string[]>? Errors { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? TraceId { get; set; }

        public ApiResponse() { }
        public ApiResponse(bool _Success, string msg, int? statusCode = default, T? data = default)
        {
            Success = _Success;
            Message = msg;
            Data = data;
            StatusCode = statusCode;
        }

        public static ApiResponse<T> SuccessResponse(string msg, int? statusCode = default, T? data = default) => new(true, msg, statusCode, data);
        public static ApiResponse<T> Failure(string msg, int? statusCode = default) => new(false, msg, statusCode, default);
    }
}
