namespace WorkCare.Appointment.Application.Common;

public interface ICommandRunner<in TCommand, out TResult> where TCommand : ICommand<TResult>
{
    TResult Execute();
}