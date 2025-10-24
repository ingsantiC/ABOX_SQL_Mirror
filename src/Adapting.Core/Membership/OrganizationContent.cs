namespace Adapting.Core.Membership
{
    using Contents;

    /// <summary>
    /// Contenido asociado a una organización, para poder asignar metadatos a la misma.
    /// </summary>
    public class OrganizationContent : StaticContent
    {
        /// <summary>
        /// Gets the reference to the content.
        /// </summary>
        /// <value>The reference.</value>
        public override string Reference
        {
            get { return this.Organization.Name.ToLowerInvariant(); }
        }

        /// <summary>
        /// Gets or sets the organization.
        /// </summary>
        /// <value>The organization.</value>
        public virtual Organization Organization { get; set; }
    }
}