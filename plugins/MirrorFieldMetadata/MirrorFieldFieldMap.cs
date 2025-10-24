namespace MirrorFieldMetadata
{
    using FluentNHibernate.Mapping;
    public class MirrorFieldFieldMap : SubclassMap<MirrorFieldField>
    {
        public MirrorFieldFieldMap()
        {
            DiscriminatorValue("MirrorField");
        }
    }
}
