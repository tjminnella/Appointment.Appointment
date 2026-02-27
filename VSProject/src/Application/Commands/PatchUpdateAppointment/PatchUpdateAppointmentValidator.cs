using System.Text;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands.PatchUpdateAppointment;

public static class PatchUpdateAppointmentValidator
{
    public static bool Validate(this Domain.Entities.AppointmentEntity appointment, out string validationMsg)
    {
        bool isValid = true;

        StringBuilder errorMsg = new StringBuilder();

        if (string.IsNullOrWhiteSpace(appointment.Id))
        {
            errorMsg.Append($"{nameof(appointment.Id)} cannot be null.{Environment.NewLine}");

            isValid = false;
        }

        
        /*if (!string.IsNullOrWhiteSpace(appointment.Name) && appointment.Name.Length > ValueProperties.NameMaxSize)
        {
            errorMsg.Append($"{nameof(appointment.Name)} character max length should be {ValueProperties.NameMaxSize }.{Environment.NewLine}");

            isValid = false;
        }

        if (!string.IsNullOrWhiteSpace(appointment.Description) && appointment.Description.Length > ValueProperties.DescriptionMaxSize)
        {
            errorMsg.Append($"{nameof(appointment.Description)} character max length should be {ValueProperties.DescriptionMaxSize}.{Environment.NewLine}");

            isValid = false;
        }*/

        validationMsg = errorMsg.ToString();

        return isValid;
    }

}
