namespace Adapting.Common.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Interfaces;

    /// <summary>
    /// Registrará aquellas entidades que se puedan importar
    /// </summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class ImportableAttribute : ExportAttribute, ISerializerMetadata
    {
        /// <summary>
        /// Tipo de la entidad exportable
        /// </summary>
        public Type EntityType { get; private set; }

        ///<summary>
        /// </summary>
        ///<param name="entityType">Tipo de la entidad del serializador</param>
        public ImportableAttribute(Type entityType) : base(typeof(IImportSerializer))
        {
            this.EntityType = entityType;
        }
    }
}
