namespace FinalProject.Lib;

public record Session
{
    public Session(long Id, string Type, TimeOnly Starts, TimeOnly Ends, int Slots, string Description, long Organizer, DateOnly SessionDate)
    {
        this.Id = Id;
        this.Type = Type;
        this.Starts = Starts;
        this.Ends = Ends;
        this.Slots = Slots;
        this.Description = Description;
        this.Organizer = Organizer;
        this.SessionDate = SessionDate;
    }

    public long Id { get; init; }
    public string Type { get; init; }
    public TimeOnly Starts { get; init; }
    public TimeOnly Ends { get; init; }
    public int Slots { get; set; }
    public string Description { get; init; }
    public long Organizer { get; init; }
    public DateOnly SessionDate { get; init; }

  
}