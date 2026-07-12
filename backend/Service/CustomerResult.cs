public enum CustomerErrorType {
    ValidationFailed,
    NotFound,
    DuplicateEmail,
}

public class CustomerError {
    public CustomerErrorType Type { get; }
    public string Message { get; }

    public CustomerError(CustomerErrorType type, string message) {
        Type = type;
        Message = message;
    }
}

public class CustomerResult<T> {
    public bool Success { get; }
    public T? Data { get; }
    public CustomerError? Error { get; }

    private CustomerResult(bool success, T? data, CustomerError? error) {
        Success = success;
        Data = data;
        Error = error;
    }

    public static CustomerResult<T> Ok(T data) => new(true, data, null);
    public static CustomerResult<T> Fail(CustomerErrorType type, string message) =>
        new(false, default, new CustomerError(type, message));
}
