using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class ServiceDocumentStateMap : ClassMap<ServiceDocumentState>
    { public ServiceDocumentStateMap()
        {
            Table("ServiceDocumentState");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("serviceDocumentStateId");
            Map(x => x.State).Column("state");
            Map(x => x.IsClosed);
            Map(x => x.IsArchived);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.Name);
            References(x => x.Service).Column("serviceId");
            References(x => x.Document).Column("documentId");
            

        }
    }
}
