using CSharpFunctionalExtensions;

namespace WorkCare.Appointment.Application.Common;

public class Error : ValueObject
{
    private Error(string code, string message)
    {
        var val = code ?? throw new ApplicationException("Error code is null");

        val = val.Trim().ToLowerInvariant();

        var allAllowed = ErrorCodes.Instance.All.Select(c => c.Key.ToLowerInvariant());

        if (!allAllowed.Contains(code))
        {
            throw new ApplicationException(val);
        }

        var creationValue = ErrorCodes.Instance.All
            .First(c => c.Key.Equals(val, StringComparison.OrdinalIgnoreCase)).Value;

        Code = creationValue.Code;

        Message = message;
    }

    public string Code { get; }
    public string Message { get; }

    private static Error From(ErrorCode definition, string additionalMessage = "")
    {
        var message = string.IsNullOrEmpty(additionalMessage)
            ? definition.DefaultMessage
            : $"{definition.DefaultMessage}. {additionalMessage}";
        return new Error(definition.Code, message);
    }

    
    protected override IEnumerable<IComparable> GetEqualityComponents()
    {
        yield return Code;
    }

    public static Error BadRequest(string message = "")
    {
        return From(ErrorCodes.Instance.BadRequest, message);
    }

    public static Error NoAuthenticatedUser(string message = "")
    {
        return From(ErrorCodes.Instance.NoAuthenticatedUser, message);
    }

    public static Error ServiceUnavailable(string message = "")
    {
        return From(ErrorCodes.Instance.ServiceUnavailable, message);
    }

    public static Error UnhandledError(string message = "")
    {
        return From(ErrorCodes.Instance.UnhandledError, message);
    }

    public static Error NotAuthorized(string message = "")
    {
        return From(ErrorCodes.Instance.NotAuthorized, message);
    }

    public static Error InvalidId(string message = "")
    {
        return From(ErrorCodes.Instance.InvalidId, message);
    }

    public static Error NotFound(string message = "")
    {
        return From(ErrorCodes.Instance.NotFound, message);
    }

    public static Error MissingRequiredFields(string message = "")
    {
        return From(ErrorCodes.Instance.MissingRequiredFields, message);
    }

    public static Error DuplicateName(string message = "")
    {
        return From(ErrorCodes.Instance.DuplicateName, message);
    }
}
