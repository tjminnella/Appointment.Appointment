namespace WorkCare.Appointment.Domain.Entities;

public class BaseEntity
{
    //Todo: Set should be private & create contractor for assigning values DONE TJM
    /*public BaseEntity(string _Id, bool _IsEnabled, string _ModifiedBy, DateTime _ModifiedDateTime)
    {
        this.Id = _Id;
        this.IsEnabled = _IsEnabled;
        this.ModifiedBy = _ModifiedBy;
        this.ModifiedDatetime = _ModifiedDateTime;
    }
    public string? Id { get; private set; }
    public bool? IsEnabled { get; private set; }
    public string? ModifiedBy { get; private set; }
    public DateTime ModifiedDatetime { get; private set; }
    */
    
    public string? Id { get; set; }
    public bool IsEnabled { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime ModifiedDatetime { get; set; }

}

