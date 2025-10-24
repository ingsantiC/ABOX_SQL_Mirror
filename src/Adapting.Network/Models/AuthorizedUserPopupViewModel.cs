namespace Adapting.Network.Models
{
    using Core.Contents;
    using Core.Membership;
    using Dialogs;

    public class AuthorizedUserPopupViewModel : DialogViewModel<User>
    {

        public string SelectedIds { get; set; }
        public string SelectedIdsToChoose { get; set; }
        public bool SingleResult { get; set; }
        public StaticContent Content { get; set; }
        public string LabelName { get; set; }
        public string notifyType { get; set; }
    }
}
