using WorkCare  .Appointment.Application.Interfaces;
using WorkCare.Appointment.Infrastructure.Data;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;
using CSharpFunctionalExtensions;
using WorkCare.Appointment.Infrastructure.Mappers;
using WorkCare.Appointment.Infrastructure.Model.AppointmentRequest;
using WorkCare.Appointment.Domain.Entities;
using Amazon.SimpleSystemsManagement.Model;

namespace WorkCare.Appointment.Infrastructure.Repositories
{
    public class AppointmentRequestRepository : IAppointmentRequestRepository
    {
        private readonly ILogger<AppointmentRequestRepository> _logger;
        private readonly IIdentificationService _identificationService;
        private readonly AppointmentDB _db;
        private readonly IJsonService _jsonService;

        public AppointmentRequestRepository(ILogger<AppointmentRequestRepository> logger, AppointmentDB appointmentDB, IIdentificationService identificationService, IJsonService jsonService)
        {
            _logger = logger;
            _db = appointmentDB;
            _identificationService = identificationService;
            _jsonService = jsonService;
        }
        #region Commands
        public async Task<string> CreateAsync(RequestEntity entity)
        {

            _logger.LogInformation("IN THE CREATE ASYNC");
            try
            {
                string sql = @"INSERT INTO Appointments_InformationRequests
                                (InformationRequestID,
                                AppointmentID,
                                RequesterEmployeeId,
                                RequestDate,
                                IsRequestOpen,
                                InformationRequestType,
                                ContactStatus,
                                Note,
                                RequestedByEmployeeID,
                                ContactDate,
                                ContactorEmployeeID,
                                IsEnabled,
                                ModifiedBy,
                                ModifiedDatetime
                                )
                                VALUES
                                (@Id,
                                @AppointmentId,
                                @RequesterEmployeeId,
                                @RequestDate,
                                @IsRequestOpen,
                                @InformationRequestType,
                                @ContactStatus,
                                @Note,
                                @RequestedByEmployeeId,
                                @ContactDate,
                                @ContactorEmployeeId,
                                @IsEnabled,
                                @ModifiedBy,
                                @ModifiedDatetime);";

                _db.BeginTransaction();
                var appointmentRequestModel = entity.ToModel();
                _logger.LogInformation("DONE TRANSACTION");
                //_logger.LogInformation($"CreateEmployer(): EmployerModel(afterMapping) : {JsonSerializer.Serialize(employermodel)}");

                if (appointmentRequestModel == null)
                {
                    throw new Exception("Employer mapping(Create) failed in infrastructure ...");
                }
                var rowsAffected = await _db.ExecuteAsync(sql, appointmentRequestModel);

                _logger.LogInformation($"CreateAppointmentRequest(): AppointmentId(afterinsertion) : {entity.AppointmentId}");

                if (rowsAffected <= 0 || string.IsNullOrWhiteSpace(entity.AppointmentId))
                {
                    throw new Exception("Failed to create new record");
                }
                _db.CommitTransaction();
                return entity.AppointmentId;
            }
            catch (Exception)
            {
                _db.RollbackTransaction();
                throw;
            }
        }
      
        public async Task<Maybe<Domain.Entities.AppointmentRequests.AppointmentRequestEntity>> GetbyIdAsync(string id, string isEnabled)
        {
            try
            {
                string sql = @"SELECT InformationRequestID as Id,
                                AppointmentID,
                                RequesterEmployeeId,
                                RequestDate,
                                IsRequestOpen,
                                InformationRequestType,
                                ContactStatus,
                                Note,
                                RequestedByEmployeeID,
                                ContactDate,
                                ContactorEmployeeID,
                                IsEnabled,
                                ModifiedBy,
                                ModifiedDatetime
                                FROM Appointments_InformationRequests
                                WHERE AppointmentID = @AppointmentId
                                AND ((@IsEnabled = 'enabled' AND IsEnabled = TRUE) OR
                                    (@IsEnabled = 'disabled' AND IsEnabled = FALSE) OR
                                    (@IsEnabled = 'all'));";
                
                
                var appointmentDocs = (List<AppointmentRequestModel>)await _db.QueryAsync<AppointmentRequestModel>(sql, new { AppointmentId = id, IsEnabled = isEnabled });
                if (appointmentDocs == null || !appointmentDocs.Any())
                {
                    return Maybe.None;
                }
                var appointmentRequestEntity = appointmentDocs.ToEntity();
                return appointmentRequestEntity;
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
        public async Task<Result<string>> PatchUpdateAsync(RequestEntity entity)
        {
            try
            {

                _logger.LogInformation($"Patch {entity.RequestedByEmployeeId}");

                string sql = @"UPDATE Appointments_InformationRequests
                                SET
                                RequesterEmployeeID = IFNULL(@RequesterEmployeeId, RequesterEmployeeId),
                                RequestDate = IFNULL(@RequestDate, RequestDate),
                                IsRequestOpen = IFNULL(@IsRequestOpen, IsRequestOpen),
                                InformationRequestType = IFNULL(@InformationRequestType, InformationRequestType),
                                ContactStatus = IFNULL(@ContactStatus, ContactStatus),
                                Note = IFNULL(@Note, Note),
                                RequestedByEmployeeID = IFNULL(@RequestedByEmployeeId, RequestedByEmployeeId),
                                ContactDate = IFNULL(@ContactDate, ContactDate),
                                ContactorEmployeeID = IFNULL(@ContactorEmployeeId, ContactorEmployeeId),
                                IsEnabled = @IsEnabled,
                                ModifiedBy = @ModifiedBy,
                                ModifiedDatetime = @ModifiedDatetime
                                WHERE InformationRequestID = @Id";

                var requestModel = entity.ToModel();
                var rowsAffected = await _db.ExecuteAsync(sql, requestModel);

                _logger.LogInformation($"PatchUpdateAsynct(): AppointmentId(afterinsertion) : {entity.AppointmentId}");

                if (rowsAffected <= 0 || string.IsNullOrWhiteSpace(entity.AppointmentId))
                {
                    throw new Exception("Failed to update the record");
                }
                return Result.Success(entity.AppointmentId);
            }
            catch (Exception)
            {
                _db.RollbackTransaction();
                throw;
            }
        }

        public async Task<string> DeleteAsync(string? requestId, bool? isEnabled, string? modifiedBy, DateTime? modifiedDatetime)
        {
            try
            {
                string sql = @"SET
                                  @InformationRequestId = (SELECT IFNULL((
                                    SELECT DISTINCT InformationRequestID 
                                    FROM
                                       Appointments_InformationRequests
                                    WHERE
                                       InformationRequestID = @Id 
                                       AND IsEnabled = true), null));

                            UPDATE Appointments_InformationRequests
                                SET IsEnabled = @Disabled,
                                    ModifiedBy = @UserId,
                                    ModifiedDatetime = @ModifiedDatetime
                                WHERE InformationRequestId = @InformationRequestId;

                            SELECT DISTINCT AppointmentID FROM Appointments_InformationRequests WHERE InformationRequestID = @InformationRequestId;";

                return await _db.ExecuteScalarAsync<string>(sql, new
                {
                    Id = requestId,
                    UserId = modifiedBy,
                    ModifiedDatetime = modifiedDatetime,
                    Disabled = isEnabled
                });
            }
            catch (Exception)
            {

                throw;
            }
        }

        #endregion

    }
}

