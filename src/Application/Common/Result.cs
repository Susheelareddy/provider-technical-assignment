namespace SusheelaAssessment.Application.Common;

/// <summary>
/// Base result class for operation results
/// </summary>
public class Result
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public List<string> Errors { get; set; }

    public Result(bool isSuccess, string message = "", List<string>? errors = null)
    {
        IsSuccess = isSuccess;
        Message = message;
        Errors = errors ?? new List<string>();
    }

    public static Result Success(string message = "Operation successful")
    {
        return new Result(true, message);
    }

    public static Result Failure(string message, List<string>? errors = null)
    {
        return new Result(false, message, errors);
    }

    public static Result Failure(List<string> errors)
    {
        return new Result(false, "Operation failed with errors", errors);
    }
}

/// <summary>
/// Generic result class for operations returning data
/// </summary>
public class Result<T> : Result
{
    public T? Data { get; set; }

    public Result(bool isSuccess, T? data = default, string message = "", List<string>? errors = null)
        : base(isSuccess, message, errors)
    {
        Data = data;
    }

    public static Result<T> Success(T data, string message = "Operation successful")
    {
        return new Result<T>(true, data, message);
    }

    public static new Result<T> Failure(string message, List<string>? errors = null)
    {
        return new Result<T>(false, default, message, errors);
    }

    public static new Result<T> Failure(List<string> errors)
    {
        return new Result<T>(false, default, "Operation failed with errors", errors);
    }
}
