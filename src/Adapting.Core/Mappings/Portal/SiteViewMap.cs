namespace Adapting.Core.Mappings.Portal
{
    using Common.Culture;
    using Core.Portal;
    using FluentNHibernate.Mapping;

    public class SiteViewMap : ClassMap<SiteView>
    {
        public SiteViewMap()
        {
            Cache.NonStrictReadWrite().Region("Site");
            Id(x => x.Id);
            Map(x => x.Name).Length(255).Not.Nullable();
            Map(x => x.Theme).Length(255);
            Map(x => x.Domain).Length(255).Not.Nullable();
            Map(x => x.DefaultRoute).Length(255);
            Map(x => x.DefaultLanguage).Length(5);
            Map(x => x.Languages).Length(255);
            Map(x => x.IsDefault).Not.Nullable();
            Map(x => x.IsProtected).Not.Nullable();
            Map(x => x.DateCreated).Not.Nullable();
            Map(x => x.DateModified).Not.Nullable();
            HasManyToMany(x => x.Roles).Table("RolesSiteViews").ParentKeyColumn("siteViewId");
            // Es muy muy importante que no sea lazy para evitar #599
            HasMany(x => x.Menus).KeyColumn("siteViewId").Not.LazyLoad().Cascade.All().OrderBy("position").Cache.ReadWrite().Region("Site");
            References(x => x.Logo).Nullable();
            References(x => x.NotFoundImage).Nullable();
            Map(x => x.MetaTitle).CustomType(typeof(CultureStringUserType)).Column("Title").Nullable().Default("<string default=\"es-ES\"><value lang=\"es-ES\"></value></string>");
            Map(x => x.MetaDescription).CustomType(typeof(CultureStringUserType)).Column("Description").Nullable().Default("<string default=\"es-ES\"><value lang=\"es-ES\"></value></string>");
            HasMany(x => x.MetaKeyWords).KeyColumn("SiteId").OrderBy("position").Not.Inverse().Cascade.All();
        }
    }
}
