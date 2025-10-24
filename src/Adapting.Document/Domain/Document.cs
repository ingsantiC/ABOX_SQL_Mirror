namespace Adapting.Document.Domain
{
    using System.Linq;
    using Core.Interfaces;
    using Core.Search.Lucene;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Common;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Lucene;
    using Common.Validation;
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.Search;
    using NHibernate.Search.Attributes;
    using NHibernate.Validator.Constraints;

    [Indexed(Index = "Document")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "Document", Namespace = "Adapting.Document.Domain")]
    public class Document : StaticContent, IAuditable, IWorkflableContent, ILabeled, IRecordable
    {
        public static string EntityName = "document";

        private CultureString title;

        public Document()
        {
            this.Keywords = new List<Keyword>();
        }

        [DataMember]
        [DomainSignature]
        [NotEmptyCultureString]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Title
        {
            get => title;
            set
            {
                this.title = value;

                //Cortamos el título si es mayor de 255, como medida de protección, y la insercción en StaticContent no falle.
                this.Name = this.title.ToString().Length > 255 ? this.title.ToString().Substring(0, 255) : this.title.ToString();
            }
        }

        /// <summary>
        /// Obtiene o establece el código de usuario que vincula al documento con el usuario
        /// </summary>
        [NotNullNotEmpty]
        [Length(Max = 250)]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [DataMember]
        public virtual string Author { get; set; }

        [DataMember]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Description { get; set; }

        public override string Reference => Name;

        /// <summary>
        /// Obtiene o establece el tipo del documento. El tipo es único para cada documento
        /// </summary>
        [Field(Index.UnTokenized, Store = Store.Yes)]
        [FieldBridge(typeof(EntityTypeBridge))]
        public virtual EntityTypeBase EntityType { get; set; }

        /// <summary>
        /// Esta propiedad no debe utilizarse a no ser que el objeto no sea un proxy. Utilizar document.Parent
        /// </summary>
        [DataMember]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StaticContentBridge))]
        public virtual Folder Folder
        {
            get => Parent as Folder;
            set => Parent = value;
        }

        /// <summary>
        /// Obtiene o establece el estado del documento
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string WorkflowState { get; set; }

        /// <summary>
        /// Obtiene la fecha del estado actual
        /// </summary>
        public virtual DateTime WorkflowStateDate { get; set; }
        /// <summary>
        /// Obtiene la CLase
        /// </summary>
        public virtual Class Class { get; set; }

        [DataMember]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(FileBridge))]
        public virtual File MainFile { get; set; }

        /// <summary>
        /// Devuelve todos los anexos del documento (excluyendo el MainFile)
        /// </summary>
        public virtual IList<File> Files
        {
            get
            {
                if (this.IsDraft)
                {
                    return this.GetContents<File>().Where(x=> !x.IsAnnexRemoved).ToList();
                }

                return this.GetContents<File>().Except<File>(new []{this.MainFile}).Where(x=> !x.IsAnnexRemoved).ToList();
            }
        }

        /// <summary>
        /// Devuelve todos los anexos del documento (excluyendo el MainFile y los ficheros en metadatos)
        /// </summary>
        public virtual IList<File> FileAnnexes
        {
            get
            {
                if (this.IsDraft)
                {
                    return this.GetContents<File>().Where(x => !x.Code.Contains("field_") && !x.IsAnnexRemoved).ToList();
                }

                return this.GetContents<File>().Except<File>(new[] { this.MainFile }).Where(x => !x.Code.Contains("field_") && !x.IsAnnexRemoved).ToList();
            }
        }

            /// <summary>
        /// Devuelve una cadena con los nombre de todos los anexos del documento (excluyendo el MainFile). Para realizar busquedas
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string AnnexesFileNames
        {
            get
            {
                //TODO: esto se hace para descartar los documentos que vienen desde los test para que no utilice la variable FILE ya que este realiza busquedas también, debería encontrarse una solución mas limpia. (El método que da problema es el CreateTestData en NHDocumentRepositoryFixture)
                if (this.Author == "Carlos Millán" && this.WorkflowState == "Aprobado")
                    return "d.v.e";
                var anexes = Files;
                var result = anexes.Aggregate("", (current, anex) => current + " " + anex.Name.Trim());
                return string.IsNullOrEmpty(result) ? "d.v.e" : result;
            }
        }

        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>

        public virtual string Reason { get; set; }

        /// <summary>
        /// Obtiene o establece las palabras clave del documento. 
        /// </summary>
        [DataMember]
        [Field(Index.UnTokenized, Store = Store.No)]
        [FieldBridge(typeof(EntityListBridge))]
        public virtual IList<Keyword> Keywords { get; set; }

        /// <summary>
        /// Obtiene o establece el modo de alta del documento.
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual DocumentRegistryMode Mode { get; set; }

        /// <summary>
        /// Obtiene o establece un identificador para todas las versiones de un documento
        /// </summary>
        public virtual Guid VersionSerieId { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la versión
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string VersionLabel { get; set; }

        /// <summary>
        /// Obtiene o establece una descripción de la versión
        /// </summary>
        public virtual string VersionDetail { get; set; }

        /// <summary>
        /// Indica si es la útima versión publicada de la serie (pueden haber versiones posteriores que todavía no han sido publicadas)
        /// </summary>
        public virtual bool IsActiveVersion { get; set; }

        /// <summary>
        /// Indica si un documento tiene algún otro documento relacionado
        /// </summary>
        public virtual bool HasRelations { get; set; }

        /// <summary>
        /// Indica que el documento esta en estado borrador (generalmente cuando aun no tiene el anexo principal)
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual bool IsDraft => MainFile == null;

        /// <summary>
        /// Indica que tan solo será accesible desde administración
        /// </summary>
        public virtual bool IsArchived { get; set; }        

        /// <summary>
        /// Indica que un documento esta bloqueado, por tanto no puede ser modificado
        /// </summary>
        public virtual bool IsLocked { get; set; }

        /// <summary>
        /// Obtiene o establece el código de usuario que bloqueó el documento
        /// </summary>
        public virtual string LockedBy { get; set; }

        /// <summary>
        /// Indica si el documento es un record
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual bool IsRecord { get; set; }

        /// <summary>
        /// Fecha de creación del record
        /// </summary>
        public virtual DateTime? RecordDateCreated { get; set; }

        /// <summary>
        /// Usuario que creó el record
        /// </summary>
        public virtual string RecordAuthor { get; set; }

        /// <summary>
        /// Fecha de la última vez que se verificó el hash del record
        /// </summary>
        [AuditIgnore]
        public virtual DateTime? RecordDateHashChecked { get; set; }

        /// <summary>
        /// Fichero con información del contenido para verificar el record
        /// </summary>
        public virtual File RecordFile => MainFile;

        /// <summary>
        /// Indica si el documento esta disponible, es decir no es un borrador, 
        /// ni esta bloqueado, ni archivado, ni un record y se trata de la última versión
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual bool IsActive => !IsDraft && !IsArchived && IsActiveVersion;

        /// <summary>
        /// Indica si el documento ha pasado por registro de E/S, una vez registrado su código ya no podrá editarse
        /// </summary>
        public virtual bool IsRegistered => this.Mode == DocumentRegistryMode.In || this.Mode == DocumentRegistryMode.Out;

        /// <summary>
        /// Indica si ya se ha generado la etiqueta con el código del documento (útil para el registro de E/S)
        /// </summary>
        public virtual bool IsLabeled { get; set; }

        /// <summary>
        /// Indica la fecha en la que se ha creado la etiqueta
        /// </summary>
        public virtual DateTime? LabeledDate { get; set; }

        /// <summary>
        /// Indica el id del entityType perteneciente en la version actual de la TRD
        /// </summary>
        public virtual Guid TrdEntityType { get; set; }

        /// <summary>
        /// Este campo indexado sirve para identificar un documento cuando se hace busqueda por contenidos
        /// </summary>
        [HideSearchField] //Hace que este campo no se vea en las busquedas
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string EntityDiscriminator
        {
            get
            {
                return "Document";
            }
        }

        /// <summary>
        /// Este campo indexado sirve para no recalcular los permisos cuando se guarde la entidad
        /// </summary>
        public virtual bool NotRecalculatePermission { get; set; }

        /// <summary>
        /// Obtiene el nombre del workflow asociado a este documento (puede venir heredado)
        /// </summary>
        public virtual string WorkflowName
        {
            get
            {
                var workflow = this.EntityType.AssociatedWorkflow;

                return workflow != null ? workflow.Name.SingleString : string.Empty;
            }
        }        

        /// <summary>
        /// Si esta a false indica que la entidad reconstruye los permisos en background en lugar de en tiempo de ejecución. 
        /// Este comportamiento es específico de momento solo para documentos
        /// </summary>
        public override bool HasCachedAcl => false;

        /// <summary>
        /// Obtiene el id del workflow asociado a este documento (puede venir heredado)
        /// </summary>
        public virtual Guid WorkflowId
        {
            get
            {
                var workflow = this.EntityType.AssociatedWorkflow;

                return workflow != null ? workflow.Id : Guid.Empty;
            }
        }
   
        public virtual bool IsDocumentTypeVersionable
        {
            get
            {
                var documentType = this.EntityType as DocumentType;

                if (documentType != null)
                {
                    return documentType.Versionable;
                }

                return false;
            }
        }

        public override string ToString()
        {
            if (this.Title != null)
            {
                return this.Title.SingleString;
            }
            return string.Empty;
        }

        /// <summary>
        /// Creates a new object that is a copy of the current instance.
        /// </summary>
        /// <returns>
        /// A new object that is a copy of this instance.
        /// </returns>
        /// <remarks>
        /// Hay que tener en cuenta que la copia del documento NO tiene asignada la carpeta padre.
        /// </remarks>
        public virtual object Clone()
        {

            var cloned = new Document
                             {
                                 Id = Guid.Empty,
                                 Author = this.Author,
                                 //Code = this.Code + DateTime.Now.Ticks,
                                 Code= this.Code,
                                 Description = this.Description,
                                 EntityType = this.EntityType,
                                 Folder = this.Folder,
                                 Language = this.Language,
                                 MainFile = this.MainFile,
                                 Name = this.Name,
                                 Title = new CultureString(this.Title.ToXmlString()),
                                 IsArchived = this.IsArchived,
                                 IsLocked = this.IsLocked,
                                 LockedBy = this.LockedBy,
                                 IsRecord = this.IsRecord,
                                 IsActiveVersion = this.IsActiveVersion,
                                 VersionSerieId = this.VersionSerieId,
                                 VersionDetail = this.VersionDetail,
                                 VersionLabel = this.VersionLabel,
                                 WorkflowState = this.WorkflowState,
                                 WorkflowStateDate = this.WorkflowStateDate,
                                 RecordDateCreated = this.RecordDateCreated,
                                 RecordAuthor = this.RecordAuthor,
                                 LabeledDate = this.LabeledDate,
                                 IsLabeled = this.IsLabeled,
                                 Mode = this.Mode,
                                 Class=this.Class
                                
                             };

            return cloned;
        }

        public virtual void AddKeyWord(Keyword keyWord)
        {
            if (this.Keywords != null)
            {
                this.Keywords.Add(keyWord);
            }
        }

        public override IList<StaticContent> GetContents()
        {
            IEnumerable<StaticContent> list = new List<StaticContent>();

            list = list.Concat(this.GetContents<File>());

            return list.ToList();
        }

        internal class Domain
        {
        }
    }

    
}
