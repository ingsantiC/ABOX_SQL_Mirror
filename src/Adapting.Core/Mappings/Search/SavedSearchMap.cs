namespace Adapting.Core.Mappings.Search
{
    using Core.Membership;
    using Core.Search;
    using FluentNHibernate.Mapping;

    public class SavedSearchMap : ClassMap<SavedSearch>
    {
        public SavedSearchMap()
        {
            Table("SavedSearches");
            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Name).Not.Nullable();
            Map(x => x.Code).Length(255);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);


            References(x => x.User).Not.Nullable();
            Map(x => x.ModuleName);
            Map(x => x.EntityName);
            Map(x => x.Operator);
            Map(x => x.SearchUrl).Not.Nullable();

            References(x => x.SavedSearchCategory);

            HasManyToMany<Role>(x => x.ViewRoles).Table("SavedSearchesViewRoles").ForeignKeyConstraintNames("searchId", "roleId");
            HasManyToMany<Role>(x => x.EditRoles).Table("SavedSearchesEditRoles").ForeignKeyConstraintNames("searchId", "roleId");
        }
    }
}
