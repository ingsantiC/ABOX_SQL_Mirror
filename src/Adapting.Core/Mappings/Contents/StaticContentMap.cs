namespace Adapting.Core.Mappings.Contents
{
    using Common.Culture;
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class StaticContentMap : ClassMap<StaticContent>
    {
        public StaticContentMap()
        {
            Table("StaticContents");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Name).Length(255);
            Map(x => x.Code).Length(70).Not.Nullable()
                .Unique(); // Se dejan 30 pero el campo es de 70 para añadir el GUID en los autogenerados
            Map(x => x.DateCreated).CustomType("timestamp").Not.Nullable();
            Map(x => x.DateModified).Not.Nullable();
            Map(x => x.OfficialDate);
            Map(x => x.NoInheritPermissions).Not.Nullable().Default("0");
            Map(x => x.Language).Length(5);
            Map(x => x.HasCachedAcl).Not.Nullable().Default("1");
            Map(x => x.IsRemoved).Column("Removed").Not.Nullable().Default("0");
            Map(x => x.RiskLevelInformation).Column("RiskLevelInformation").Length(255).Nullable();
            Map(x => x.MotiveRiskInformation).Column("MotiveRiskInformation").Length(255).Nullable();
            Map(x => x.ExpiryDateRiskInformation).Column("ExpiryDateRiskInformation").Length(255).Nullable();
            Map(x => x.IsAssingPermission).Column("IsAssingPermission").Default("0");
            Map(x => x.IsExecutePermission).Column("IsExecutePermission").Default("0");
            Map(x => x.GlobalDate).Column("GlobalDate").Length(255).Nullable();
            Map(x => x.LocalDate).Column("LocalDate").Length(255).Nullable();
            Map(x => x.TrdVersionId);

            // TODO :: Esto no debe estar sin lazy... pero no hay solución sencilla
            References(x => x.Parent).Column("parentId").Class(typeof (StaticContent)).Nullable().Not.LazyLoad()
                .Fetch.Select();

            HasMany<StaticContent>(x => x.Contents).Inverse().Cascade.All().OrderBy("Name").Table("StaticContents").KeyColumn("ParentId").Fetch.Subselect();

            HasMany(x => x.FieldValues).Cascade.All().KeyColumn("contentId");

            HasMany(x => x._AclEntries).Inverse().Cascade.All().Table("AclCacheEntries").KeyColumn("contentId").ForeignKeyCascadeOnDelete().Cache.ReadWrite();
            HasMany(x => x.Comments).Cascade.Delete().KeyColumn("staticContentId");

            Map(x => x.MetaTitle).CustomType(typeof(CultureStringUserType)).Column("MetaTitle").Nullable().Default("<string default=\"es-ES\"><value lang=\"es-ES\"></value></string>");
            Map(x => x.MetaDescription).CustomType(typeof(CultureStringUserType)).Column("MetaDescription").Nullable().Default("<string default=\"es-ES\"><value lang=\"es-ES\"></value></string>");
            HasMany(x => x.MetaKeyWords).KeyColumn("ContentId").OrderBy("position").Not.Inverse().Cascade.All();
        }
    }
}
