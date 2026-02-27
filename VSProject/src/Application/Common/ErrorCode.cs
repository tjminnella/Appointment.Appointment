using CSharpFunctionalExtensions;

namespace WorkCare.Appointment.Application.Common;

public class ErrorCode : ValueObject
{
    public ErrorCode(string code, string message)
    {
        Code = code;
        DefaultMessage = message;
    }

    public string Code { get; }
    public string DefaultMessage { get; }

    protected override IEnumerable<IComparable> GetEqualityComponents()
    {
        yield return Code;
        yield return DefaultMessage;
    }
}