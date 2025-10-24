namespace Adapting.Core.Mappings.ImporterLog
{
    using Adapting.Core.ImporterLog;
    using FluentNHibernate.Mapping;
    public class RegisterTransitionMassiveMap : ClassMap<RegisterTransitionMassive>
    {
        public RegisterTransitionMassiveMap()
        {
            Table("RegisterTransitionMassive");
            Id(x => x.Id).GeneratedBy.GuidComb();
            Map(x => x.StateWorkflow).Length(100).Column("StateWorkflow").Nullable();
            Map(x => x.Code).Length(100).Column("Code").Not.Nullable();
            Map(x => x.Author).Length(100).Column("Author").Nullable();
            Map(x => x.DateCreated).Column("DateCreated").Nullable();
            Map(x => x.DateExecution).Column("DateExecution").Nullable();
            Map(x => x.State).Length(100).Column("State").Not.Nullable();
            Map(x => x.ImportId).Length(255).Column("ImportId").Nullable();
            Map(x => x.Transition).Length(255).Column("Transition").Nullable();
            Map(x => x.MessageError).Length(255).Column("MessageError").Nullable();
        }
    }
}
