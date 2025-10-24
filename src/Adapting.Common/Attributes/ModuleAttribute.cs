namespace Adapting.Common.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Interfaces;

    /// <summary>
    /// This attribute allows a module to declate its metadata.
    /// </summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class ModuleAttribute : ExportAttribute, IModuleMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleAttribute"/> class.
        /// </summary>
        public ModuleAttribute() : base(typeof(IModule))
        {
            this.Name = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleAttribute"/> class.
        /// </summary>
        /// <param name="name">The name of the module.</param>
        public ModuleAttribute(string name) : base(typeof(IModule))
        {
            this.Name = name;
        }

        /// <summary>
        /// Gets the name of the module.
        /// </summary>
        public string Name { get; private set; }
    }
}