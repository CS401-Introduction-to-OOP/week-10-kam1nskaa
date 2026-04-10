namespace week_10_oop;

public class Event
{
    public int MoveNumber { get; set; }
    public string Description { get; set; }

    public enum EventType
    {
       Treasure,
       Trap, 
       Fatality
    }
    public EventType Type { get; set; }
    public int HealthChange { get; set; }
    public int GoldChange { get; set; }
}