namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class TrdMap : ClassMap<Trd>
    {
        public TrdMap()
        {
            Table("TRD");

            Id(x => x.Id).GeneratedBy.GuidComb();

            References(x => x.Parent).Column("ParentId").Not.Insert().Not.Update().Not.LazyLoad();
            Map(x => x.Name).Column("Name");
            Map(x => x.Description);
            Map(x => x.Code);
            Map(x => x.EntityTypeRefId);
            Map(x => x.TrdVersionId);
            Map(x => x.EntityRefId);
            Map(x => x.EntityCompressRefId);
            Map(x => x.FolderId);
            Map(x => x.ParentCode);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.AG);
            Map(x => x.AC);
            Map(x => x.F);
            Map(x => x.EL);
            Map(x => x.CT);
            Map(x => x.E);
            Map(x => x.S);
            Map(x => x.MD);
            Map(x => x.Proced).Column("PROCED");
            References(x => x.EntityTypeRef).Column("EntityTypeRefId").Not.Insert().Not.Update();
            HasMany(x => x.Children).Table("TRD").KeyColumn("ParentId").LazyLoad();
        }
    }
}
