using System.Collections.ObjectModel;

namespace WorkCare.Appointment.Domain.Entities.AppointmentRequests
{
    public class AppointmentRequestEntity
    {
        private List<RequestEntity> _requests;
        public AppointmentRequestEntity(string appointmentId, List<RequestEntity> requests, bool isEnabled)
        {
            AppointmentId = appointmentId;
            IsEnabled = isEnabled;
            _requests = new List<RequestEntity>();
            _requests.AddRange(requests);
        }
        public string AppointmentId { get; private set; }
        public IReadOnlyCollection<RequestEntity> Requests => new ReadOnlyCollection<RequestEntity>(_requests);
        public bool IsEnabled { get; private set; }
    }
}
