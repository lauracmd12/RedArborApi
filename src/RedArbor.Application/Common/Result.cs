namespace RedArbor.Application.Common;

public class Result<T>
{
    public bool Success { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }
    public string? ErrorField { get; private set; }

    public static Result<T> Ok(T data)
        => new() { Success = true, Data = data };

    public static Result<T> Fail(string error, string field = "")
        => new() { Success = false, Error = error, ErrorField = field };
}

public class Result
{
    public bool Success { get; private set; }
    public string? Error { get; private set; }
    public string? ErrorField { get; private set; }
    public bool NotFound { get; private set; }

    public static Result Ok() => new() { Success = true };

    public static Result Fail(string error, string field = "") => new() { Success = false, Error = error, ErrorField = field };

    public static Result Missing() => new() { Success = false, NotFound = true };
}
