namespace Adapting.Common.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Interfaces;

    /// <summary>
    /// Atributo para indicar a MEF que exporte este elemento como un <see cref="IService" />.
    /// </summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class ServiceAttribute : ExportAttribute, IServiceMetadata
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="ServiceAttribute" />.
        /// </summary>
        public ServiceAttribute() : base(typeof(IService))
        {
        }
    }
}
