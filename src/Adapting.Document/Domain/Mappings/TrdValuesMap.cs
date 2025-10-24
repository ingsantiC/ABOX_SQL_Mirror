namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class TrdValuesMap : ClassMap<TrdValues>
    {
        public TrdValuesMap()
        {
            Table("TrdValues");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.XmlTrd);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.Entity).Column("Entity");
            References(x => x.TrdVersion).Column("TrdVersionsId");
        }
    }
}
