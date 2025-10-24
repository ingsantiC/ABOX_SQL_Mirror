namespace Adapting.Core.Mappings.Tasks
{
    using Common.Culture;
    using Core.Tasks;
    using FluentNHibernate.Mapping;

    public class TaskCategoryMap : ClassMap<TaskCategory>
    {
        public TaskCategoryMap()
        {
            Table("TaskCategories");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Code).Length(50).Not.Nullable();
            Map(x => x.Name).CustomType(typeof (CultureStringUserType)).Column("Name").Not.Nullable();
            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");

            
            HasMany(x => x.Tasks).KeyColumn("CategoryId").KeyNullable();
        }
    }
}
