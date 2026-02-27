namespace WorkCare.Appointment.Domain.Entities.AppointmentDocuments
{
    public class RejectionStatusEntity
    {
        public RejectionStatusEntity(bool isRejected, RejectionReason? rejectedReason, string otherReason, string modifiedBy, DateTime modifiedDatetime)
        {
            IsRejected = isRejected;
            RejectedReason = rejectedReason;
            OtherReason = otherReason;
            ModifiedBy = modifiedBy;
            ModifiedDatetime = modifiedDatetime;
        }
        public bool IsRejected { get; private set; }
        public RejectionReason? RejectedReason { get; private set; }
        public string OtherReason { get; private set; }
        public string ModifiedBy { get; private set; }
        public DateTime ModifiedDatetime { get; private set; }

        public void SetChangeTracking(string modfiedBy, DateTime modifiedDatetime)
        {
            ModifiedBy = modfiedBy;
            ModifiedDatetime = modifiedDatetime;
        }
        public void DisableRejectionStatus()
        {
            IsRejected = false;
            RejectedReason = null;
            OtherReason = null;
        }
        public void EmptyOtherReason()
        {
            OtherReason = null;
        }
    }

}
