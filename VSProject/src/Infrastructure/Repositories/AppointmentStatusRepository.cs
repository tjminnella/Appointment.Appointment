using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Infrastructure.Data;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Domain.Entities.AppointmentStatus;
using CSharpFunctionalExtensions;
using WorkCare.Appointment.Infrastructure.Mappers;
using WorkCare.Appointment.Infrastructure.Model.AppointmentStatus;
using WorkCare.Appointment.Domain.Entities;
using Amazon.SimpleSystemsManagement.Model;

namespace WorkCare.Appointment.Infrastructure.Repositories
{
    public class AppointmentStatusRepository : IAppointmentStatusRepository
    {
        private readonly ILogger<AppointmentStatusRepository> _logger;
        private readonly IIdentificationService _identificationService;
        private readonly AppointmentDB _db;
        private readonly IJsonService _jsonService;

        public AppointmentStatusRepository(ILogger<AppointmentStatusRepository> logger, AppointmentDB appointmentDB, IIdentificationService identificationService, IJsonService jsonService)
        {
            _logger = logger;
            _db = appointmentDB;
            _identificationService = identificationService;
            _jsonService = jsonService;
        }
        #region Commands
        public async Task<Maybe<List<AppointmentStatusEntity>>> GetbyIdAsync(string appointmentId, string statusType)
        {
            try
            {
                List<AppointmentStatusEntity> response = new List<AppointmentStatusEntity>(); ;
            
                string sql = @"SELECT InformationRequestID as Id,
                                AppointmentID,
                                StatusType,
                                CurrentStatusId,
                                NewStatusId,
                                ModifiedBy,
                                ModifiedDatetime
                                FROM Appointment_PrimaryStatusChanges
                                WHERE AppointmentID = @AppointmentId
                                ;";
                if (statusType != "all")
                {
                    sql = $"{sql} AND StatusType = @StatusType";
                }

                var appointmentStatus = (List<AppointmentStatusModel>)await _db.QueryAsync<AppointmentStatusModel>(sql, new { AppointmentId = appointmentId, StatusType = statusType });
                if (appointmentStatus == null || !appointmentStatus.Any())
                {
                    return Maybe.None;
                }

                var primaryList = (List<PrimaryStatusModel>)await _db.QueryAsync<PrimaryStatusModel>("SELECT PrimaryStatusId, PrimaryStatus FROM Appointment_PrimaryStatus;");
                var secondaryList = (List<SecondaryStatusModel>)await _db.QueryAsync<SecondaryStatusModel>("SELECT SecondaryStatusId, PrimaryStatusId, SecondaryStatus FROM Appointment_SecondaryStatus;");

                foreach (var status in  appointmentStatus) {
                    var currentStatus = string.Empty;
                    var newStatus = string.Empty;
                    if(status.StatusType?.ToLower() == "primary") 
                    {
                        currentStatus = primaryList?.FirstOrDefault(x => status.CurrentStatusId == x.PrimaryStatusId)?.PrimaryStatus; ;
                        newStatus = primaryList?.FirstOrDefault(x => status.NewStatusId == x.PrimaryStatusId)?.PrimaryStatus; ;
                    }
                    if(status.StatusType?.ToLower() == "secondary")
                    {
                        currentStatus = secondaryList?.FirstOrDefault(x => status.CurrentStatusId == x.SecondaryStatusId)?.SecondaryStatus; ;
                        newStatus = secondaryList?.FirstOrDefault(x => status.NewStatusId == x.SecondaryStatusId)?.SecondaryStatus; ;
                    }
                    var statusEntity = new AppointmentStatusEntity(status.StatusType, status.CurrentStatusId, currentStatus, status.NewStatusId, newStatus, status.ModifiedBy, status.ModifiedDatetime);                    
                    response.Add(statusEntity);
                }
                
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Result<bool>> IsExistAsync(string id)
        {
            try
            {
                string sql = @"SELECT COUNT(AppointmentID) FROM Appointments WHERE AppointmentID = @AppointmentId AND IsEnabled = true;";

                var count = await _db.ExecuteScalarAsync<int>(sql, new { AppointmentId = id });
                return Result.Success(count > 0);
            }
            catch (Exception)
            {
                throw;
            }
        }


        #endregion

    }
}

