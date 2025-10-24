// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2009-04-17</date>
// <summary>Management Entity Attribute</summary>

namespace Adapting.Common.Attributes
{
    using System;

    /// <summary>
    /// Este atributo servirá para representar aquellos controladores que gestionan alguna entidad, 
    /// y por lo tanto se le pueden aplicar permisos
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class ManagesEntityAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ManagesEntityAttribute"/> class.
        /// </summary>
        /// <param name="entityName">The name of the permission.</param>
        public ManagesEntityAttribute(string entityName)
        {
            this.EntityName = entityName;
        }

        /// <summary>
        /// Gets the name of the permission.
        /// </summary>
        /// <value>The description.</value>
        public string EntityName { get; private set; }
    }
}