namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;
    public class FolderCompressedMap : ClassMap<FolderCompressed>
    {
        public FolderCompressedMap()
        {

            Table("FoldersCompressed");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            Map(x => x.AboxId);
            Map(x => x.Code).Length(70).Not.Nullable();
            Map(x => x.Name).Length(255);
            Map(x => x.Author).Length(255).Not.Nullable();
            Map(x => x.DateCreated).Not.Nullable();
            Map(x => x.DateModified).Not.Nullable();
            Map(x => x.DateCompressed).Not.Nullable();
            Map(x => x.OfficialDate).Nullable();
            References(x => x.ParentCompressed).Column("ParentCompressedId");
            References(x => x.FolderTypeCompressed).Column("FolderTypeCompressedId");
            Map(x => x.FolderTypeCompressedId).Not.Insert().Not.Update();
            References(x => x.DataSourceCompress).Column("DataSourceCompressId");
            Map(x => x.Description);
            HasMany(x => x.DocumentsCompressed).KeyColumn("FolderCompressedId");
            Map(x => x.TrdId);
            References(x => x.Trd).Column("TrdId").Not.Insert().Not.Update();
            Map(x => x.TrdVersionId);
            Map(x => x.LevelRisk);
            Map(x => x.AG).Nullable();
            Map(x => x.AC).Nullable();
            Map(x => x.CT).Nullable();
            Map(x => x.E).Nullable();
            Map(x => x.S).Nullable();
            Map(x => x.MD).Nullable();

            HasMany(x => x.FolderFieldValuesCompressed).KeyColumn("FolderCompressedId");
        }
    }
}
