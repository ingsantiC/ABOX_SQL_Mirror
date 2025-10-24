namespace Adapting.Document.Models
{
    using Core.Web.Models;
    using Domain;

    public class KeywordPopupViewModel : DialogViewModelBase<Keyword>
    {
        public string SelectedIds { get; set; }

        public bool EntityTypeFilter { get; set; }

        public string EntityTypeFilterCode { get; set; }

    }
}
