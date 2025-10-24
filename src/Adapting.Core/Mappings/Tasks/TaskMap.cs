namespace Adapting.Core.Mappings.Tasks
{
    using Common.Culture;
    using Core.Tasks;
    using FluentNHibernate.Mapping;

    public class TaskMap : ClassMap<Task>
    {
        public TaskMap()
        {
            Table("Tasks");

            Id(x => x.Id).GeneratedBy.GuidComb();
            
            Map(x => x.Name).CustomType(typeof(CultureStringUserType)).Column("Name").Not.Nullable();

            Map(x => x.DateCreated).Not.Nullable();
            Map(x => x.DateModified).Not.Nullable();
            Map(x => x.ExpirationDate);
            Map(x => x.AlarmDate);
            
            Map(x => x.Priority).Not.Nullable().Length(255);
            
            Map(x => x.SourceController).Not.Nullable().Length(255);
            Map(x => x.SourceId).Not.Nullable();
            Map(x => x.SourceCode).Nullable().Length(255).Default(string.Empty);
            Map(x => x.SourceArea).Nullable().Length(255).Default(string.Empty);
            Map(x => x.SourceName).Nullable().Length(255).Default(string.Empty);
            Map(x => x.SourceState).Nullable().Length(255).Default(string.Empty);

            Map(x => x.IsArchived).Not.Nullable().Default("0");
            Map(x => x.ArchivedTime);

            Map(x => x.IsCompleted);
            Map(x => x.CompletedTime);

            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");
            Map(x => x.AudiTask).Column("Auditask");

            Map(x => x.UserCreator).Nullable().Length(255);
            Map(x => x.UserArchive).Nullable().Length(255);
            Map(x => x.UserComplete).Nullable().Length(255);
            Map(x => x.WorkflowId).Nullable();
            Map(x => x.TransitionName).Nullable().Length(255);

            Map(x => x.Link).Nullable().Length(255);

            Map(x => x.VersionLabel).Length(255);

            Map(x => x.Progress).Nullable().Length(20).Default("0 %");

            Map(x => x.SelfArchivedState).Nullable().Length(255).Default("[OnChangeState]");

            Map(x => x.Supervisor).Nullable().Length(255).Column("Supervisor");

            References(x => x.Category);

            HasManyToMany(x => x.Roles).Table("TasksRoles");

            HasManyToMany(x => x.Keywords).Table("KeywordsTask").ForeignKeyConstraintNames("TaskId", "KeywordNetworkId");
            
            Map(x=>x.SourceDateCreate).Nullable().Length(255);
            Map(x => x.ContactLink1).Nullable().Length(255);
            Map(x => x.ContactLinkTypes1).Nullable().Length(255);
            Map(x => x.ContactLink2).Nullable().Length(255);
            Map(x => x.ContactLinkTypes2).Nullable().Length(255);
            Map(x => x.CastGroup).Nullable();
        }
    }
}
