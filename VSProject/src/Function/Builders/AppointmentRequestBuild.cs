using Amazon.SimpleSystemsManagement;
using WorkCare.Appointment.Application.Commands.CreateAppointmentRequest;
using WorkCare.Appointment.Application.Commands.DeleteAppointmentDocument;
using WorkCare.Appointment.Application.Commands.DeleteAppointmentRequest;
using WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentRequest;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;
using WorkCare.Appointment.Domain.ValueObjects;
using WorkCare.Appointment.Function.Dtos.AppointmentRequests;

namespace WorkCare.Employer.Function.Builders
{
    public static class AppointmentRequestBuild
    {
        public static CreateRequestCommand From(PostAppointmentRequestDto createDto, string idToken, BaseDto baseDto, string appointmentId)
        {
            List<Request> requests = new();

            if (createDto.Requests != null && createDto.Requests.Any())
            {
                requests = createDto.Requests.Select(x => new Request(x.RequesterEmployeeId, x.RequestDate, x.IsRequestOpen, x.InformationRequestType, x.ContactStatus
                    ,x.Note, x.RequestedByEmployeeId, x.ContactDate, x.ContactorEmployeeId)).ToList();
            }

            return new CreateRequestCommand(appointmentId, requests, baseDto.IsEnabled, baseDto.ModifiedBy, baseDto.ModifiedDatetime, idToken);
        }
        /*
        public static DeleteCommand From(string requestId, string modifiedBy, DateTime modifiedDatetime, bool isEnabled, string idToken)
        {
            return new DeleteCommand(requestId, isEnabled, modifiedBy, modifiedDatetime, idToken);
        }
        */

        public static BaseDto From(string modifiedBy, DateTime modifiedDatetime, bool isEnabled)
        {
            return new BaseDto(isEnabled, modifiedBy, modifiedDatetime);
        }

        public static GetAppointmentRequestDto ToDto(this AppointmentRequestEntity response)
        {
            List<GetRequestDto> requests = response.Requests.Select(x => new GetRequestDto()
            {
                Id = x.Id,
                requesterEmployeeId= x.RequesterEmployeeId,
                RequestDate = x.RequestDate,
                IsRequestOpen = x.IsRequestOpen,
                InformationRequestType = x.InformationRequestType,
                ContactStatus = x.ContactStatus,
                Note = x.Note,
                RequestedByEmployeeId = x.RequestedByEmployeeId,
                ContactDate = x.ContactDate,
                ContactorEmployeeId = x.ContactorEmployeeId,
                IsEnabled = x.IsEnabled,
                ModifiedBy = x.ModifiedBy,
                ModifiedDatetime = x?.ModifiedDatetime
            }).ToList();

            return new GetAppointmentRequestDto()
            {
                Requests = requests,
                AppointmentId = response.AppointmentId,
                IsEnabled = response.IsEnabled,
            };

        }

    }
}
