namespace Adapting.Network.Models.Contents
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;

    public class StaticContentCategoryFilter : IViewFilter<StaticContentCategory>
    {
        public IList<StaticContentCategory> SelectedParents { get; set; }

        public bool CanEdit { get; set; }

        public StaticContentCategory Parent { get; set; }

        public string FilterString { get; set; }

        public string Code { get; set; }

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
        public IEnumerable<StaticContentCategory> Apply(IEnumerable<StaticContentCategory> collection)
        {
            if (!string.IsNullOrEmpty(this.FilterString))
            {
                collection = collection.Where(x => x.Name.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(this.Code))
            {
                collection = collection.Where(x => x.Code.RemoveAccentsAndLowercase().Contains(this.Code.RemoveAccentsAndLowercase()));
            }

            if (this.Parent != null)
            {
                collection = collection.Where(x => x.Parent == this.Parent);
            }

            return collection;
        }

        /// <summary>
        /// Devuelve un valor indicando si el filtro está activo.
        /// </summary>
        /// <value><c>true</c> si está activo; de lo contrario, <c>false</c>.</value>
        public bool IsActive
        {
            get { return (!string.IsNullOrEmpty(this.FilterString) || !string.IsNullOrEmpty(this.Code)) || this.Parent != null; }
        }

        /// <summary>
        /// Indica el tamaño del paginador, para conservarlo tras aplicar el filtro
        /// </summary>
        public int PageSize { get; set; }
    }
}
