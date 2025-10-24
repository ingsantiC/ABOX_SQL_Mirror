namespace Adapting.Core.Web.Mapping.Metadata
{
    using Web.Metadata;
    using FluentNHibernate.Mapping;
    public class MultipleMasterListFieldMap :  SubclassMap<MultipleMasterListField>
    {
        public MultipleMasterListFieldMap()
        {
            DiscriminatorValue("MultipleMasterList");
        }
    }
}
