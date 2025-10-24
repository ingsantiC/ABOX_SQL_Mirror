namespace Adapting.Core.Membership
{
    using System.Collections.Generic;
    using System.Threading;
    using Metadata;

    /// <summary>
    /// Tipo de usuario, para asignación de metadatos principalmente.
    /// </summary>
    public class UserType : EntityTypeBase
    {
        public static string RootCode = "RootUserType";
        public static string RootId = "be89a9ae-dad5-46f2-bf36-8bac080ad49f";
        public static string PassiveCode = "PAS";

        /// <summary>
        /// Initializes a new instance of the <see cref="UserType"/> class.
        /// </summary>
        public UserType()
        {
            Entity = "User";
            Schemas = new List<Schema>();
            Users = new List<User>();
            Roles = new List<Role>();

            // Por defecto un tipo de usuarios será Activo
            this.IsPassive = false;
        }

        /// <summary>
        /// Indica si los usuarios del tipo son Pasivos (consumidores) o Activos
        /// Importante para poder medir número de usuarios para la asignación de licencias
        /// </summary>
        public virtual bool IsPassive { get; set; }

        /// <summary>
        /// Obtiene o establece los roles asociados al tipo de usuario
        /// </summary>
        public virtual IList<Role> Roles { get; set; }

        /// <summary>
        /// Obtiene o establece los usuarios del tipo
        /// </summary>
        public virtual IList<User> Users { get; set; }

        public override string ToString()
        {
            return this.Name.ToString(Thread.CurrentThread.CurrentCulture.Name);
        }

    }
}