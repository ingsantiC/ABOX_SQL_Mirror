namespace Adapting.Core.Mappings.Application
{
    using Core.Application;
    using FluentNHibernate.Mapping;

    public class StaticContentLogMap : ClassMap<StaticContentLog>
    {
        public StaticContentLogMap()
        {
            Id(x => x.Id);
            
            References(x => x.User);
            References(x => x.StaticContent).Not.LazyLoad();

            Map(x => x.Date);
            Map(x => x.Ip).Length(255);

            Map(x => x.Target).Length(255).Not.Nullable().Default("Adapting.Document.Domain.Document, Adapting.Document");

            Map(x => x.Module).Length(255).Not.Nullable().Default("document");
        }
    }
}
