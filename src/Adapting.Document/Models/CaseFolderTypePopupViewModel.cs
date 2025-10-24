namespace Adapting.Document.Models
{
    using Adapting.Document.Domain;
    using Adapting.Network.Models.Dialogs;

    public class CaseFolderTypePopupViewModel : DialogViewModel<CaseFolderType>
    {
        public string SelectedIds { get; set; }
    }
}
