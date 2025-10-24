namespace Adapting.Common.Attributes
{
    using System;

    /// <summary>
    /// Representa una acción que puede ser implementada directamente desde el gestor de entradas de menú
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class HideSearchFieldAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IsVisibleAttribute"/> class.
        /// </summary>
        public HideSearchFieldAttribute()
        {
            
        }
    }
}