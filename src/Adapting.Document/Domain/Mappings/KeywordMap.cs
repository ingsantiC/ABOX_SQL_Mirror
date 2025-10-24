namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;
    using Common.Culture;

    public class KeywordMap : ClassMap<Keyword>
    {
        public KeywordMap()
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
