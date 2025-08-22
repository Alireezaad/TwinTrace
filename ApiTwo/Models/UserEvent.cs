namespace ApiTwo
{
    [Serializable]
    public class UserEvent
    {
        public string UserId { get; set; }
        public string EventSource { get; set; }
        public string EventType { get; set; }
        public string EventData { get; set; }
        public DateTime EventTime { get; set; }

        public override string ToString()
        {
            return $"UserId: {UserId}\r\n EventSource: {EventSource}\r\n EventType: {EventType}\r\n EventData: {EventData}\r\n EventTime: {EventTime}";
        }
    }
}