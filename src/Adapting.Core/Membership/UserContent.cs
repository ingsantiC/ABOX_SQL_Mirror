namespace Adapting.Core.Membership
{
    using Contents;

    /// <summary>
    /// Contenido asociado a un usuario, para poder asignar metadatos al mismo.
    /// </summary>
    public class UserContent : StaticContent
    {
        /// <summary>
        /// Gets the reference to the content.
        /// </summary>
        /// <value>The reference.</value>
        public override string Reference
        {
            get { return this.User.UserName.ToLowerInvariant(); }
        }

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        /// <value>The user associated.</value>
        public virtual User User { get; set; }
    }
}