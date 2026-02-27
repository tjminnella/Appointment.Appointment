using System.Collections.ObjectModel;

namespace WorkCare.Appointment.Domain.Entities.AppointmentDocuments
{
    public class AppointmentDocumentEntity
    {
        private List<DocumentEntity> _documents;
        public AppointmentDocumentEntity(string appointmentId, List<DocumentEntity> documents, bool isEnabled)
        {
            AppointmentId = appointmentId;
            IsEnabled = isEnabled;
            _documents = new List<DocumentEntity>();
            _documents.AddRange(documents);
        }
        public string AppointmentId { get; private set; }
        public IReadOnlyCollection<DocumentEntity> Documents => new ReadOnlyCollection<DocumentEntity>(_documents);
        public bool IsEnabled { get; private set; }
    }
}
