namespace Adapting.Common.Attributes
{
    using System.ComponentModel.Composition;
    using Interfaces;
    using System;

    ///<summary>
    /// Usado para registrar serializadores de un tipo de entidad
    ///</summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class SerializerAttribute : ExportAttribute, ISerializerMetadata
    {
        ///<summary>
        /// </summary>
        ///<param name="entityType">Tipo de la entidad del serializador</param>
        public SerializerAttribute(Type entityType) : base(typeof(IExportSerializer))
        {
            this.EntityType = entityType;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type EntityType { get; private set; }
    }
}
