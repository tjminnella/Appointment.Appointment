using Amazon.SimpleSystemsManagement;
using WorkCare.Appointment.Domain.Entities.AppointmentStatus;
using WorkCare.Appointment.Domain.ValueObjects;
using WorkCare.Appointment.Function.Dtos.AppointmentStatus;

namespace WorkCare.Employer.Function.Builders
{
    public static class AppointmentStatusBuild
    {
        
        public static GetAppointmentStatusDto ToDto(this AppointmentStatusEntity response)
        {
            List<GetAppointmentStatusDto> requests = response.Status.Select(x => new GetStatusDto()
            {
                Id = x.Id,
                requesterEmployeeId = x.StatuserEmployeeId,
                StatusDate = x.StatusDate,
                IsStatusOpen = x.IsStatusOpen,
                InformationStatusType = x.InformationStatusType,
                ContactStatus = x.ContactStatus,
                Note = x.Note,
                StatusedByEmployeeId = x.StatusedByEmployeeId,
                ContactDate = x.ContactDate,
                ContactorEmployeeId = x.ContactorEmployeeId,
                IsEnabled = x.IsEnabled,
                ModifiedBy = x.ModifiedBy,
                ModifiedDatetime = x?.ModifiedDatetime
            }).ToList();

            return new GetAppointmentStatusDto()
            {
                Statuss = requests,
                AppointmentId = response.AppointmentId,
                IsEnabled = response.IsEnabled,
            };

        }

    }
}
