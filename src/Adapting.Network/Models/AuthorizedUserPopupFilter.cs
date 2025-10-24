namespace Adapting.Network.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Membership;

    public class AuthorizedUserPopupFilter : IViewFilter<User>
    {
        public string SearchString { get; set; }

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
        public IEnumerable<User> Apply(IEnumerable<User> collection)
        {
            if (!string.IsNullOrEmpty(this.SearchString))
            {
                collection =
                    collection.Where(
                        x =>
                        x.FullName.RemoveAccentsAndLowercase().Contains(this.SearchString.RemoveAccentsAndLowercase()));
            }
            return collection;
        }

        /// <summary>
        /// Devuelve un valor indicando si el filtro está activo.
        /// </summary>
        /// <value><c>true</c> si está activo; de lo contrario, <c>false</c>.</value>
        public bool IsActive
        {
            get { return !string.IsNullOrEmpty(this.SearchString); }
        }
    }
}
