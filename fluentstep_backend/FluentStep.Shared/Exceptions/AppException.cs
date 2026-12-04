using System.Net;

namespace FluentStep.Shared.Exceptions;

public abstract class AppException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public List<string>? Errors { get; }

    protected AppException(string message, HttpStatusCode statusCode, List<string>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors;
    }
}

public sealed class NotFoundException(string message)
    : AppException(message, HttpStatusCode.NotFound);

public sealed class BadRequestException(string message, List<string>? errors = null)
    : AppException(message, HttpStatusCode.BadRequest, errors);

public sealed class UnauthorizedException(string message = "Unauthorized")
    : AppException(message, HttpStatusCode.Unauthorized);

public sealed class ForbiddenException(string message = "Forbidden")
    : AppException(message, HttpStatusCode.Forbidden);

public sealed class ConflictException(string message)
    : AppException(message, HttpStatusCode.Conflict);
