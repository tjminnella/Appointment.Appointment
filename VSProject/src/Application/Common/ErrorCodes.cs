using System.Collections.ObjectModel;

namespace WorkCare.Appointment.Application.Common;

public class ErrorCodes
{
    private static readonly Lazy<ErrorCodes> LazyInstance = new(() => new ErrorCodes());

    public ErrorCodes()
    {
        BadRequest = new ErrorCode(
            "bad_request",
            "The request is badly formed, or not in the format that is expected.");
        NoAuthenticatedUser = new ErrorCode(
            "no_authenticated_user",
            "Not authorized. The user is not authenticated.");
        ServiceUnavailable = new ErrorCode(
            "service_unavailable",
            "Service unavailable.");
        UnhandledError = new ErrorCode(
            "unexpected_error",
            "Unexpected error occurred in the processing of the request.");
        NotAuthorized = new ErrorCode(
            "not_authorized",
            "Not authorized.");
        InvalidId = new ErrorCode(
            "invalid_id",
            "Invalid Id.");
        NotFound = new ErrorCode(
            "not_found",
            "Resource not found.");
        MissingRequiredFields = new ErrorCode(
            "missing_required",
            "Required fields are Name and Description.");
        DuplicateName = new ErrorCode(
            "dup_name",
            "Name already exists.");

        All = new ReadOnlyDictionary<string, ErrorCode>(
            new Dictionary<string, ErrorCode>
            {
                { BadRequest.Code, BadRequest },
                { NoAuthenticatedUser.Code, NoAuthenticatedUser },
                { ServiceUnavailable.Code, ServiceUnavailable },
                { UnhandledError.Code, UnhandledError },
                { NotAuthorized.Code, NotAuthorized },
                { InvalidId.Code, InvalidId },
                { NotFound.Code, NotFound },
                { MissingRequiredFields.Code, MissingRequiredFields },
                { DuplicateName.Code, DuplicateName }
            });
    }

    public ReadOnlyDictionary<string, ErrorCode> All { get; }
    public ErrorCode BadRequest { get; }
    public ErrorCode NoAuthenticatedUser { get; }
    public ErrorCode ServiceUnavailable { get; }
    public ErrorCode UnhandledError { get; }
    public ErrorCode NotAuthorized { get; }
    public static ErrorCodes Instance => LazyInstance.Value;
    public ErrorCode InvalidId { get; }
    public ErrorCode NotFound { get; }
    public ErrorCode MissingRequiredFields { get; set; }
    public ErrorCode DuplicateName { get; set; }
}

