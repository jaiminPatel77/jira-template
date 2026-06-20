namespace TaskFlow.Application.Exceptions;

public class AppException : Exception
{
    public AppException(int statusCode, string message, IReadOnlyList<string>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors ?? [];
    }

    public int StatusCode { get; }

    public IReadOnlyList<string> Errors { get; }
}

public sealed class BadRequestAppException : AppException
{
    public BadRequestAppException(string message, IReadOnlyList<string>? errors = null)
        : base(400, message, errors)
    {
    }
}

public sealed class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string message = "Invalid email or password.")
        : base(401, message)
    {
    }
}

public sealed class ForbiddenAppException : AppException
{
    public ForbiddenAppException(string message = "You do not have permission to perform this action.")
        : base(403, message)
    {
    }
}

public sealed class NotFoundAppException : AppException
{
    public NotFoundAppException(string message)
        : base(404, message)
    {
    }
}

public sealed class ConflictAppException : AppException
{
    public ConflictAppException(string message, IReadOnlyList<string>? errors = null)
        : base(409, message, errors)
    {
    }
}

public sealed class ValidationAppException : AppException
{
    public ValidationAppException(string message, IReadOnlyList<string> errors)
        : base(400, message, errors)
    {
    }
}
