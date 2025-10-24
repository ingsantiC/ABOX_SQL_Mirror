namespace Adapting.Archivo.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using Document.Domain;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Lucene;
    using Common.Util;
    using Common.Validation;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using NHibernate.Search.Attributes;
    using Adapting.Document.Domain.Compress;

    [Indexed(Index = "Container")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "Container", Namespace = "Adapting.Archivo.Domain")]
    public class Container : StaticContent, IComposite<Container>, IProtected, ITypedNode, IAuditable, ILabeled
    {
        public static string RootCode = "RootContainer";
        public static string InboxCode = "Inbox";
        private CultureString title;
        private IList<Container> children;
        public virtual IList<Document> Documents { get; set; }
        public virtual IList<CaseFolder> CaseFolders { get; set; }
        public virtual IList<FolderCompressed> FoldersCompressed { get; set; }
        public virtual string DocumentName { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string SignaturaTopografica { get; set; }
        public virtual string Reason { get; set; }


        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Description { get; set; }
        public virtual bool IsProtected { get; set; }
        public virtual bool IsClosed { get; set; }
        public virtual bool IsArchived { get; set; }


        /// <summary>
        /// En caso de permitir documentos, debe indicarse a que entidad productora pertenece
        /// </summary>
        [DataMember]
        [Field(Index.UnTokenized, Store = Store.No)]
        [FieldBridge(typeof(EntityBridge))]
        public virtual Organization Organizations { get; set; }
        public virtual int capacidadContenedores { get; set; }
        public virtual double PorcetajeUso { get; set; }
        public virtual int NDocs { get; set; }
        public virtual int NFolders { get; set; }
        public virtual int NCajas { get; set; }
        public virtual int NFolios { get; set; }
        public virtual int OcupationElem { get; set; }
        public virtual int AvailableElem { get; set; }
        public virtual int CapacityElem { get; set; }
        public virtual double OcupationML { get; set; }
        public virtual double AvailableML { get; set; }
        public virtual double CapacityML { get; set; }
        public virtual string SelectBox { get; set; }
        public virtual string RegistrationDate { get; set; }
        /// <summary>
        /// Obtiene o establece el tipo de la carpeta. El tipo es único para cada carpeta
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(EntityTypeBridge))]
        public virtual EntityTypeBase EntityType { get; set; }
        /// <summary>
        /// Gets the reference to the content.
        /// </summary>
        /// <value>The reference.</value>
        public override string Reference
        {
            get { return Name.Sanitize(); }
        }
        /// <summary>
        /// Gets the parent.
        /// </summary>
        /// <value>The parent.</value>
        public new virtual Container Parent
        {
            get { return base.Parent as Container; }
            set { base.Parent = value; }
        }
        public virtual Container ParentContainer { get; set; }

        /// <summary>
        /// Gets the children.
        /// </summary>
        /// <value>The children.</value>
        public new virtual IList<Container> Children
        {
            get { return children ?? (children = this.GetContents<Container>().OrderBy(x => x.Name).ToList()); }
        }
        /// <summary>
        ///  Adds a item to the Children collection and establishes the parent-child
        /// relationship properly.
        /// </summary>
        /// <param name="item">The item</param>
        public virtual void AddChildren(Container item)
        {
            base.AddChildren(item);
            item.ParentContainer = this;
        }
        public virtual  void AddDocument(Document document)
        {
            if (Documents == null)
            {
                Documents = new List<Document>();
            }

            this.Documents.Add(document);
        }
        /// <summary>
        ///  Removes a item to the Children collection and establishes the parent-child
        /// relationship properly.
        /// </summary>
        /// <param name="item">The item</param>
        public virtual void RemoveChildren(Container item)
        {
            base.RemoveChildren(item);
            this.ParentContainer = null;
        }
        /// <summary>
        /// Nombre en varios idiomas de la categoría.
        /// </summary>
        [NotEmptyCultureString]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Title
        {
            get { return this.title; }
            set
            {
                this.title = value;
                //Cortamos el título si es mayor de 255, como medida de protección, y la insercción en StaticContent no falle.
                this.Name = this.title.ToString().Length > 255
                                ? this.title.ToString().Substring(0, 255)
                                : this.title.ToString();
            }
        }
        public override bool Equals(object obj)
        {
            var container = obj as Container;
            if (container != null)
            {
                return this.Code == container.Code;
            }
            return false;
        }
        /// <summary>
        /// Indica si ya se ha generado la etiqueta con el código del contenedor (útil para el registro de E/S)
        /// </summary>
        public virtual bool IsLabeled { get; set; }
        public virtual DateTime? LabeledDate { get; set; }

    }
}
