// <copyright file="StaticContent.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-06-09</date>
// <summary>Base class for static contents.</summary>

using Adapting.Core.Tests.Search.Lucene;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Core.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Runtime.Serialization;
    using Common.Attributes;
    using Common.Culture;
    using Interfaces;
    using Metadata;
    using NHibernate.Validator.Constraints;
    using Portal;
    using Web.Contents;
    using NHibernate.Search.Attributes;

    /// <summary>
    /// Los contenidos estáticos son todos aquellos que no implementan acciones sino
    /// que contienen información que generalmente se almacena en base de datos.
    /// Deben implementar una propiedad Parent con el contenido padre si lo hubiera y otra
    /// Contents, con los contenidos hijos.
    /// La modificación de la relación se hace de padre a hijo, añadiendo el elemento hijo
    /// a la colección Contents.
    /// </summary>
    [DataContract(Name = "StaticContent", Namespace = "Adapting.Core.Contents")]
    public abstract class StaticContent : BaseContent, IHasMetadata, INode, IComparable, IHasComments
    {
        protected bool hasAclCache;
        private IList<Schema> schemas;
        private IDictionary<IProperty, IPropertyValue> metaData;

        /// <summary>
        /// Initializes a new instance of the <see cref="StaticContent"/> class.
        /// </summary>
        protected StaticContent()
        {
            this.Contents = new List<INode>();
            this.FieldValues = new List<FieldValue>();
            this.ActionNames = new List<string> { "View", "Edit", "Delete" };
            this.AclEntries = new List<AclCacheEntry>();
            this.MetaTitle = new CultureString("es", string.Empty);
            this.MetaDescription = new CultureString("es", string.Empty);
            this.MetaKeyWords = new List<MetaTagListElement>();
            this.Comments = new List<Comment>();
        }


        public static explicit operator StaticContent(Guid v)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StaticContent"/> class with a concrete
        /// content type.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        protected StaticContent(BaseContentType contentType)
            : this()
        {
            this.ContentTypes.Add(contentType);
        }

        /// <summary>
        /// Obtiene el valor de una propiedad a partir del código de la misma.
        /// Si hubiera 2 metadatos con el mismo código, solamente se devuelve el primero de ellos.
        /// Si no hay ningún metadato con ese código o el valor del metadato no se ha establecido
        /// para este contenido, se devuelve null.
        /// Si se ha establecido algún valor, se devuelve un IPropertyValue con el valor y su propiedad
        /// Value será el valor del metadato en una cadena.
        /// </summary>
        /// <param name="name">El código del metadato.</param>
        /// <returns>Un IPropertyValue con el valor del metadato o null.</returns>
        public override IPropertyValue GetProperty(string name)
        {
            return (from p in this.Metadata where p.Key.Code == name select p.Value).FirstOrDefault();
        }

        public override void SetProperty(string name, IPropertyValue value)
        {
            throw new NotImplementedException();
        }

        private ICustomFieldService _customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                return _customFieldService ??
                       (_customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        /// <summary>
        /// Obtiene el valor del metadato a partir de su código
        /// </summary>
        /// <param name="fieldCode"></param>
        /// <returns></returns>
        public virtual FieldValue GetFieldValue(string fieldCode)
        {
            return CustomFieldService.GetFieldValueContent(this, fieldCode);

        }

        /// <summary>
        /// Actualiza el valor de un metadato del contentido, si no existe lo crea
        /// </summary>
        /// <param name="field">Campo a actualizar. Se puede obtener de la propiedad Field de un FieldValue obtenido con GetFieldValue.</param>
        /// <param name="value">Valor que se quiere establecer.</param>
        public virtual void SetFieldValue(Field field, string value)
        {
            FieldValue fieldValue = (from f in this.FieldValues where f.Field == field select f).FirstOrDefault();
            if (fieldValue != null)
            {
                fieldValue.Value = value;
            }
            else
            {
                fieldValue = new FieldValue { Field = field, Value = value };
                FieldValues.Add(fieldValue);
            }
        }
        
        /// <summary>
        /// Obtiene o establece acciones generales que se pueden realizar sobre un contenido estático
        /// </summary>
        public virtual IList<string> ActionNames { get; set; }

        [AuditIgnore]
        [DataMember]
        public virtual new string Name { get; set; }

        [DataMember]
        [NotNullNotEmpty]
        [Length(Max = 70)]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public override string Code { get; set; }

        /// <summary>
        /// Gets or sets the language of the content (ex: "es-ES","en-US", etc.)
        /// </summary>
        public virtual string Language { get; set; }

        /// <summary>
        /// Gets the parent content.
        /// </summary>
        /// <value>The parent content.</value>
        public virtual INode Parent { get; set; }


        /// <summary>
        /// Indica si el StaticContent hereda los permisos de los padres
        /// </summary>
        public virtual bool NoInheritPermissions { get; set; }

        /// <summary>
        /// Gets the child contents.
        /// <remarks>Don't add contents directly to this collection, use AddContent instead</remarks>
        /// </summary>
        /// <value>The child contents.</value>
        public virtual IList<INode> Contents { get;  set; }

        /// <summary>
        /// Gets the children contents. If not overriden, returns the Contents value.
        /// </summary>
        /// <value>The children.</value>
        public virtual IList<INode> Children
        {
            get
            {
                return this.Contents;
            }
        }

        /// <summary>
        /// Gets the values of the custom fields
        /// </summary>
        public virtual IList<FieldValue> FieldValues { get; set; }

        /// <summary>
        /// Gets the comments of the content
        /// </summary>
        public virtual IList<Comment> Comments { get; set; }

        /// <summary>
        /// Obtiene o establece el titulo de la página donde se va a mostrar el contenido.
        /// <remarks>Esta propiedad se debe usar solo para la gestión del SEO http://www.w3schools.com/html/html_meta.asp </remarks>
        /// </summary>
        public virtual CultureString MetaTitle { get; set; }

        /// <summary>
        /// Obtiene o estable la metaetiqueta description de la página donde se va a mostrar el contenido.
        /// <remarks>Esta propiedad se debe usar solo para la gestión del SEO http://www.w3schools.com/html/html_meta.asp </remarks>
        /// </summary>
        public virtual CultureString MetaDescription { get; set; }

        /// <summary>
        /// Obtiene o establece los valores de la metaetiqueta Keywords de la páguina donde se va a mostrar el contenido.
        /// <remarks>Esta propiedad se debe usar solo para la gestión del SEO http://www.w3schools.com/html/html_meta.asp </remarks>
        /// 
        /// </summary>
        public virtual IList<MetaTagListElement> MetaKeyWords { get; set; }

        /// <summary>
        /// Obtiene o establece los niveles de permisos en el contenido.
        /// <remarks>Esta propiedad se debe usar solo para la gestión del SEO http://www.w3schools.com/html/html_meta.asp </remarks>
        /// 
        /// </summary>
        public virtual string RiskLevelInformation { get; set; }

        /// <summary>
        /// Obtiene o establece el motivo al seleccionar un nivel de permisos en el contenido.
        /// <remarks>Esta propiedad se debe usar solo para la gestión del SEO http://www.w3schools.com/html/html_meta.asp </remarks>
        /// 
        /// </summary>
        public virtual string MotiveRiskInformation { get; set; }

        /// <summary>
        /// Obtiene o establece la fecha de expiracion de los permisos en el contenido.
        /// <remarks>Esta propiedad se debe usar solo para la gestión del SEO http://www.w3schools.com/html/html_meta.asp </remarks>
        /// 
        /// </summary>
        public virtual string ExpiryDateRiskInformation { get; set; }

        /// <summary>
        /// Obtiene o establece si se ha asignado anteriormente los permisos en el contenido.
        /// <remarks>Esta propiedad se debe usar solo para la gestión del SEO http://www.w3schools.com/html/html_meta.asp </remarks>
        /// 
        /// </summary>
        public virtual bool IsAssingPermission { get; set; }
        /// <summary>
        /// Obtiene o establece si se ha ejecutado los permisos en el contenido.
        /// <remarks>Esta propiedad se debe usar solo para la gestión del SEO http://www.w3schools.com/html/html_meta.asp </remarks>
        /// 
        /// </summary>
        public virtual bool IsExecutePermission { get; set; }

        /// <summary>
        /// Fecha Global de Workflow.
        /// </summary>
        /// <value>The schemas.</value>
        public virtual string GlobalDate { get; set; }

        /// <summary>
        /// Fecha Local de Workflow.
        /// </summary>
        /// <value>The schemas.</value>
        public virtual string LocalDate { get; set; }


        /// <summary>
        /// Gets the schemas. Es decir, las secciones de metadatos.
        /// </summary>
        /// <value>The schemas.</value>
        public virtual IList<Schema> Schemas
        {
            get
            {
                if (this.schemas == null)
                {
                    this.schemas = new List<Schema>();
                    foreach (var fieldValue in this.FieldValues)
                    {
                        if (!this.schemas.Contains(fieldValue.Field.Schema))
                        {
                            this.schemas.Add(fieldValue.Field.Schema);
                        }
                    }
                }
                return this.schemas;
            }
        }

        /// <summary>
        /// Gets the metadata. Un diccionario con los campos y los valores.
        /// </summary>
        /// <value>The metadata dictionary.</value>
        [Field(Index.UnTokenized, Store = Store.Yes)]
        [FieldBridge(typeof(MetadataBridge))]
        public virtual IDictionary<IProperty, IPropertyValue> Metadata
        {
            get
            {
                if (this.metaData == null)
                {
                    this.metaData = new Dictionary<IProperty, IPropertyValue>();
                    foreach (var fieldValue in this.FieldValues)
                    {
                        if (metaData.Keys.Contains(fieldValue.Field))
                        {
                            var value = string.Format(CultureInfo.InvariantCulture, "{0},{1}", metaData[fieldValue.Field].Value, fieldValue.Value);
                            metaData.Remove(fieldValue.Field);
                            fieldValue.Value = value;
                            metaData.Add(fieldValue.Field, fieldValue);
                        }
                        else
                        {
                            this.metaData.Add(fieldValue.Field, fieldValue);
                        }
                    }
                }
                return this.metaData;
            }
        }

        /// <summary>
        /// Indica si se va a cachear la ACL para este contenido. Las ventajas de cachear la ACL
        /// es que el acceso es más rápido pero como contrapartida, la reasignación de permisos es
        /// más compleja, así que en general, de desactiva para nodos finales (p.ej. ficheros o documentos)
        /// y se activa para nodos contenedores (p.ej. expedientes o carpetas).
        /// No es mala política activar la caché en general pero hay que tener en cuenta las consideraciones
        /// anteriores. Impedir la generación de caches para un nodo implica que no se generará para
        /// ninguno de sus subnodos.        
        /// </summary>
        [AuditIgnore]
        public override bool HasCachedAcl
        {
            get { return true; }
            set { hasAclCache = value; }
        }

        /// <summary>
        /// Adds a content to the Contents collection and establishes the parent-child
        /// relationship properly.
        /// </summary>
        /// <param name="item">The content to add.</param>
        public virtual void AddChildren(INode item)
        {
            if (item != null)
            {
                this.Contents.Add(item);
                item.Parent = this;
            }
        }

        /// <summary>
        /// Remove a content from the Contents collection, and the content parent relation
        /// </summary>
        /// <param name="item">The content to remove</param>
        public virtual void RemoveChildren(INode item)
        {
            if (item != null)
            {
                this.Contents.Remove(item);
                item.Parent = null;
            }
        }

        /// <summary>
        /// Devuelve todos los contenidos de un tipo T
        /// </summary>
        /// <typeparam name="T">Tipo de contenido a buscar</typeparam>
        /// <returns>Los contenidos de un determinado tipo</returns>
        public virtual IList<T> GetContents<T>() where T : StaticContent
        {
            // TODO :: Que no dependa de NHibernate... pero ¿cómo sino?
            // Esto rompe cualquier regla de decencia de código, responsabilidades, etc.
            try
            {
                var session = new NHibernate.Burrow.BurrowFramework().GetSession(typeof(T));
                string query = string.Format("from {0} where Parent=:parent", typeof(T).FullName);
                var hql = session.CreateQuery(query).SetParameter("parent", this);
                //hql.SetFlushMode(NHibernate.FlushMode.Commit); // Performance
                var list = hql.List<T>();
                return list;
            }
            catch (NHibernate.Burrow.Exceptions.ConversationUnavailableException)
            {
                var contents = from c in this.Contents
                               where c.GetType().IsAssignableFrom(typeof(T))
                               select c as T;
                return contents.ToList();
            }
            catch (NHibernate.TransientObjectException)
            {
                var contents = from c in this.Contents
                               where c.GetType().IsAssignableFrom(typeof(T)) || c.GetType().IsSubclassOf(typeof(T))
                               select c as T;
                return contents.ToList();
            }

            // -- Never gonna give you up, never gonna let you down --
        }

        /// <summary>
        /// Devuelve un listado de todos los contenidos hijos.
        /// Por defecto devuelve lo mismo que Children pero está pensada para ser sobreescrita
        /// por versiones más eficientes y concretas para cada contenido.
        /// Por ejemplo, una carpeta unirá las listas del resultado de GetContents&lt;T&gt; de modo
        /// que solo busque Documentos, Carpetas y Expedientes.
        /// </summary>
        public virtual IList<StaticContent> GetContents()
        {
            return this.Children.Cast<StaticContent>().ToList();
        }

        /// <summary>
        /// Obtiene el número bruto de elementos que contiene este contenido, recorriendo sus
        /// hijos recursivamente.
        /// </summary>
        /// <returns></returns>
        public virtual int GetChildCount(bool recursive)
        {
            int count = this.Contents.Count;
            if (!recursive)
            {
                return count;
            }

            foreach (var content in this.Contents)
            {
                count += content.GetChildCount(true);
            }
            return count;
        }

        /// <summary>
        /// Obtiene el número bruto de elementos que contiene este contenido, recorriendo sus
        /// hijos recursivamente.
        /// </summary>
        /// <returns></returns>
        public virtual int GetChildCount<T>(bool recursive) where T : class, INode
        {
            IEnumerable<T> validContents = GetValidContentsForCount<T>();
            int count = validContents.Count();
            if (!recursive)
            {
                return count;
            }
            count += this.Contents.Sum(content => content.GetChildCount<T>(true));
            return count;
        }

        protected virtual IEnumerable<T> GetValidContentsForCount<T>() where T : class, INode
        {
            return from c in this.Contents
                   where c.GetType().IsAssignableFrom(typeof(T))
                   select c as T;
        }

        public override string ToString()
        {
            return this.Name;
        }

        public virtual int CompareTo(object obj)
        {
            var other = obj as StaticContent;

            if (other == null)
            {
                return 1;
            }

            return string.Compare(other.Code, this.Code, StringComparison.Ordinal);
        }

        /// <summary>
        /// ***NOTA IMPORTANTE*** NO INSERTAR REGISTROS A ESTA PROPIEDAD, USAR: _AclEntries
        /// </summary>
        /// <returns>AclCacheEntry</returns>
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(AclCacheBridge))]
        public virtual IList<AclCacheEntry> AclEntries {
            get {
                if (_AclEntries == null)
                    return new List<AclCacheEntry>();
                return _AclEntries.Where(x => x.IsRemoved == false).ToList(); 
            }
            set { _AclEntries = value; }
        }

        /// <summary>
        /// ***NOTA IMPORTANTE*** SI DESEA SABER LOS PERMISOS VIGENTES USAR: AclEntries
        /// </summary>
        /// <returns>AclCacheEntry</returns>
        public virtual IList<AclCacheEntry> _AclEntries { get; set; }

        /// <summary>
        /// Indica si el documento se encuentra en papelera de reciclaje
        /// </summary>
        /// <returns>Esta en papelera</returns>
        [HideSearchField] 
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual bool IsRemoved { get; set; }
    }
}