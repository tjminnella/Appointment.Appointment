using System.Collections.ObjectModel;

namespace WorkCare.Appointment.Domain.Entities.AppointmentDocuments
{
    public class RejectionReasonDefinitions
    {
        private static readonly Lazy<RejectionReasonDefinitions> LazyInstance = new(() => new RejectionReasonDefinitions());
        public RejectionReasonDefinitions()
        {
            Illegible = "ILLEGIBLE";
            Incomplete = "INCOMPLETE";
            MissingPages = "MISSING PAGES";
            MissingSignature = "MISSING EMPLOYEE SIGNATURE";
            Other = "OTHER";
            AllDefinitions = new ReadOnlyDictionary<string, string>(new Dictionary<string, string>
            {
                {
                    Illegible, Illegible
                },
                {
                    Incomplete, Incomplete
                },
                {
                    MissingPages, MissingPages
                },
                {
                    MissingSignature, MissingSignature
                },
                {
                    Other, Other
                }
            });
        }
        public ReadOnlyDictionary<string, string> AllDefinitions { get; }
        public string Illegible { get; }
        public string Incomplete { get; }
        public string MissingPages { get; }
        public string MissingSignature { get; }
        public string Other { get; }

        public static RejectionReasonDefinitions Instance => LazyInstance.Value;
    }
}
