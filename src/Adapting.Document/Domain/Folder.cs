namespace Adapting.Document.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using Core.Metadata;
    using Common;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Lucene;
    using Common.Validation;
    using Core.Contents;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Search.Attributes;
    using NHibernate.Validator.Constraints;
    using Services;

    
    [Indexed(Index = "Folder")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "Folder", Namespace = "Adapting.Document.Domain")]
    public class Folder : StaticContent, IAuditable, IComposite<Folder>, ITypedNode, IProtected, IRecordable
    {
        
        public static string EntityName = "folder";
        public static string RootCode = "RootFolder";
        public static string InboxCode = "Inbox";
        
        //Metadatos de automatización:
        public static string DefaultDocumentTypeMetadataCode = "relatedDocumentType";
        public static string DefaultDocumentModeMetadataCode = "relatedDocumentMode";
        public static string MetadataCodeToDefaultFolderPopupSelected = "defaultFolderPopupSelected";

        /// <summary>
        /// Representa el formato del código de la carpeta Mis Documentos de acada usuario 
        /// <remarks> el valor es _mydocs-{0}</remarks>
        /// </summary>
        public static string UserFolderCode = "_mydocs-{0}";

        /// <summary>
        /// Este campo indexado sirve para diferenciar un Expediente de una carpeta, en las busquedas de Carpetas
        /// </summary>
        [HideSearchField] //Hace que este campo no se vea en las busquedas
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string EntityDiscriminator { get
        {
            if(this is CaseFolder)
            {
                return "casefolder";
            }
            return "folder";
        } }

        private CultureString title;

        public override string Reference
        {
            get { return Code; }
        }
        
        public Folder()
        {
            this.Keywords = new List<Keyword>();
        }

        /// <summary>
        /// Obtiene o establece el tipo de la carpeta. El tipo es único para cada carpeta
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(EntityTypeBridge))]
        public virtual EntityTypeBase EntityType { get; set; }

        
        [DataMember]
        [DomainSignature]
        [NotEmptyCultureString]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Title
        {
            get { return this.title; }
            set
            {
                this.title = string.IsNullOrEmpty(value.SingleString) ? value : new CultureString(value.DefaultLanguage, value.SingleString.Trim(' '));

                this.Name = this.title.ToString().Length > 255 ? this.title.ToString().Substring(0, 255) : this.title.ToString();
            }
        }


        /// <summary>
        /// Obtiene o establece el código de usuario que vincula a la carpeta con el usuario
        /// </summary>
        [DataMember]
        [NotNullNotEmpty]
        [Length(Max = 250)]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Author { get; set; }

        [DataMember]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Description { get; set; }

        /// <summary>
        /// Obtiene un string con el formato: "Código (Nombre)"
        /// </summary>        
        public virtual string CodeAndName
        {
            get
            {
                return string.Format("{0} ({1})", this.Code, this.Name);
            }
        }

        private IList<Document> documents;
        private IList<Folder> folders;

        private IList<CaseFolder> caseFolders;


        public virtual IList<Document> Documents
        {
            get
            {
                if (GlobalSettings.Current.UseRecycleBin)
                {
                    return (documents ?? (documents = this.GetContents<Document>())).Where(x => !x.IsRemoved).ToList();
                }
                return documents ?? (documents = this.GetContents<Document>());
            }            
        }

        public virtual IList<Document> NotArchivedDocuments
        {
            get
            {
                if (this.Id == Guid.Empty)
                {
                    return new List<Document>();
                }

                documents = documents ?? this.GetContents<Document>();

                var notArchived = documents.Where(x => !x.IsArchived);

                if (GlobalSettings.Current.UseRecycleBin)
                {
                    notArchived = notArchived.Where(d => !d.IsRemoved);
                }

                return notArchived.ToList();
            }
        }

        public virtual IList<Folder> NotArchivedFolders
        {
            get
            {
                folders = folders ?? this.GetContents<Folder>();

                var notArchiviedFolders = GlobalSettings.Current.UseRecycleBin ?
                    from f in folders where !f.IsArchived && !f.IsRemoved select f :
                    from f in folders where !f.IsArchived select f;

                notArchiviedFolders = notArchiviedFolders.Except(NotArchivedCaseFolders);

                return notArchiviedFolders.ToList();
            }
        }

        public virtual IList<CaseFolder> NotArchivedCaseFolders
        {
            get
            {
                caseFolders = caseFolders ?? this.GetContents<CaseFolder>();

                var notArchiviedCaseFolders = GlobalSettings.Current.UseRecycleBin ?
                    from f in caseFolders where !f.IsArchived && !f.IsRemoved select f :
                    from f in caseFolders where !f.IsArchived select f;

                return notArchiviedCaseFolders.ToList();
            }
        }

        public virtual IList<Folder> Folders
        {
            get
            {
                if (GlobalSettings.Current.UseRecycleBin)
                {
                    return (folders ?? (folders = this.GetContents<Folder>())).Where(x => !x.IsRemoved).ToList();
                }
                return folders ?? (folders = this.GetContents<Folder>());
            }
        }

        public virtual IList<CaseFolder> CaseFolders
        {
            get
            {
                if (GlobalSettings.Current.UseRecycleBin)
                {
                    return (caseFolders ?? (caseFolders = this.GetContents<CaseFolder>())).Where(x => !x.IsRemoved).ToList();
                }
                return caseFolders ?? (caseFolders = this.GetContents<CaseFolder>());
            }
        }

        /// <summary>
        /// Determina si la carpeta es una carpeta especial y por tanto no será editable (Inbox, Root, etc.)
        /// </summary>
        public virtual bool IsProtected { get; set; }

        /// <summary>
        /// Indica si la carpeta esta cerrada (referente a Records)
        /// </summary>
        public virtual bool IsClosed { get; set; }

        /// <summary>
        /// Indica que tan solo será accesible desde administración
        /// </summary>
        public virtual bool IsArchived { get; set; }


        /// <summary>
        /// Obtiene o establece las palabras clave del documento. 
        /// </summary>
        [DataMember]
        [Field(Index.UnTokenized, Store = Store.No)]
        [FieldBridge(typeof(EntityListBridge))]
        public virtual IList<Keyword> Keywords { get; set; }

        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>
        public virtual string Reason { get; set; }

        public override bool Equals(object folder)
        {
            if (folder is Folder)
            {
                return this.Code == ((Folder)folder).Code;
            }
            return false;
        }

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
        //[AuditIgnore]
        public virtual DateTime? RecordDateHashChecked { get; set; }

        /// <summary>
        /// Fichero con información del contenido para verificar el record
        /// </summary>
        public virtual File RecordFile { get; set; }


        /// <summary>
        /// Por defecto esta en vacio y sera el encargado de propagar la version de Trd a los hijos
        /// </summary>
        public virtual string AllowEditTrd { get; set; }


        /// <summary>
        /// Obtiene los documentos que contienen la carpeta. Es override para poder filtrar y 
        /// así solo tener en cuenta últimas versiones, no archivados, ni borradores, etc...
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected override IEnumerable<T> GetValidContentsForCount<T>()
        {
            if (typeof(T) == typeof(Document))
            {
                return from c in this.Contents
                       let d = c as Document
                       where d != null && d.IsActive
                       select c as T;
            }

            return base.GetValidContentsForCount<T>();
        }


        /// <summary>
        /// Crea una carpeta que es una copia de la carpeta actual
        /// </summary>
        /// <returns></returns>
        public virtual object Clone()
        {
            var cloned = new Folder
                             {
                                 Id = Guid.Empty,
                                 Code = this.Code,
                                 Description = this.Description,
                                 Language = this.Language,
                                 Name = this.Name,
                                 IsProtected = this.IsProtected,
                                 IsArchived = IsArchived,
                                 IsClosed = false,
                                 Title = this.Title,
                                 Author = this.Author,
                                 EntityType = this.EntityType,
                                 AllowEditTrd = this.AllowEditTrd
                             };

            return cloned;

        }

        #region Implementation of IComposite<Folder>

        public virtual new Folder Parent
        {
            get { return base.Parent as Folder; }
            set { base.Parent = value; }
        }

        /// <summary>
        /// Obtiene las carpetas hijas solamente. No todos los contenidos hijos.
        /// Hay que ir con cuidado al usar este método y asegurarse de que no se quiere usar AllChildren
        /// en su lugar.
        /// </summary>
        /// <value>The children.</value>
        public virtual new IList<Folder> Children
        {
            get { return this.Folders; }
        }
        public virtual void AddChildren(Folder item)
        {
            base.AddChildren(item);
        }

        public virtual void RemoveChildren(Folder item)
        {
            base.RemoveChildren(item);
        }

        #endregion

        /// <summary>
        /// Este método devuelve directamente todos los hijos como nodos, sean del tipo que sean.
        /// </summary>
        public virtual IList<INode> AllChildren
        {
            get { return base.Children; }
        }

        public override IList<StaticContent> GetContents()
        {
            IEnumerable<StaticContent> list = new List<StaticContent>();
            
            list = list.Concat(this.GetContents<CaseFolder>());
            list = list.Concat(this.GetContents<Folder>());
            list = list.Concat(this.GetContents<Document>());

            return list.ToList();
        }
    }
}
