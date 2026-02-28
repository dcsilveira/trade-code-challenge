using TradeChallenge.Domain.Enums;

namespace TradeChallenge.Domain.Entities
{
    public class Outbox
    {
        public Guid Id { get; private set; }
        public EventType EventType { get; set; }
        public object Payload { get; set; }
        public DateTimeOffset OccuredAt { get; private set; }
        public bool Processed { get; set; }

        public Outbox(EventType eventType, object payload)
        {
            Id = Guid.NewGuid();
            OccuredAt = DateTimeOffset.Now;
            EventType = eventType;
            Payload = payload;
        }
    }

    public class Outbox<TEvent> : Outbox 
    {
        public Outbox(EventType eventType, TEvent payload)
            : base(eventType, payload!)
        {
        }

        public TEvent GetPayload() => (TEvent)this.Payload;
    }
}