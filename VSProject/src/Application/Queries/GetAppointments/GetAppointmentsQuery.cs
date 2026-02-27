using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Queries.GetAppointments
{
    public class GetAppointmentsQuery : IQuery<Task<Result<Maybe<AppointmentsEntity>>>>
    {

        public GetAppointmentsQuery(string queryText, int pageSize, int pageNumber, int pageOffset, string isEnabled, string queryEmployeeId, string queryProviderId, int primaryStatus, int authorizationNumber, string[] employeeIds, string[] appointmentIds, DateTime appointmentStartDate, DateTime appointmentEndDate)
        { 
            QueryText = queryText;
            PageSize = pageSize;
            PageNumber = pageNumber;
            PageOffset = pageOffset;
            IsEnabled = isEnabled;
            QueryEmployeeId = queryEmployeeId;
            QueryProviderId = queryProviderId;
            PrimaryStatus = primaryStatus;
            AuthorizationNumber = authorizationNumber;
            EmployeeIds= employeeIds;
            AppointmentIds = appointmentIds;
            AppointmentStartDate = appointmentStartDate;
            AppointmentEndDate= appointmentEndDate;
        }

        public string QueryText { get; private set; }
        public int PageSize { get; private set; }
        public int PageNumber { get; private set; }
        public int PageOffset { get; private set; }
        public string IsEnabled { get; private set; }
        public string QueryEmployeeId { get; private set; }
        public string QueryProviderId { get; private set; }
        public int PrimaryStatus { get; private set;}
        public int AuthorizationNumber { get; private set; }
        public string[] EmployeeIds { get; private set; }
        public string[] AppointmentIds { get; private set; }
        public DateTime AppointmentStartDate { get;private set; }
        public DateTime AppointmentEndDate { get; private set; }
    }
}
