namespace Adapting.Common.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Interfaces;

    /// <summary>
    /// Atributo para indicar a MEF que exporte este elemento como un <see cref="ICodeGenerator" />.
    /// </summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class CodeGeneratorAttribute : ExportAttribute, ICodeGeneratorMetadata
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="CodeGeneratorAttribute" />.
        /// </summary>
        /// <param name="targetType">Tipo al que aplica el generador.</param>
        public CodeGeneratorAttribute(Type targetType) : base(typeof(ICodeGenerator))
        {
            this.TargetType = targetType;
        }

        /// <summary>
        /// nombre del generador
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Descripción del generador
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Tipo del generador
        /// </summary>
        public Type TargetType { get; private set; }
    }
}
