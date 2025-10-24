using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class ServiceMap : SubclassMap<Service>
    {
        public ServiceMap()
        {
            Table("Services");
            KeyColumn("serviceId");
            Map(x => x.FechaInicioServicio).Column("FechaInicio");
            Map(x => x.FechaFin).Column("FechaFin");
            Map(x => x.Autor).Column("Autor");
            Map(x => x.WorkflowState).Column("WorkFlowState");
            Map(x => x.WorkflowStateDate).Column("WorkFlowStateDate");
            Map(x => x.Motivo).Column("Motivo").Length(255);
            Map(x => x.IsClosed);
            Map(x => x.IsArchived);
            References(x => x.EntityType).Not.LazyLoad();
            HasManyToMany(x => x.Keywords).Table("KeyWordServices").ForeignKeyConstraintNames("serviceId", "keyWordId");
        }
    }
}