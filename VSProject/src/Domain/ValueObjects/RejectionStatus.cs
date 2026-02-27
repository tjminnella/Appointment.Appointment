using CSharpFunctionalExtensions;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;

namespace WorkCare.Appointment.Domain.ValueObjects
{
    public class RejectionStatus : ValueObject
    {
        public RejectionStatus(bool? isRejected, RejectionReason? rejectedReason, string? otherReason)
        {
            IsRejected = isRejected;
            RejectedReason = rejectedReason;
            OtherReason = otherReason;
        }

        public bool? IsRejected { get; private set; }
        public RejectionReason? RejectedReason { get; private set; }
        public string? OtherReason { get; private set; }
        protected override IEnumerable<IComparable> GetEqualityComponents()
        {
            yield return IsRejected;
            yield return RejectedReason;
            yield return OtherReason;
        }
    }
}
