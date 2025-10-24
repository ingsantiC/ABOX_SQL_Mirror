namespace Adapting.Network.Models.Membership
{
    using Core.Membership;
    using Core.Web.Models;

    public class UserTypeListViewModel : ListViewModel<UserType>
    {
        /// <summary>
        /// Otinie/establece un valor que indica si es posible crear un tipo de usuario.
        /// </summary>
        /// <value>
        /// 	<c>true</c> si es posible crear un tipo de usuario; de lo contrario, <c>false</c>.
        /// </value>
        public bool CanNewUserType { get; set; }
    }
}
