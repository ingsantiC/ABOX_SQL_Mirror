namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Adapting.Document.Domain;
    using Adapting.Common.Interfaces;
    using System.Linq;
    using Common.Util;

    public class CaseFolderHolderFilter : IViewFilter<CaseFolderHolder>
    {
        public string FilterString { get; set; }

        /// <summary>
        /// Indica si se muestran solo los elementos ya linkados
        /// </summary>
        public bool ShowOnlyLinked { get; set; }

        public int PageSize { get; set; }

        /// <summary>
        /// Valida los datos del filtro.
        /// </summary>
        public void Validate()
        {
        }

        /// <summary>
        /// Aplica el filtro a la colección especificada.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <returns>La colección filtrada.</returns>
        public IEnumerable<CaseFolderHolder> Apply(IEnumerable<CaseFolderHolder> collection)
        {

            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.CaseFolderElement.Name.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()) || (x.IsFilled && (x.Document.Title.SingleString.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()) || x.Document.Code.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()))));
            }

            if (ShowOnlyLinked)
            {
                collection = collection.Where(x => x.IsFilled);
            }

            return collection;
        }

        /// <summary>
        /// Devuelve un valor indicando si el filtro está activo.
        /// </summary>
        /// <value><c>true</c> si está activo; de lo contrario, <c>false</c>.</value>
        public bool IsActive
        {            
            get { return !(string.IsNullOrEmpty(FilterString)) || ShowOnlyLinked; }
        }
    }
}
