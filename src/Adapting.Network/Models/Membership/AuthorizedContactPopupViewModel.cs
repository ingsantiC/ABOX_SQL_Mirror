namespace Adapting.Network.Models.Membership
{
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Network.Models.Dialogs;

    public class AuthorizedContactPopupViewModel : DialogViewModel<Contact>
    {
        public string SelectedIds { get; set; }
        public bool SingleResult { get; set; }
        public StaticContent Content { get; set; }
    }
}
