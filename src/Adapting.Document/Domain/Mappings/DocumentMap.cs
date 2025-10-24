namespace Adapting.Document.Domain.Mappings
{
    using Common.Culture;
    using FluentNHibernate.Mapping;

    public class DocumentMap : SubclassMap<Document>
    {
        public DocumentMap()
        {
            Table("Documents");
            KeyColumn("documentId");

            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title").Not.Nullable();

            Map(x => x.Author).Length(255).Not.Nullable();
            Map(x => x.WorkflowState).Length(255);
            Map(x => x.WorkflowStateDate);
            Map(x => x.Mode).Length(30).Not.Nullable().Default(DocumentRegistryMode.Normal.ToString());

            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");

            // Versions
            Map(x => x.VersionSerieId).Not.Nullable();
            Map(x => x.VersionLabel).Length(255).Not.Nullable();
            Map(x => x.VersionDetail).Length(255);
            Map(x => x.IsActiveVersion).Not.Nullable();

            Map(x => x.HasRelations).Not.Nullable();

            Map(x => x.IsArchived).Not.Nullable();                                  
            Map(x => x.IsLocked).Not.Nullable();
            Map(x => x.LockedBy).Length(255);
            Map(x => x.IsRecord).Not.Nullable();            
            Map(x => x.IsLabeled).Not.Nullable().Default("false");
            Map(x => x.LabeledDate);

            // Datos record
            Map(x => x.RecordAuthor).Length(255);
            Map(x => x.RecordDateCreated).Nullable();
            Map(x => x.RecordDateHashChecked).Nullable();
            // EntityType perteneciente a la version activa
            Map(x => x.TrdEntityType);

            // TODO :: Hacer esto Lazy porque ralentiza en algunos casos, no está porque da error al hacer: (DocumentType)document.EntityType por tratarse de un proxy, falla por ejemplo al entrar a la pestaña de workflow de un documento            
            References(x => x.EntityType).Not.LazyLoad().Column("DocumentTypeId");
            References(x => x.MainFile).Column("mainFile");
            References(x => x.Class).Column("ModeClassId");


            HasManyToMany(x => x.Keywords).Table("KeywordsDocuments").ForeignKeyConstraintNames("documentId","keywordId");

        }
    }
}
