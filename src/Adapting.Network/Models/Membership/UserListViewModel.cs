namespace Adapting.Network.Web.Models.Membership
{
    using Core.Membership;
    using Core.Web.Models;

    public class UserListViewModel : NhListViewModel<User>
    {
        ///// <summary>
        ///// Obtiene o establece el filtro de búsqueda para el listado de usuarios
        ///// </summary>

        public bool CanNewUser { get; set; }
    }
}
