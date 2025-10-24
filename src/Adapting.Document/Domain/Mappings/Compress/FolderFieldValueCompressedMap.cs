namespace Adapting.Document.Domain.Mappings.Compress
{
    using Adapting.Common.NH;
    using Adapting.Document.Domain.Compress;
    using FluentNHibernate.Mapping;

    public class FolderFieldValueCompressedMap : ClassMap<FolderFieldValueCompressed>
    {
        public FolderFieldValueCompressedMap()
        {
            Table("FolderFieldValuesCompressed");
            CompositeId()
                .KeyReference(x => x.FolderCompressed, "FolderCompressedId")
                .KeyReference(x => x.FieldCompressed, "FieldCompressedId");
            Map(x => x.Value).WithMaxLength().Nullable();
            Map(x => x.RawValue).WithMaxLength().Nullable();
        }
    }
}
