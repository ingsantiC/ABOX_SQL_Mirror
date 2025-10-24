namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class ServiceCasefolderStateMap : ClassMap<ServiceCasefolderState>
    {
        public ServiceCasefolderStateMap()
        {
            Table("ServiceContainerState");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("serviceContianerStateId");

            Map(x => x.State).Column("state");
            Map(x => x.IsClosed);
            Map(x => x.IsArchived);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.Name);
            Map(x => x.ServiceId).Column("serviceId");
            Map(x => x.ContainerId).Column("contianerId").Nullable();
            Map(x => x.FolderId).Column("folderId").Nullable();
        }
    }
}
