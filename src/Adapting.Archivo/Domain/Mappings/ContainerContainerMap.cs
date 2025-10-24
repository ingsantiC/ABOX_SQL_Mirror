using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class ContainerContainerMap:  ClassMap<ContainerContainer>
    {
        public ContainerContainerMap()
        {
            Table("ContainerContainer");
            Id(x => x.Id).GeneratedBy.GuidComb();
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            References(x => x.ContainerHijo).Column("IdHijo").Not.Nullable();
            References(x => x.ContainerPadre).Column("IdPadre").Not.Nullable();

        }
    }
}
