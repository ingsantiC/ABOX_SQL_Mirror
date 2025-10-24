namespace Adapting.Core.Mappings.Portal
{
    using Common.Culture;
    using Core.Portal;
    using FluentNHibernate.Mapping;

    public class MenuMap : ClassMap<Menu>
    {
        public MenuMap()
        {
            Cache.ReadWrite().Region("Site");

            Id(x => x.Id);

            Map(x => x.Code).Length(255).Not.Nullable();
            Map(x => x.Position).Not.Nullable();
            Map(x => x.Name).CustomType(typeof(CultureStringUserType)).Column("name").Not.Nullable();
                       
            Map(x => x.DefaultRoute).Length(255);
            Map(x => x.DefaultRouteTarget).Length(255);
            Map(x => x.ModuleName).Length(255).Not.Nullable();
            Map(x => x.ShowInSiteMap).Default("1");

            References(x => x.RootEntry).Not.LazyLoad().Column("root").Cascade.All();
            References(x => x.SiteView);
            References(x => x.StaticContent).Not.LazyLoad();

            HasManyToMany(x => x.ViewRoles).Table("MenuViewRoles").Fetch.Join().ForeignKeyConstraintNames("FK_Menu_MenuViewRoles", "FK_Role_MenuViewRoles");}
    }
}
