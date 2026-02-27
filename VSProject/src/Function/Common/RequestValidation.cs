using System.Text;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Function.Dtos;
using WorkCare.Appointment.Function.Dtos.AppointmentDocuments;
using WorkCare.Appointment.Function.Dtos.AppointmentRequests;

namespace WorkCare.Appointment.Function.Common;

public static class RequestValidation
{
    public static bool ValidatePOST(this AppointmentDto request, out string errorMsg)
    {
        bool isValid = true;

        StringBuilder validationMsg = new StringBuilder();

        /*
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            validationMsg.AppendFormat("Name cannot be null.", Environment.NewLine);

            isValid = false;
        }

        if (!string.IsNullOrWhiteSpace(request.Name) && request.Name.Length > ValueProperties.NameMaxSize)
        {
            validationMsg.Append($"{nameof(request.Name)} character max length should be {ValueProperties.NameMaxSize}.{Environment.NewLine}");

            isValid = false;
        }

        if (!string.IsNullOrWhiteSpace(request.Description) && request.Description.Length > ValueProperties.DescriptionMaxSize)
        {
            validationMsg.Append($"{nameof(request.Description)} character max length should be {ValueProperties.DescriptionMaxSize}.{Environment.NewLine}");

            isValid = false;
        }
        */
        errorMsg = validationMsg.ToString();

        return isValid;
    }

    public static bool ValidatePATCH(this AppointmentDto request, out string errorMsg)
    {
        bool isValid = true;

        StringBuilder validationMsg = new StringBuilder();

        if (string.IsNullOrWhiteSpace(request.Id))
        {
            validationMsg.AppendFormat("Id cannot be null.", Environment.NewLine);

            isValid = false;
        }
        /*
        if (!string.IsNullOrWhiteSpace(request.Name) && request.Name.Length > ValueProperties.NameMaxSize)
        {
            validationMsg.Append($"{nameof(request.Name)} character max length should be {ValueProperties.NameMaxSize}.{Environment.NewLine}");

            isValid = false;
        }

        if (!string.IsNullOrWhiteSpace(request.Description) && request.Description.Length > ValueProperties.DescriptionMaxSize)
        {
            validationMsg.Append($"{nameof(request.Description)} character max length should be {ValueProperties.DescriptionMaxSize}.{Environment.NewLine}");

            isValid = false;
        }
        */
        errorMsg = validationMsg.ToString();

        return isValid;
    }

    #region AppointmentDocument
    public static bool ValidatePOST(this PostAppointmentDocumentDto request, out string errorMsg)
    {
        bool isValid = true;

        StringBuilder validationMsg = new StringBuilder();

        if (request.Documents == null || !request.Documents.Any())
        {
            validationMsg.AppendFormat("Documents object can't be null.", Environment.NewLine);

            isValid = false;
        }
        foreach (var doc in request.Documents)
        {
            //if (string.IsNullOrWhiteSpace(doc.Id))
            //{
            //    validationMsg.Append($"DocumentID can't be null.{Environment.NewLine}");
            //    isValid = false;
            //    break;
            //}
            if (string.IsNullOrWhiteSpace(doc.TypeId))
            {
                validationMsg.Append($"DocumentTypeID can't be null.{Environment.NewLine}");
                isValid = false;
                break;
            }
            if (doc.IsViewableByExternalER == null)
                doc.IsViewableByExternalER = false;
        }
        errorMsg = validationMsg.ToString();

        return isValid;
    }
    public static bool ValidatePATCH(this PatchAppointmentDocumentDto request, out string errorMsg)
    {
        bool isValid = true;

        StringBuilder validationMsg = new StringBuilder();

        if (request.Documents == null || !request.Documents.Any())
        {
            validationMsg.AppendFormat("Documents object can't be null.", Environment.NewLine);

            isValid = false;
        }
        foreach (var item in request.Documents)
        {
            if (string.IsNullOrWhiteSpace(item.Id) && string.IsNullOrWhiteSpace(item.TypeId))
            {
                validationMsg.Append($"DocumentTypeID can't be null for a newly adding document.{Environment.NewLine}");
                isValid = false;
                break;
            }
            if (item.RejectionStatus != null && item.RejectionStatus.IsRejected != null && (bool)item.RejectionStatus.IsRejected && string.IsNullOrWhiteSpace(item.RejectionStatus.RejectedReason))
            {
                validationMsg.Append($"Rejected document should have a reason of it.{Environment.NewLine}");
                isValid = false;
                break;
            }
            if (item.RejectionStatus != null && item.RejectionStatus.IsRejected != null && (bool)item.RejectionStatus.IsRejected && item.RejectionStatus.RejectedReason.Trim().ToUpperInvariant() == "OTHER" && string.IsNullOrWhiteSpace(item.RejectionStatus.OtherReason))
            {
                validationMsg.Append($"If the rejection reason is Other, you should have to provide other reason.{Environment.NewLine}");
                isValid = false;
                break;
            }
        }
        errorMsg = validationMsg.ToString();

        return isValid;
    }
    #endregion
    #region Information Request
    public static bool ValidatePOST(this PostAppointmentRequestDto request, out string errorMsg)
    {
        bool isValid = true;

        StringBuilder validationMsg = new StringBuilder();

        if (request.Requests == null || !request.Requests.Any())
        {
            validationMsg.AppendFormat("Information Request object can't be null.", Environment.NewLine);

            isValid = false;
        }

        if (request.Requests != null && request.Requests.Count != 0)
        {
            foreach (var req in request.Requests)
            {

                if (string.IsNullOrWhiteSpace(req.RequesterEmployeeId))
                {
                    validationMsg.Append($"Information Request Requester EmployeeId can't be null.{Environment.NewLine}");
                    isValid = false;
                }

                if (req.RequestDate == null)
                {
                    validationMsg.Append($"Information Request Date can't be null.{Environment.NewLine}");
                    isValid = false;
                }
                if (string.IsNullOrWhiteSpace(req.InformationRequestType))
                {
                    validationMsg.Append($"Information Request Type can't be null.{Environment.NewLine}");
                    isValid = false;
                }
                if (string.IsNullOrWhiteSpace(req.ContactStatus))
                {
                    validationMsg.Append($"Information Request Note can't be null.{Environment.NewLine}");
                    isValid = false;
                }

                if (req.IsRequestOpen == null)
                {
                    validationMsg.Append($"Information Request IsRequestOpen can't be null.{Environment.NewLine}");
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(req.Note))
                {
                    validationMsg.Append($"Information Request Note can't be null.{Environment.NewLine}");
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(req.RequestedByEmployeeId))
                {
                    validationMsg.Append($"Information Request Requested By EmployeeId can't be null.{Environment.NewLine}");
                    isValid = false;
                }
            }
        }
        else
        {
            validationMsg.Append($"You must have atleast one request.{Environment.NewLine}");
            isValid = false;
        }
        errorMsg = validationMsg.ToString();

        return isValid;
    }
    #endregion

}
