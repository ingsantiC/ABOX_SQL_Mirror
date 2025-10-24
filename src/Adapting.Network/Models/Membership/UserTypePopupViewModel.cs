namespace Adapting.Network.Models.Membership
{
    using Core.Membership;
    using Dialogs;

    public class UserTypePopupViewModel : DialogViewModel<UserType>
    {
        public string SelectedIds { get; set; }
    }
}
