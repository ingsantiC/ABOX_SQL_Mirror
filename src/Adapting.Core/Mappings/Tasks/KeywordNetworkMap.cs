namespace Adapting.Core.Tasks.Mappings
{
    using FluentNHibernate.Mapping;
    using Common.Culture;
    using Adapting.Core.Contents;

    public class KeywordNetworkkMap : ClassMap<KeywordNetwork>
    {
        public KeywordNetworkkMap()
        {
            Table("Keywords");

            Id(x => x.Id).GeneratedBy.GuidComb();
            Map(x => x.Code).Not.Nullable();
            Map(x => x.Name).Not.Nullable();
            Map(x => x.DateCreated);
            Map(x => x.DateModified);

            Map(x => x.Definition).CustomType(typeof(CultureStringUserType)).Column("Definition");
            Map(x => x.Word).CustomType(typeof(CultureStringUserType)).Column("Word");
            Map(x => x.EntityTypeFilter);

        }
    }
}
