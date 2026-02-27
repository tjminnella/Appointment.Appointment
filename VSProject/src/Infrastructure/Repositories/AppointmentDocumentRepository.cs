using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Infrastructure.Data;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;
using CSharpFunctionalExtensions;
using WorkCare.Appointment.Infrastructure.Mappers;
using WorkCare.Appointment.Infrastructure.Model.AppointmentDocument;

namespace WorkCare.Appointment.Infrastructure.Repositories
{
    public class AppointmentDocumentRepository : IAppointmentDocumentRepository
    {
        private readonly ILogger<AppointmentDocumentRepository> _logger;
        private readonly IIdentificationService _identificationService;
        private readonly AppointmentDB _db;
        private readonly IJsonService _jsonService;

        public AppointmentDocumentRepository(ILogger<AppointmentDocumentRepository> logger, AppointmentDB appointmentDB, IIdentificationService identificationService, IJsonService jsonService)
        {
            _logger = logger;
            _db = appointmentDB;
            _identificationService = identificationService;
            _jsonService = jsonService;
        }
        #region Commands
        public async Task<string> CreateAsync(DocumentEntity entity)
        {
            try
            {
                string sql = @"INSERT INTO Appointments_DocumentsDocumentTypes
                                (Appointment_DocumentDocumentTypeID,
                                 DocumentID,
                                 DocumentTypeID,
                                 AppointmentID,
                                 ElectronicFormat,
                                 DocumentEntryDatetime,
                                 DocumentStatusId,
                                 DocumentTypeSource,
                                 IsEnabled,
                                 ModifiedBy,
                                 ModifiedDatetime,
                                 IsRequired,
                                 IsSecondary,   
                                 ReceiptStatus,
                                 IsRejected,
                                 IsViewableByExternalER,
                                 RejectionStatusModifiedBy,
                                 RejectionStatusModifiedDatetime
                                )
                                VALUES
                                (@Id,
                                 @DocumentId,
                                 @DocumentTypeId,
                                 @AppointmentId,
                                 @ElectronicFormat,
                                 @DocumentEntryDatetime,
                                 @DocumentStatusId,
                                 @DocumentTypeSource,
                                 @IsEnabled,
                                 @ModifiedBy,
                                 @ModifiedDatetime,
                                 @IsRequired,
                                 @IsSecondary,
                                 @ReceiptStatus,
                                 @IsRejected,
                                 @IsViewableByExternalER,
                                 @RejectionStatusModifiedBy,
                                 @RejectionStatusModifiedDatetime);";

                _db.BeginTransaction();
                var appointmentDocumentModel = entity.ToModel();

                //_logger.LogInformation($"CreateEmployer(): EmployerModel(afterMapping) : {JsonSerializer.Serialize(employermodel)}");

                if (appointmentDocumentModel == null)
                {
                    throw new Exception("Employer mapping(Create) failed in infrastructure ...");
                }
                //var appointmentId = await _db.ExecuteScalarAsync<string>(sql, appointmentDocumentModel);
                var rowsAffected = await _db.ExecuteAsync(sql, appointmentDocumentModel);

                _logger.LogInformation($"CreateAppointmentDocument(): AppointmentId(afterinsertion) : {entity.AppointmentId}");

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
        public async Task<string> DeleteAsync(string appointmentId, bool isEnabled, string modifiedBy, DateTime modifiedDatetime)
        {
            try
            {
                string sql = @"SET
                                  @AppointmentId = (SELECT IFNULL((
                                    SELECT DISTINCT AppointmentID 
                                    FROM
                                       Appointments_DocumentsDocumentTypes 
                                    WHERE
                                       AppointmentID = @Id 
                                       AND IsEnabled = true), null));

                            UPDATE Appointments_DocumentsDocumentTypes
                                SET IsEnabled = @Disabled,
                                    ModifiedBy = @UserId,
                                    ModifiedDatetime = @ModifiedDatetime
                                WHERE AppointmentID= @AppointmentId;

                            SELECT DISTINCT AppointmentID FROM Appointments_DocumentsDocumentTypes WHERE AppointmentID = @AppointmentId;";

                return await _db.ExecuteScalarAsync<string>(sql, new
                {
                    Id = appointmentId,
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
        public async Task<Maybe<AppointmentDocumentEntity>> GetbyIdAsync(string id)
        {
            try
            {
                string sql = @"SELECT Appointment_DocumentDocumentTypeID as Id,
                                    DocumentID,
                                    DocumentTypeID,
                                    AppointmentID,
                                    ElectronicFormat,
                                    DocumentEntryDatetime,
                                    DocumentStatusId,
                                    DocumentTypeSource,
                                    IsEnabled,
                                    ModifiedBy,
                                    ModifiedDatetime,
                                    IsRequired,
                                    IsSecondary,
                                    ReceiptStatus,
                                    IsRejected,
                                    RejectionReason,
                                    OtherReason,
                                    IsViewableByExternalER,
                                    RejectionStatusModifiedBy,
                                    RejectionStatusModifiedDatetime
                                FROM Appointments_DocumentsDocumentTypes
                                WHERE AppointmentID = @AppointmentId AND IsEnabled = @IsEnabled;";
                var appointmentDocs = (List<AppointmentDocumentModel>)await _db.QueryAsync<AppointmentDocumentModel>(sql, new { AppointmentId = id, IsEnabled = true });
                if (appointmentDocs == null || !appointmentDocs.Any())
                {
                    return Maybe.None;
                }
                var appointmentDocumentEntity = appointmentDocs.ToEntity();
                return appointmentDocumentEntity;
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
                string sql = @"SELECT COUNT(AppointmentID) FROM Appointments_DocumentsDocumentTypes WHERE AppointmentID = @AppointmentId AND IsEnabled = true;";

                var count = await _db.ExecuteScalarAsync<int>(sql, new { AppointmentId = id });
                return Result.Success(count > 0);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Result<string>> PatchUpdateAsync(DocumentEntity entity)
        {
            try
            {
                string sql = @"UPDATE Appointments_DocumentsDocumentTypes
                                SET
                                    Appointment_DocumentDocumentTypeID = IFNULL(@Id, Appointment_DocumentDocumentTypeID),
                                    DocumentID = IFNULL(@DocumentID, DocumentID),
                                    DocumentTypeID = IFNULL(@DocumentTypeID, DocumentTypeID),
                                    AppointmentID = IFNULL(@AppointmentID, AppointmentID),
                                    ElectronicFormat = IFNULL(@ElectronicFormat, ElectronicFormat),
                                    DocumentEntryDatetime = IFNULL(@DocumentEntryDatetime, DocumentEntryDatetime),
                                    DocumentStatusId = IFNULL(@DocumentStatusId, DocumentStatusId),
                                    DocumentTypeSource = IFNULL(@DocumentTypeSource, DocumentTypeSource),
                                    IsEnabled = @IsEnabled,
                                    ModifiedBy = @ModifiedBy,
                                    ModifiedDatetime = @ModifiedDatetime,
                                    IsRequired = IFNULL(@IsRequired, IsRequired),
                                    IsSecondary = IFNULL(@IsSecondary, IsSecondary),
                                    ReceiptStatus = IFNULL(@ReceiptStatus, ReceiptStatus),
                                    IsRejected = IFNULL(@IsRejected, IsRejected),
                                    IsViewableByExternalER = IFNULL(@IsViewableByExternalER, IsViewableByExternalER),
                                    RejectionReason = @RejectionReason,
                                    OtherReason = @OtherReason,
                                    RejectionStatusModifiedBy = @RejectionStatusModifiedBy,
                                    RejectionStatusModifiedDatetime = @RejectionStatusModifiedDatetime
                                WHERE Appointment_DocumentDocumentTypeID = @Id AND IsEnabled = true";

                var appointmentDocumentModel = entity.ToModel();
                var rowsAffected = await _db.ExecuteAsync(sql, appointmentDocumentModel);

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
        public async Task DisableAppointmentDocuments(string id, string modifiedBy, DateTime modifiedDatetime)
        {
            string sql = @"UPDATE Appointments_DocumentsDocumentTypes SET 
                                    IsEnabled = false,
                                    ModifiedBy = @ModifiedBy,
                                    ModifiedDatetime = @ModifiedDatetime
                                  WHERE Appointment_DocumentDocumentTypeID = @Id AND IsEnabled = true";
            await _db.ExecuteAsync(sql, new
            {
                Id = id,
                ModifiedBy = modifiedBy,
                ModifiedDatetime = modifiedDatetime
            });
        }
        private async Task CreateAppointmentDocuments(AppointmentDocumentModel model)
        {
            if (model != null)
            {
                //foreach (var industryCode in industryCodes)
                //{
                string sql = @"INSERT INTO Appointments_DocumentsDocumentTypes
                                (Appointment_DocumentDocumentTypeID
                                 DocumentID,
                                 DocumentTypeID,
                                 AppointmentID,
                                 ElectronicFormat,
                                 DocumentEntryDatetime,
                                 DocumentStatusId,
                                 DocumentTypeSource,
                                 IsEnabled,
                                 ModifiedBy,
                                 ModifiedDatetime,
                                 IsRequired,
                                 IsSecondary,
                                 ReceiptStatus,
                                 IsRejected,
                                 RejectionReason,
                                 OtherReason,
                                 RejectionStatusModifiedBy,
                                 RejectionStatusModifiedDatetime)
                                VALUES
                                (@Id,
                                 @DocumentId,
                                 @DocumentTypeId,
                                 @AppointmentId,
                                 @ElectronicFormat,
                                 @DocumentEntryDatetime,
                                 @DocumentStatusId,
                                 @DocumentTypeSource,
                                 @IsEnabled,
                                 @ModifiedBy,
                                 @ModifiedDatetime,
                                 @IsRequired,
                                 @IsSecondary,
                                 @ReceiptStatus,
                                 @IsRejected,
                                 @RejectionReason,
                                 @OtherReason,
                                 @RejectionStatusModifiedBy,
                                 @RejectionStatusModifiedDatetime);";
                var rowsAffected = await _db.ExecuteAsync(sql, model);

                if (rowsAffected <= 0)
                {
                    throw new Exception("Failed to create new record through patch operation");
                }
                //}
            }
        }

        #endregion

    }
}

