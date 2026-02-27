using CSharpFunctionalExtensions;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;

namespace WorkCare.Appointment.Domain.ValueObjects
{
    public class Document : ValueObject
    {
        //used in post operation
        public Document(string? documentId, string typeId, int? documentStatusId, string? typeSource, bool? electronicFormat, bool? isRequired, bool? isSecondary, bool? isViewableByExternalER = false)
        {
            DocumentId = documentId;
            TypeId = typeId;
            DocumentStatusId = documentStatusId;
            TypeSource = typeSource;
            ElectronicFormat = electronicFormat;
            IsRequired = isRequired;
            IsSecondary = isSecondary;
            IsEnabled = true;
            IsViewableByExternalER = isViewableByExternalER.Value;
        }

        //used in patch operation
        public Document(string id, string? documentId, string typeId, int? documentStatusId,  string? typeSource, bool? electronicFormat, bool? isRequired, bool? isSecondary, RejectionStatus? rejectionStatus, bool isEnabled)
        {
            Id = id;
            DocumentId = documentId;
            TypeId = typeId;
            DocumentStatusId = documentStatusId;
            TypeSource = typeSource;
            ElectronicFormat = electronicFormat;
            IsRequired = isRequired;
            IsSecondary = isSecondary;
            RejectionStatus = rejectionStatus;
            IsEnabled = isEnabled;
        }
        public string? Id { get; private set; }
        public string? DocumentId { get; private set; }
        public string TypeId { get; private set; }
        public int? DocumentStatusId { get; set; }
        public string? TypeSource { get; private set; }
        public bool? ElectronicFormat { get; private set; }
        public bool? IsRequired { get; private set; }
        public bool? IsSecondary { get; private set; }
        public RejectionStatus? RejectionStatus { get; private set; }
        public bool IsEnabled { get; private set; }
        public bool IsViewableByExternalER { get; private set; }
        protected override IEnumerable<IComparable> GetEqualityComponents()
        {
            yield return DocumentId;
            yield return TypeId;
            yield return DocumentStatusId;
            yield return TypeSource;
            yield return ElectronicFormat;
            yield return IsRequired; 
            yield return IsSecondary;
            yield return RejectionStatus;
        }
    }
}
