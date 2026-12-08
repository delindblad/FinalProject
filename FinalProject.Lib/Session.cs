namespace FinalProject.Lib;

public record Session(long Id, string Type, TimeOnly Starts, TimeOnly Ends, int Slots, string Description, long Organizer, DateOnly Sessiondate);