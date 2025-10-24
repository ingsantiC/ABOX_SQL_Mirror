namespace Adapting.Common.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Configuration;

    /// <summary>
    /// Atributo para indicar a MEF que exporte este elemento como un <see cref="IRegistrar" />.
    /// </summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class RegistrarAttribute : ExportAttribute, IRegistrarMetadata
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="RegistrarAttribute" />.
        /// </summary>
        public RegistrarAttribute() : base(typeof(IRegistrar))
        {
            this.Priority = 0;
        }

        /// <summary>
        /// Prioridad, cuanto más alto más prioritario, por defecto es 0.
        /// </summary>
        public int Priority { get; set; }
    }
}
