namespace Adapting.Network.Models.Membership
{
    using Core.Membership;
    using Dialogs;

    public class RolePopupViewModel : DialogViewModel<Role>
    {
        /// <summary>
        /// Obtiene/Establece el rol todos.
        /// </summary>
        /// <value>
        /// Role todos.
        /// </value>
        public Role AllRole { get; set; }

        /// <summary>
        /// Obtiene/Establece el rol registrado.
        /// </summary>
        /// <value>
        /// Rol registrado.
        /// </value>
        public Role RegisteredRole { get; set; }

        public string SelectedIds { get; set; }

        public string LabelName { get; set; }

        public bool SingleResult { get; set; }
    }
}
