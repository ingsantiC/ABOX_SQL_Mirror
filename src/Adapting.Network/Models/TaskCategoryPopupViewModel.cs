namespace Adapting.Network.Models
{
    using Core.Tasks;
    using Dialogs;

    public class TaskCategoryPopupViewModel : DialogViewModel<TaskCategory>
    {
        public string SelectedIds { get; set; }

        public string PopupName { get; set; }
    }
}
