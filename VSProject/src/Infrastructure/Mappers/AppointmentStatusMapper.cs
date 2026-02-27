using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;
using WorkCare.Appointment.Domain.Entities.AppointmentStatus;
using WorkCare.Appointment.Infrastructure.Model.AppointmentRequest;
using WorkCare.Appointment.Infrastructure.Model.AppointmentStatus;

namespace WorkCare.Appointment.Infrastructure.Mappers
{
    public static class AppointmenStatusMapper
    {
        public static AppointmentStatusModel ToModel(this AppointmentStatusEntity entity)
        {
            return new AppointmentStatusModel()
            {
                AppointmentId = entity.AppointmentId,
                ModifiedBy = entity.ModifiedBy,
                ModifiedDatetime = (DateTime)entity.ModifiedDatetime,
            };
        }
        /*
        public static AppointmentStatusEntity ToEntity(this List<AppointmentStatusModel> models)
        {
            var requests = models.Select(x => new AppointmentStatusEntity(x.StatusType, x.CurrentStatusId,x.c, x.ModifiedBy, x.ModifiedDatetime)).ToList();

            return new AppointmentRequestEntity(models.FirstOrDefault().AppointmentId, requests, true);
        }*/
    }
}
