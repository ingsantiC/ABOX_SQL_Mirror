namespace Adapting.Network.Models.Search
{
    using Core.Search;
    using Core.Web.Models;

    public class SavedSearchCategoriesListViewModel : ListViewModel<SavedSearchCategory>
    {
        public bool CanCreateCategory { get; set; }
    }
}
