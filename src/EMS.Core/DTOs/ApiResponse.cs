using System.Text.Json.Serialization;

namespace EMS.Core.DTOs;

/// <summary>
/// Consistent API response wrapper
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResponse<T> Ok(T data, string message = "Success") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Error(string message, List<string>? errors = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors
    };
}

/// <summary>
/// Error response for validation failures
/// </summary>
public class ValidationErrorResponse
{
    [JsonPropertyName("errors")]
    public Dictionary<string, List<string>> Errors { get; set; } = new();
}