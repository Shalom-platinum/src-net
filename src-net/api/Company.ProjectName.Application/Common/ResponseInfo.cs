namespace Company.ProjectName.Application.Common;

/// <summary>
/// Generic response wrapper for all application service results.
/// Provides a consistent way to communicate success, errors, and data payloads.
/// </summary>
/// <typeparam name="T">The type of data contained in the response payload.</typeparam>
public class ResponseInfo<T>
{
    /// <summary>
    /// Indicates whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Indicates whether this is an application-level error (as opposed to a system error).
    /// </summary>
    public bool IsAppError { get; set; }

    /// <summary>
    /// Optional message describing the result of the operation.
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Optional error message if the operation failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// The strongly-typed result data. Null if the operation failed.
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Creates a successful response with data.
    /// </summary>
    public static ResponseInfo<T> SuccessWith(T data, string? message = null) =>
        new()
        {
            IsSuccess = true,
            IsAppError = false,
            Data = data,
            Message = message
        };

    /// <summary>
    /// Creates a failed response with an error message.
    /// </summary>
    public static ResponseInfo<T> Failure(string errorMessage, bool isAppError = true) =>
        new()
        {
            IsSuccess = false,
            IsAppError = isAppError,
            ErrorMessage = errorMessage
        };

    /// <summary>
    /// Creates a successful response without data.
    /// </summary>
    public static ResponseInfo<T> Success(string? message = null) =>
        new()
        {
            IsSuccess = true,
            IsAppError = false,
            Message = message
        };
}
