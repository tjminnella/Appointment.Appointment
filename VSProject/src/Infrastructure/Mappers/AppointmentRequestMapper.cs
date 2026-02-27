using Amazon.SimpleSystemsManagement;
using System.Linq;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;
using WorkCare.Appointment.Infrastructure.Model.AppointmentRequest;

namespace WorkCare.Appointment.Infrastructure.Mappers
{
    public static class AppointmentRequestMapper
    {
        public static AppointmentRequestModel ToModel(this RequestEntity entity)
        {
            return new AppointmentRequestModel()
            {
                Id = entity.Id,
                AppointmentId = entity.AppointmentId,
                RequesterEmployeeId = entity.RequesterEmployeeId,
                RequestDate= entity.RequestDate,
                IsRequestOpen= entity.IsRequestOpen,
                InformationRequestType = entity.InformationRequestType,
                ContactStatus= entity.ContactStatus,
                Note= entity.Note,
                RequestedByEmployeeId= entity.RequestedByEmployeeId,
                ContactDate= entity.ContactDate,
                ContactorEmployeeId= entity.ContactorEmployeeId,
                IsEnabled = entity.IsEnabled,
                ModifiedBy = entity.ModifiedBy,
                ModifiedDatetime = (DateTime)entity.ModifiedDatetime,
            };
        }
        public static AppointmentRequestEntity ToEntity(this List<AppointmentRequestModel> models)
        {
            var requests = models.Select(x => new RequestEntity(x.Id, x.AppointmentId, x.RequesterEmployeeId, x.RequestDate, x.IsRequestOpen, x.InformationRequestType, x.ContactStatus,
                x.Note, x.RequestedByEmployeeId, x.ContactDate, x.ContactorEmployeeId, x.IsEnabled, x.ModifiedBy, x.ModifiedDatetime)).ToList();

            return new AppointmentRequestEntity(models.FirstOrDefault().AppointmentId, requests, true);
        }
    }
}
