using Adapting.Common.Culture;
using Adapting.Core.Search;
using FluentNHibernate.Mapping;

namespace Adapting.Core.Mappings.Search
{
    public class SavedSearchCategoryMap : ClassMap<SavedSearchCategory>
    {
        public SavedSearchCategoryMap()
        {
            Table("SavedSearchCategories");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Code).Length(50).Not.Nullable();
            Map(x => x.Name).CustomType(typeof (CultureStringUserType)).Column("Name").Not.Nullable();
            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");
            
            HasMany(x => x.SavedSearchs).KeyColumn("SavedSearchCategoryId").KeyNullable();
        }
    }
}