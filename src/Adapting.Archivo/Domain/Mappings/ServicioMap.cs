using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class ServicioMap : SubclassMap<Service>
    {
        public ServicioMap()
        {
            Table("Services");
            KeyColumn("serviceId");
            Map(x => x.FechaInicioServicio).Column("FechaInicio");
            Map(x => x.FechaFin).Column("FechaFin");
            Map(x => x.Autor).Column("Autor");
            Map(x => x.WorkFlowState).Column("WorkFlowState");
            Map(x => x.WorkFlowStateDate).Column("WorkFlowStateDate");
            Map(x => x.Motivo).Column("Motivo").Length(255);
            References(x => x.EntityType).Not.LazyLoad();
            References(x => x.Folder).Not.LazyLoad();
            HasManyToMany(x => x.Documents).Table("ServicesDocuments").ForeignKeyConstraintNames("serviceId",
                                                                                                  "documentId");
            HasManyToMany(x => x.Keywords).Table("KeyWordServices").ForeignKeyConstraintNames("serviceId",
                                                                                                 "keyWordId");

        }
    }
}