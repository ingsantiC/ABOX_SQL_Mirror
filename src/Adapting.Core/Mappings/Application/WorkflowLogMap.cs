namespace Adapting.Core.Mappings.Application
{
    using Common.Culture;
    using Core.Application;
    using FluentNHibernate.Mapping;

    public class WorkflowLogMap : ClassMap<WorkflowLog>
    {
        public WorkflowLogMap()
        {
            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.TargetId).Not.Nullable();
            Map(x => x.PreviousState).Length(255).Nullable();
            Map(x => x.CurrentState).Length(255).Nullable();
            Map(x => x.DateState).Not.Nullable();
            Map(x => x.TransitionName).Length(255).Nullable();
            Map(x => x.UserName).Length(255).Not.Nullable();
            Map(x => x.Comments).CustomType(typeof(CultureStringUserType)).Column("Comments");
        }
    }
}
