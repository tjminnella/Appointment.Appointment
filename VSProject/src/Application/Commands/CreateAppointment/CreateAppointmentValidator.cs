using System.Linq;
using System.Text;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands.CreateAppointment;

public static class CreateAppointmentValidator
{
    public static bool Validate(this Domain.Entities.AppointmentEntity appointment, out string validationMsg)
    {
        bool isValid = true;

        StringBuilder errorMsg = new StringBuilder();
 
        if (string.IsNullOrEmpty(appointment.EmployeeId))
        {
            errorMsg.Append($"{nameof(appointment.EmployeeId)} cannot be null.{Environment.NewLine}");

            isValid = false;
        }

        if (appointment.VisitReasonId == null)
        {
            errorMsg.Append($"{nameof(appointment.VisitReasonId)} cannot be null.{Environment.NewLine}");

            isValid = false;
        }

        if (appointment.Protocols != null)
        {
            foreach (var protocol in appointment.Protocols)
            {
                if (protocol.ProtocolId != null)
                {
                    if (string.IsNullOrEmpty(protocol.ProtocolId))
                    {
                        errorMsg.Append($"{nameof(protocol.ProtocolId)} cannot be empty.{Environment.NewLine}");

                        isValid = false;
                    }
                }

                if (protocol.ProtocolItems != null)
                {
                    //make sure all items are unique
                    if (!protocol.ProtocolItems.GroupBy(x => x.ProtocolItemId).All(g => g.Count() == 1))
                    {
                        errorMsg.Append($"{nameof(protocol.ProtocolItems)} must be unque in a protocol.{Environment.NewLine}");
                        isValid = false;
                    }

                    foreach(var item in protocol.ProtocolItems)
                    {
                        if (string.IsNullOrEmpty(item.ProtocolItemId))
                        {
                            errorMsg.Append($"{nameof(item.ProtocolItemId)} cannot be null.{Environment.NewLine}");
                            isValid = false;
                        }
                    }
                }
            }

            if (appointment.IsLinkRequired != null)
            {
                if (appointment.IsLinkRequired == true)
                {
                    if(appointment.LinkedAppointments == null || appointment.LinkedAppointments.Count() < 1) 
                    {
                        errorMsg.Append($"{nameof(appointment.LinkedAppointments)} cannot be empty if {nameof(appointment.IsLinkRequired)} is true.{Environment.NewLine}");
                        isValid = false;
                    }
                }
            }
            else
            {
                errorMsg.Append($"{nameof(appointment.IsLinkRequired)} cannot be null.{Environment.NewLine}");
                isValid = false;
            }
            

            if (appointment.Protocols != null)
            {
                //make sure all items are unique
                if (!appointment.Protocols.GroupBy(x => x.ProtocolId).All(g => g.Count() == 1))
                {
                    errorMsg.Append($"{nameof(appointment.Protocols)} must be unque in a protocol.{Environment.NewLine}");
                    isValid = false;
                }
            }
        }
        else
        {
            errorMsg.Append($"{nameof(appointment.Protocols)} cannot be null.{Environment.NewLine}");
            isValid = false;
        }

        if (appointment.Flags != null)
        {
            //make sure all items are unique
            if (!appointment.Flags.GroupBy(x => x.FlagId).All(g => g.Count() == 1))
            {
                errorMsg.Append($"{nameof(appointment.Flags)} must be unque in a protocol.{Environment.NewLine}");
                isValid = false;
            }
        }

        if (appointment.MedicalNotes != null)
        {
            //make sure all items are unique
            if (!appointment.MedicalNotes.GroupBy(x => x.MedicalNoteId).All(g => g.Count() == 1))
            {
                errorMsg.Append($"{nameof(appointment.MedicalNotes)} must be unque in a protocol.{Environment.NewLine}");
                isValid = false;
            }
        }

        if (appointment.PrimaryStatus == null)
        {
            errorMsg.Append($"{nameof(appointment.PrimaryStatus)} cannot be null.{Environment.NewLine}");

            isValid = false;
        }
        else
        {
            if (appointment.PrimaryStatus == 0)
            {
                errorMsg.Append($"{nameof(appointment.PrimaryStatus)} cannot be null.{Environment.NewLine}");

                isValid = false;
            }
        }
        /*
        if (!string.IsNullOrWhiteSpace(appointment.Name) && appointment.Name.Length > ValueProperties.NameMaxSize)
        {
            errorMsg.Append($"{nameof(appointment.Name)} character max length should be {ValueProperties.NameMaxSize}.{Environment.NewLine}");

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
