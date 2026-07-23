namespace Jobooki.Domain.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }

    public T? Data { get; set; }

    public string? Message { get; set; }

    public ApiResponse(bool success, T? data, string? message)
    {
        Success = success;
        Data = data;
        Message = message;
    }

    public static ApiResponse<T> Ok(T data)
        => new(true, data, null);

    public static ApiResponse<T> Fail(string message)
        => new(false, default, message);
}