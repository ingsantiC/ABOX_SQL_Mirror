using System;
using Adapting.Common.Attributes;

namespace Adapting.Document.Domain
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Threading;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Template;

    [RegistryEntity(IsSearchable = false, IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "DocumentType", Namespace = "Adapting.Document.Domain")]
    public class DocumentType : EntityTypeBase
    {
        /// <summary>
        /// Código con el que se identifica el tipo de documentos raíz, del que heredan todos
        /// </summary>
        public static string RootCode = "RootDocumentType";

        /// <summary>
        /// Imagen por defecto para representar gráficamente al tipo (docType.gif)
        /// </summary>
        public static string DefaultDocTypeImageId = "D817340A-AF9D-40F2-A72A-14C20B95507E";

        public DocumentType()
        {
            this.Entity = "Document";

            Children = new List<EntityTypeBase>();
            Schemas = new List<Schema>();
        }

        /// <summary>
        /// Indica si los documentos de este tipo se podrán versionar
        /// </summary>
        public virtual bool Versionable { get; set; }

        public virtual List<SelectListItem> ListClasses { get; set; }
       
        /// <summary>
        /// Indica si los documentos de este tipo podrán ser records
        /// </summary>
        public virtual bool Record { get; set; }

        /// <summary>
        /// Obtiene o establece la carpeta por defecto asociada al tipo
        /// </summary>
        public virtual Folder DefaultFolder { get; set; }
        
        /// <summary>
        /// Obtiene o establece las plantillas a partir de las cuales se van a poder 
        /// crear documentos de ese tipo
        /// </summary>
        public virtual IList<Template> FormTemplates { get; set; }

        public virtual bool OnlyForms { get; set; }

        /// <summary>
        /// Indica si el tipo pasado como argumento es hijo del tipo actual
        /// </summary>
        /// <param name="documentType"></param>
        /// <returns></returns>
        public virtual bool IsEqualsOrIsChildType(DocumentType documentType)
        {                    
            if (this.Equals(documentType))
            {
                return true;
            }

            var parentType = this.Parent;
            while (parentType != null && !parentType.Equals(documentType))
            {                
                parentType = parentType.Parent;
            }
            
            return parentType != null && parentType.Equals(documentType);
        }

        /// <summary>
        /// Returns a <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </returns>
        public override string ToString()
        {
            return this.Name.ToString(Thread.CurrentThread.CurrentCulture.Name);
        }
    }
}