namespace Adapting.Mailing.Helpers
{
    using Common.Messaging;

    public class SentMailInfo
    {
        public ISingleAddress Address { get; set; }
        public bool Sent { get; set; }
    }
}
