using Amazon.SimpleSystemsManagement;
using System.Linq;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;
using WorkCare.Appointment.Infrastructure.Model.AppointmentDocument;

namespace WorkCare.Appointment.Infrastructure.Mappers
{
    public static class AppointmentDocumentMapper
    {
        public static AppointmentDocumentModel ToModel(this DocumentEntity entity)
        {
            return new AppointmentDocumentModel()
            {
                Id = entity.Id,
                AppointmentId = entity.AppointmentId,
                DocumentId = entity.DocumentId,
                DocumentTypeId = entity.TypeId,
                DocumentStatusId = entity.DocumentStatusId,
                DocumentTypeSource = entity.TypeSource,
                DocumentEntryDatetime = entity.EntryDatetime,
                ElectronicFormat = entity.ElectronicFormat != null ? entity.ElectronicFormat : null,
                IsEnabled = entity.IsEnabled,
                ModifiedBy = entity.ModifiedBy,
                ModifiedDatetime = (DateTime)entity.ModifiedDatetime,
                IsRequired = (bool)entity.IsRequired,
                IsSecondary = (bool)entity.IsSecondary,
                ReceiptStatus = (bool)entity.ReceiptStatus,
                IsRejected = entity.RejectionStatus.IsRejected,
                RejectionReason = entity.RejectionStatus.RejectedReason != null ? entity.RejectionStatus.RejectedReason.Value : null,
                OtherReason = entity.RejectionStatus.OtherReason,
                RejectionStatusModifiedBy = entity.RejectionStatus.ModifiedBy,
                RejectionStatusModifiedDatetime = entity.RejectionStatus.ModifiedDatetime,
                IsViewableByExternalER = entity.IsViewableByExternalER
            };
        }
        public static AppointmentDocumentEntity ToEntity(this List<AppointmentDocumentModel> models)
        {
            var documents = models.Select(x => new DocumentEntity(x.Id, x.AppointmentId, x.DocumentId, x.DocumentTypeId, x.DocumentStatusId, x.DocumentTypeSource, x.ElectronicFormat,
                x.IsRequired, x.IsSecondary, x.ReceiptStatus, x.DocumentEntryDatetime, true, x.ModifiedBy, x.ModifiedDatetime,
                new RejectionStatusEntity(x.IsRejected, x.RejectionReason != null ? RejectionReason.From(x.RejectionReason) : null,
                x.OtherReason, x.RejectionStatusModifiedBy, x.RejectionStatusModifiedDatetime), x.IsViewableByExternalER)).ToList();

            return new AppointmentDocumentEntity(models.FirstOrDefault().AppointmentId, documents, true);
        }
    }
}
