namespace Adapting.Document.Domain
{
    using System;
    using Common;

    /// <summary>
    /// Representa una asociación entre un documento y un hueco del expediente
    /// </summary>
    public class CaseFolderHolder : PersistentObjectWithTypedId<Guid>
    {
        public virtual Document Document { get; set; }

        public virtual CaseFolder CaseFolder { get; set; }

        public virtual CaseFolderElement CaseFolderElement { get; set; }

        /// <summary>
        /// Indica si ya se ha generado la etiqueta con el código del hueco
        /// </summary>
        public virtual bool IsLabeled { get; set; }

        /// <summary>
        /// Indica si el documento linkado es una referencia o es el documento real
        /// </summary>
        public virtual bool IsReference { get; set; }

        public virtual DateTime? DateClassification { get; set; }

        public virtual bool IsRemove { get; set; }

        /// <summary>
        /// Determina si el hueco esta relleno o aún no
        /// </summary>
        public virtual bool IsFilled
        {
            get
            {
                return (Document != null);
            }
        }

        public virtual object Clone()
        {
            var cloned = new CaseFolderHolder
            {
                Id = Guid.Empty,
                CaseFolderElement = CaseFolderElement,
                Document = Document,
                CaseFolder = CaseFolder,
                IsReference = IsReference,
                IsRemove = IsRemove
            };

            return cloned;

        }        
    }
}
