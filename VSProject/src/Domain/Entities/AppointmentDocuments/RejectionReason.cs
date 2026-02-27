using CSharpFunctionalExtensions;

namespace WorkCare.Appointment.Domain.Entities.AppointmentDocuments
{
    public class RejectionReason : ValueObject
    {
        public RejectionReason(string? value)
        {
            if (value == null)
                throw new ApplicationException("rejection reason can't be null here");
            string checkedValue = value.Trim().ToUpperInvariant();
            IEnumerable<string> allAllowed = RejectionReasonDefinitions.Instance.AllDefinitions.Select(v => v.Key);
            if (!allAllowed.Contains(checkedValue))
            {
                throw new ApplicationException($"Value for RejectionReason: [{checkedValue}] is invalid.");
            }
            Value = checkedValue;
        }
        public string? Value { get; }
        protected override IEnumerable<IComparable> GetEqualityComponents()
        {
            yield return Value;
        }
        public static RejectionReason From(string? value) => new(value);
        public static RejectionReason Illegible => new(RejectionReasonDefinitions.Instance.Illegible);
        public static RejectionReason Incomplete => new(RejectionReasonDefinitions.Instance.Incomplete);
        public static RejectionReason MissingPages => new(RejectionReasonDefinitions.Instance.MissingPages);
        public static RejectionReason MissingSignature => new(RejectionReasonDefinitions.Instance.MissingSignature);
        public static RejectionReason Other => new(RejectionReasonDefinitions.Instance.Other);
    }
}
