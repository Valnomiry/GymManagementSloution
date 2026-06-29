namespace GymManagement.BLL.Common
{
    public record Result(bool success, string? error = null, ResultKind kind = ResultKind.Ok)
    {
        public static Result Ok() => new(true);
        public static Result Fail(string message, ResultKind king = ResultKind.Conflict) => new(false, message, king);
        public static Result NotFound(string message = "Not Found") => new(false, message, ResultKind.NotFound);
        public static Result Validation(string message) => new(false, message, ResultKind.ValidationFailed);
    }

    public record Result<T>(bool success, T? Value, string? error = null, ResultKind kind = ResultKind.Ok)
    {
        public static Result<T> Ok(T Value) => new(true, Value);
        public static Result<T> Fail(string message, ResultKind king = ResultKind.Conflict) => new(false, default, message, king);
        public static Result<T> NotFound(string message = "Not Found") => new(false, default, message, ResultKind.NotFound);
        public static Result<T> Validation(string message) => new(false, default, message, ResultKind.ValidationFailed);
    }
}
