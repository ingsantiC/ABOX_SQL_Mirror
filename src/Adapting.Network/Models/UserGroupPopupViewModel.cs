using Adapting.Network.Models.Dialogs;

namespace Adapting.Network.Models
{
    using Core.Membership;

    public class UserGroupPopupViewModel : DialogViewModel<UserGroup>
    {
        public string SelectedIds { get; set; }

        public string LabelName { get; set; }

        public bool SingleResult { get; set; }
    }
}
