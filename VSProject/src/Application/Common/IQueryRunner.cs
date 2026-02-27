namespace WorkCare.Appointment.Application.Common;

public interface IQueryRunner<in TQuery, out TResponse> where TQuery : IQuery<TResponse>
{
    TResponse Get();
}