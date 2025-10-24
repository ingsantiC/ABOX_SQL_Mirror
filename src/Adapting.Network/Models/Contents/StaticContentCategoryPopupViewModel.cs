namespace Adapting.Network.Models.Contents
{
    using Core.Contents;
    using Dialogs;

    public class StaticContentCategoryPopupViewModel : DialogViewModel<StaticContentCategory>
    {
        public string SelectedIds { get; set; }

        public string PopupName { get; set; }
    }
}
