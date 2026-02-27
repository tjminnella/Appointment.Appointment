namespace WorkCare.Appointment.Domain.ValueObjects
{
    public class PagedData<T>
    {
        public PagedData(long totalCount, IEnumerable<T> data)
        {
            TotalCount = totalCount;

            Data = new List<T>();

            if (data != null)
            {
                Data = data;
            }
        }

        public PagedData()
        {
            Data = new List<T>();
        }
        public long TotalCount { get; set; }
        public IEnumerable<T> Data { get; set; }
    }
}
