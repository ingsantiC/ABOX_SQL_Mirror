using Adapting.Common.NH;

namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;

    public class DocumentCompressedMap : ClassMap<DocumentCompressed>
    {
        public DocumentCompressedMap()
        {

            Table("DocumentsCompressed");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            Map(x => x.AboxId);
            Map(x => x.Code).Length(70).Not.Nullable();
            Map(x => x.Name).Length(255);
            Map(x => x.Author).Length(255).Not.Nullable();
            Map(x => x.Mode).Length(30).Not.Nullable().Column("Mode");
            Map(x => x.ModeClass).Nullable().Column("Class");
            Map(x => x.DateCreated).Not.Nullable();
            Map(x => x.DateModified).Not.Nullable();
            Map(x => x.OfficialDate).Nullable();
            Map(x => x.DateCompressed).Not.Nullable();
            References(x => x.DocumentTypeCompressed).Column("DocumentTypeCompressedId");
            Map(x => x.DocumentTypeCompressedId).Column("DocumentTypeCompressedId").Not.Insert().Not.Update();
            References(x => x.FolderCompressed).Column("FolderCompressedId");
            Map(x => x.Description);
            Map(x => x.VersionLabel);
            Map(x => x.WorkflowState).Length(255);
            Map(x => x.WorkflowStateDate).Nullable();
            Map(x => x.RecordDateCreated).Nullable();
            Map(x => x.RecordLastDateVerified).Nullable();
            Map(x => x.HolderCode);
            Map(x => x.HolderName);
            Map(x => x.MimeType).Length(255).Nullable();
            References(x => x.DataSourceCompress).Column("DataSourceCompressId");
            Map(x => x.DocumentFilePath);
            Map(x => x.MetadataFilePath);
            Map(x => x.AnnexesZipFilePath);
            Map(x => x.AnnexesFilePath);
            Map(x => x.DocumentRelations);
            Map(x => x.VersionsZipFilePath);
            Map(x => x.FieldIndex1);
            Map(x => x.FieldIndex2);
            Map(x => x.FieldIndex3);
            Map(x => x.FieldIndex4).Length(255);
            Map(x => x.FieldIndex5).Length(255);
            Map(x => x.FieldIndex6).Nullable();
            Map(x => x.FieldFormat).Length(255).Nullable();
            Map(x => x.TrdId).Column("TrdId");
            References(x => x.Trd).Column("TrdId").Not.Insert().Not.Update();
            Map(x => x.TrdVersionId);

            Map(x => x.F).Nullable();
            Map(x => x.EL).Nullable();
            Map(x => x.O).Nullable();
            Map(x => x.LevelRisk);
            Map(x => x.IsRemove);

            HasMany(x => x.DocumentFieldValuesCompressed).KeyColumn("DocumentCompressedId");
        }
    }
}