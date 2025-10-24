namespace Adapting.Mailing.Domain
{
    using NHibernate.Type;

    public enum MailingArea
    {
        None,
        Highlights,
        Contents1,
        Contents2,
        Contents3,
        Contents4,
        Contents5
    }
    public class MailingAreaType : EnumStringType<MailingArea>
    {
    }

}
