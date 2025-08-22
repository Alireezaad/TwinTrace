namespace ApiTwo;

public class ProcessedEvent
{
    public UserEvent UserEvent { get; set; }
    public string Status { get; set; }
    public DateTime ProcessedAt { get; set; }

    public override string ToString()
    {
        return $"UserEvent: {UserEvent}\r\n Status: {Status}\r\n ProcessedAt: {ProcessedAt}";
    }
}