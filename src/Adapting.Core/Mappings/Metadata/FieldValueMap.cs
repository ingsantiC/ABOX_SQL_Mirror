namespace Adapting.Core.Mappings.Metadata
{
    using Common.NH;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    public class FieldValueMap : ClassMap<FieldValue>
    {
        public FieldValueMap()
        {
            Table("FieldValues");

            Id(x => x.Id);

            Map(x => x.RawValue).Column("Value").WithMaxLength().Not.Nullable();
            
            References(x => x.Field);
        }
    }
}
