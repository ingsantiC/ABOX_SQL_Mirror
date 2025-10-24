namespace Adapting.Network.Models.Search
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Membership;
    using Core.Search;

    public class SavedSearchFilter : IViewFilter<SavedSearch>
    {
        public IList<SavedSearchCategory> Categories { get; set; }
        public SavedSearchCategory CurrentCategory { get; set; }

        public bool CanCreateCategory { get; set; }

        public string SearchString { get; set; }
        public User Author { get; set; }
        public string CategoryString { get; set; }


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
        public IEnumerable<SavedSearch> Apply(IEnumerable<SavedSearch> collection)
        {
            if (!string.IsNullOrEmpty(SearchString))
            {
                collection =
                    collection.Where(
                        x => x.Name.RemoveAccentsAndLowercase().Contains(this.SearchString.RemoveAccentsAndLowercase()) || (x.Code != null && x.Code.RemoveAccentsAndLowercase().Contains(SearchString.RemoveAccentsAndLowercase())));
            }

            if (CurrentCategory != null)
            {
                collection = collection.Where(x => x.SavedSearchCategory != null &&
                                                   x.SavedSearchCategory.Code == CurrentCategory.Code);
            }

            return collection;
        }

        /// <summary>
        /// Devuelve un valor indicando si el filtro está activo.
        /// </summary>
        /// <value><c>true</c> si está activo; de lo contrario, <c>false</c>.</value>
        public bool IsActive
        {
            get { return (!string.IsNullOrEmpty(SearchString) || Author != null || CurrentCategory != null); }
        }
    }
}
