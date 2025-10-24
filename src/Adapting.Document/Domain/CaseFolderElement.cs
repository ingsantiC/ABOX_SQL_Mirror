using System;
using System.Collections.Generic;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;

namespace Adapting.Document.Domain
{
    using Common;
    using NHibernate.Validator.Constraints;

    /// <summary>
    /// Representa el hueco virtual de un expediente donde se insertará un documento
    /// </summary>
    [RegistryEntity(IsSearchable = false, IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    public class CaseFolderElement : PersistentObject
    {
        public CaseFolderElement()
        {
            this.HideRoles = new List<IEntity<Guid>>();
        }

        /// <summary>
        /// Obtiene o establece el nombre del hueco
        /// </summary>
        [NotNullNotEmpty]
        [Length(Min = 1, Max = 250)]
        public virtual string Name { get; set; }

        [Length(Min = 1, Max = 255)]
        public virtual string Code { get; set; }

        /// <summary>
        /// Obtiene o establece una breve descripción del contenido del hueco
        /// </summary>
        public virtual string Description { get; set; }

        /// <summary>
        /// Determina si el documento debe ser incluido obligatoriamente en el expediente
        /// </summary>
        public virtual bool Mandatory { get; set; }

        /// <summary>
        /// Indica la posición del elemento en los listados dentro del tipo
        /// </summary>
        public virtual int Position { get; set; }

        /// <summary>
        /// Obtiene o establece el número de documentos esperados
        /// </summary>
        public virtual int Cardinality { get; set; }

        public virtual string GetCardinalityText => Cardinality == 0 ? "∞" : Cardinality.ToString();

        /// <summary>
        /// Si tiene valor indica que este hueco no se puede rellenar hasta que no tenga asociado su prerequisito
        /// </summary>
        public virtual CaseFolderElement Prerequisite { get; set; }

        /// <summary>
        /// Obtiene o establece el tipo del documento esperado
        /// </summary>
        [NotNull]        
        public virtual DocumentType DocumentType { get; set; }

        /// <summary>
        /// Obtienen o establece el tipo del expedient al que pertenece el hueco
        /// </summary>
        public virtual CaseFolderType CaseFolderType { get; set; }

        /// <summary>
        /// Gets the roles that doesn't have permission to see the holder
        /// </summary>
        public virtual IList<IEntity<Guid>> HideRoles { get; set; }

        public override bool Equals(object obj)
        {
            var caseFolderElement = obj as CaseFolderElement;

            if (caseFolderElement != null && caseFolderElement.Code == this.Code)
            {
                return true;
            }
            
            return false;
        }
    }
}
