namespace Adapting.News.Domain
{
    using NHibernate.Type;

    public enum WebPageArea
    {
        None,
        Highlights,
        Contents1,
        Contents2

    }
    public class WebPageAreaType : EnumStringType<WebPageArea>
    {
    }
}
