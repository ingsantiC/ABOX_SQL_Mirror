using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Adapting.Common;
using Adapting.Common.Interfaces;

namespace Adapting.Archivo.Domain
{
    public class ContainerContainer: PersistentObjectWithTypedId<Guid>, IEntity<Guid>
    {
        public virtual DateTime DateCreated { get; set; }

        public virtual DateTime DateModified { get; set; }

        public virtual string Name { get; set; }

        public virtual Container ContainerPadre { get; set; }
        public virtual Container ContainerHijo { get; set; }
    }
}
