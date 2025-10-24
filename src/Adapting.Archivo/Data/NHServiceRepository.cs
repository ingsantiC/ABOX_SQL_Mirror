namespace Adapting.Archivo.Data
{
    using Common.Data;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Domain;
    using NHibernate.Criterion;

    public class NHServiceRepository : NHContentRepository<Service>, ISortableRepository<Service>
    {


        public NHServiceRepository(IRepository<Role> roleRepository, IRepository<AclCacheEntry> aclCacheEntryRepository)
            : base(roleRepository, aclCacheEntryRepository)
        {
            projectionProperties = Projections.ProjectionList();
            projectionProperties.Add(Projections.Property<Service>(x => x.Id).As("Id"));
            projectionProperties.Add(Projections.Property<Service>(x => x.EntityType).As("EntityType"));
            projectionProperties.Add(Projections.Property<Service>(x => x.IsArchived).As("IsArchived"));
            projectionProperties.Add(Projections.Property<Service>(x => x.IsClosed).As("IsClosed"));
            projectionProperties.Add(Projections.Property<Service>(x => x.Name).As("Name"));
            projectionProperties.Add(Projections.Property<Service>(x => x.Parent).As("Parent"));
            projectionProperties.Add(Projections.Property<Service>(x => x.Code).As("Code"));
            projectionProperties.Add(Projections.Property<Service>(x => x.WorkflowState).As("WorkflowState"));
            projectionProperties.Add(Projections.Property<Service>(x => x.DateModified).As("DateModified"));
            projectionProperties.Add(Projections.Property<Service>(x => x.DateCreated).As("DateCreated"));
            projectionProperties.Add(Projections.Property<Service>(x => x.IsRemoved).As("IsRemoved"));
            projectionProperties.Add(Projections.Property<Service>(x => x.Autor).As("Autor"));
            projectionProperties.Add(Projections.Property<Service>(x => x.FechaInicioServicio).As("FechaInicioServicio"));
            projectionProperties.Add(Projections.Property<Service>(x => x.FechaFin).As("FechaFin"));
            projectionProperties.Add(Projections.Property<Service>(x => x.Motivo).As("Motivo"));
        }
    }

}
