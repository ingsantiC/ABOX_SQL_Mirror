namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class CaseFolderHolderMap : ClassMap<CaseFolderHolder>
    {
        public CaseFolderHolderMap()
        {
            Table("CaseFolderHolders");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.IsReference).Not.Nullable();
            Map(x => x.DateClassification).Nullable();
            Map(x => x.IsRemove).Column("isRemove").Not.Nullable().Default("0");

            References(x => x.CaseFolderElement);
            References(x => x.Document);
            References(x => x.CaseFolder);

            // Para que NHibernate no incluya en el insert o update, la propiedad
            //CaseFolderElement y se assigne la fecha por default
            DynamicInsert();
            DynamicUpdate();
        }
    }
}
