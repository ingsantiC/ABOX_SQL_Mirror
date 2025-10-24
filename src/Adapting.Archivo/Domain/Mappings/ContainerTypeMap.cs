using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class ContainerTypeMap: SubclassMap<ContainerType>
    {
        public ContainerTypeMap(){
            DiscriminatorValue("container");
            Map(x => x.CapacityContainer).Column("CapacityContainer").Nullable();
            Map(x => x.CapacityDocument).Column("CapacityDocument").Nullable();
            Map(x => x.AllowsDocuments).Column("AllowsDocument").Nullable();
            References(x => x.Parent).Column("parentId").Not.Insert().Not.Update();
            HasMany(x => x.Children).Table("EntityTypes").KeyColumn("parentId").Not.LazyLoad();
            Map(x => x.LinearMeters).Column("LinearMeters").Nullable();
        }
    }
}
