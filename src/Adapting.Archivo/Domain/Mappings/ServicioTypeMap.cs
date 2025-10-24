using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class ServicioTypeMap: SubclassMap<ServiceType>
    {
        public ServicioTypeMap()
        {
            DiscriminatorValue("service");
            //References(x => x.Parent).Column("parentId").Not.Insert().Not.Update();
            //HasMany(x => x.Children).Table("EntityTypes").KeyColumn("parentId").Not.LazyLoad();

           
           
        }
      
        }
    }

