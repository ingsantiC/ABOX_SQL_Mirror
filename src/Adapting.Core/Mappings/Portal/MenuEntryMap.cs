namespace Adapting.Core.Mappings.Portal
{
    using Common.Culture;
    using Core.Portal;
    using FluentNHibernate.Mapping;

    public class MenuEntryMap : ClassMap<MenuEntry>
    {
        public MenuEntryMap()
        {
            Cache.ReadWrite().Region("Site");

            Id(x => x.Id).GeneratedBy.GuidComb();

            DiscriminateSubClassesOnColumn("entryType");

            Map(x => x.Name).CustomType(typeof(CultureStringUserType)).Column("name").Not.Nullable();
            Map(x => x.Code).Length(255);

            Map(x => x.Active).Not.Nullable();
            Map(x => x.Position).Not.Nullable();
            Map(x => x.Parameters);
            Map(x => x.Target).Length(255);
            Map(x => x.HasFriendlyUrl).Default("0");
            Map(x => x.ShowInSiteMap).Default("1");

            References(x => x.Parent).Not.Update().Not.Insert().Not.LazyLoad();

            HasMany(x => x.ChildEntries).Cascade.All().OrderBy("position").Fetch.Subselect().Table("MenuEntry").KeyColumn("parentId");

            HasManyToMany(x => x.ViewRoles).Table("MenuEntryViewRoles").Fetch.Join().ForeignKeyConstraintNames("menuEntryId", "roleMenuEntryId");
        }
    }

    public class RootMenuEntryMap : SubclassMap<RootMenuEntry>
    {
        public RootMenuEntryMap()
        {
            DiscriminatorValue("Root");
        }
    }

    public class ActionMenuEntryMap : SubclassMap<ActionMenuEntry>
    {
        public ActionMenuEntryMap()
        {
            DiscriminatorValue("Action");

            Map(x => x.ControllerName);
            Map(x => x.ActionName);
            Map(x => x.Module);
            Map(x => x.Url);
            Map(x => x.LinkType).Length(50);
            References(x => x.StaticContent).Not.LazyLoad();
        }
    }
}
