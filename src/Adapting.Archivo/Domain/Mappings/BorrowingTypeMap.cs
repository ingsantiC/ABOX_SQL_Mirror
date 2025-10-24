using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class BorrowingTypeMap: SubclassMap<BorrowingType>
    {
        public BorrowingTypeMap()
        {
            DiscriminatorValue("archivo");
            //Map(x => x.FechaDevolucion).Column("FechaDevolucion");
            //Map(x => x.FechaEntrega).Column("FechaEntrega");
            //Map(x => x.FechaSolicitud).Column("FechaSolicitud");
            //Map(x => x.FechaVencimiento).Column("FechaVencimiento");
            //Map(x => x.FuncionarioDevuelve).Column("FuncionarioDevuelve");
            //Map(x => x.FuncionarioRecibe).Column("FuncionarioRecibe");
            //Map(x => x.Solicitante).Column("Solicitante");
            
            //References(x => x.Parent).Column("parentId").Not.Insert().Not.Update();

            //HasMany(x => x.Children).Table("EntityTypes").KeyColumn("parentId").Not.LazyLoad();
      
        }
    }
}
