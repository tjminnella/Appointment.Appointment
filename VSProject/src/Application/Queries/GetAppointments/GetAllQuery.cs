using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Queries.GetAppointments
{
    public class GetAllQuery : IQuery<Task<Result<Maybe<AppointmentsEntity>>>>
    {

        public GetAllQuery(string queryText, int pageSize, int pageNumber, int pageOffset, string isEnabled)
        {
            QueryText = queryText;
            PageSize = pageSize;
            PageNumber = pageNumber;
            PageOffset = pageOffset;
            IsEnabled = isEnabled;
        }

        public string QueryText { get; private set; }
        public int PageSize { get; private set; }
        public int PageNumber { get; private set; }
        public int PageOffset { get; private set; }
        public string IsEnabled { get; private set; }
    }
}
