using Adapting.Document.Domain.Compress;
using FluentNHibernate.Mapping;

namespace Adapting.Document.Domain.Mappings.Compress
{
    public class AnnexedCompressedMap : ClassMap<AnnexedCompressed>
    {
        public AnnexedCompressedMap()
        {
            Table("AnnexesCompressed");
            Id(x => x.Id);

            Map(x => x.CodeDoc);

            Map(x => x.Name);
            Map(x => x.Code);
            Map(x => x.Description);
            Map(x => x.Author);
            Map(x => x.DateCreated);
            Map(x => x.Size);
            Map(x => x.Extension);
            Map(x => x.Path);
        }
    }
}
