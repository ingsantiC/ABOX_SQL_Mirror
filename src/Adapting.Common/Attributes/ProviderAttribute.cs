namespace Adapting.Common.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Interfaces;

    /// <summary>
    /// Atributo para indicar a MEF que exporte este elemento como un <see cref="IProvider" />.
    /// </summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class ProviderAttribute : ExportAttribute
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="ProviderAttribute" />.
        /// </summary>
        public ProviderAttribute() : base(typeof(IProvider))
        {
        }
    }
}
