using Amazon.SimpleSystemsManagement;
using WorkCare.Appointment.Application.Commands.CreateAppointmentDocument;
using WorkCare.Appointment.Application.Commands.DeleteAppointmentDocument;
using WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentDocument;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;
using WorkCare.Appointment.Domain.ValueObjects;
using WorkCare.Appointment.Function.Dtos.AppointmentDocuments;

namespace WorkCare.Employer.Function.Builders
{
    public static class AppointmentDocumentBuild
    {
        public static CreateCommand From(PostAppointmentDocumentDto createDto, string idToken, BaseDto baseDto, string appointmentId)
        {
            List<Document> documents = new();

            if (createDto.Documents != null && createDto.Documents.Any())
            {
                documents = createDto.Documents.Select(x => new Document(x.DocumentId, x.TypeId, x.DocumentStatusId, x.TypeSource, x.ElectronicFormat,
                    x.IsRequired != null ? x.IsRequired : false, x.IsSecondary != null ? x.IsSecondary : false)).ToList();
            }

            return new CreateCommand(appointmentId, documents, baseDto.IsEnabled, baseDto.ModifiedBy, baseDto.ModifiedDatetime, idToken);
        }
        public static DeltaUpdateCommand From(PatchAppointmentDocumentDto updateDto, string idToken, BaseDto baseDto, string appointmentId)
        {
            List<Document> documents = new();

            if (updateDto.Documents != null && updateDto.Documents.Any())
            {
                documents = updateDto.Documents.Select(x => new Document(x.Id, x.DocumentId, x.TypeId,x.DocumentStatusId, x.TypeSource, x.ElectronicFormat,
                    x.IsRequired, x.IsSecondary, x.RejectionStatus != null ? new RejectionStatus(x.RejectionStatus.IsRejected,
                    x.RejectionStatus.RejectedReason != null ? RejectionReason.From(x.RejectionStatus.RejectedReason) : null,
                    x.RejectionStatus.OtherReason) : null, x.IsEnabled != null ? (bool)x.IsEnabled : true)).ToList();
            }

            return new DeltaUpdateCommand(appointmentId, documents, baseDto.IsEnabled, baseDto.ModifiedBy,
                baseDto.ModifiedDatetime, idToken);
        }
        public static DeleteCommand From(string appointmentId, string modifiedBy, DateTime modifiedDatetime, bool isEnabled, string idToken)
        {
            return new DeleteCommand(appointmentId, isEnabled, modifiedBy, modifiedDatetime, idToken);
        }

        public static BaseDto From(string modifiedBy, DateTime modifiedDatetime, bool isEnabled)
        {
            return new BaseDto(isEnabled, modifiedBy, modifiedDatetime);
        }

        public static GetAppointmentDocumentDto ToDto(this AppointmentDocumentEntity response)
        {
            List<GetDocumentDto> documents = response.Documents.Select(x => new GetDocumentDto()
            {
                Id = x.Id,
                DocumentId = x.DocumentId,
                TypeId = x.TypeId,
                DocumentStatusId = x.DocumentStatusId,
                TypeSource = x.TypeSource,
                ElectronicFormat = x.ElectronicFormat != null ? x.ElectronicFormat : null,
                EntryDatetime = x.EntryDatetime != null ? x.EntryDatetime : null,
                IsRequired = x?.IsRequired != null ? x.IsRequired : null,
                IsSecondary = x?.IsSecondary != null ? x.IsSecondary : null,
                ReceiptStatus = x?.ReceiptStatus != null ? x.ReceiptStatus : null,
                IsEnabled = null,
                ModifiedBy = x.ModifiedBy,
                ModifiedDatetime = x?.ModifiedDatetime != null ? x.ModifiedDatetime : null,
                RejectionStatus = new GetRejectionStatus()
                {
                    IsRejected = x?.RejectionStatus?.IsRejected != null ? x.RejectionStatus.IsRejected : null,
                    RejectedReason = x?.RejectionStatus?.RejectedReason != null ? x.RejectionStatus.RejectedReason.Value : null,
                    OtherReason = x?.RejectionStatus?.OtherReason,
                    ModifiedBy = x?.RejectionStatus?.ModifiedBy,
                    ModifiedDatetime = x.RejectionStatus.ModifiedDatetime
                },
                IsViewableByExternalER = x.IsViewableByExternalER
            }).ToList();

            return new GetAppointmentDocumentDto()
            {
                Documents = documents,
                AppointmentId = response.AppointmentId,
                IsEnabled = response.IsEnabled,
            };

        }

    }
}
