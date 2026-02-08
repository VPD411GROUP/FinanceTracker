namespace FinanceTracker.Api.DTOs;

public class ApiResponse<T>
{
    public bool IsSuccess {  get; set; }
    public string Message { get; set; }
    public T Data {  get; set; }
    public List<string> Errors {  get; set; }

    public static ApiResponse<T> SuccessResponse(T data, string message = null)
    {
        return new ApiResponse<T>
        {
            IsSuccess = true,
            Message = message,
            Data = data,
            Errors = []
        };
    }

    public static ApiResponse<T> ErrorResponse(string message, List<string> errors = null)
    {
        return new ApiResponse<T>
        {
            IsSuccess = false,
            Message = message,
            Data = default,
            Errors = errors ?? []
        };
    }
}
