using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class ServiceContainerStateMap: ClassMap<ServiceContainerState>
    { public ServiceContainerStateMap()
        {
            Table("ServiceContainerState");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("serviceContianerStateId");
            Map(x => x.State).Column("state");
            Map(x => x.IsClosed);
            Map(x => x.IsArchived);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.Name).Column("Name");
            Map(x => x.FolderId).Column("folderId");

            References(x => x.Service).Column("serviceId");
            References(x => x.Container).Column("contianerId");
            

        }
    }
}
