namespace Adapting.Core.Mappings.Workflow
{
    using Common.Culture;
    using FluentNHibernate.Mapping;
    using Core.Workflow;

    public class WorkflowMap : ClassMap<Workflow>
    {
        public WorkflowMap()
        {
            Table("Workflows");

            Id(x => x.Id);

            Map(x => x.Name).CustomType(typeof(CultureStringUserType)).Column("Name").Not.Nullable();

            Map(x => x.Code).Not.Nullable();
            Map(x => x.IsAvailable).Not.Nullable();
            Map(x => x.IsFrozen).Not.Nullable();
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.IsProtected).Not.Nullable().Default("false");
            Map(x => x.EntityName).Default("Document").Length(80).Not.Nullable();
            Map(x => x.ExternalReport);
            References(x => x.WorkflowFile).Column("WorkflowFile").Cascade.Delete();

            HasMany(x => x.EntityTypes).Inverse();
        }
    }
}
