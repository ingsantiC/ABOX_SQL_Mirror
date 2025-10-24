namespace Adapting.Core.Web.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Common.Interfaces;
    using Tags;

    ///<summary>
    /// Usado para registrar filtros de etiquetados
    ///</summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class FilterTagAttribute : ExportAttribute, IFilterTagMetadata
    {
        ///<summary>
        /// </summary>
        ///<param name="entityType">Tipo de la entidad del filtro de etiquetado</param>
        public FilterTagAttribute(Type entityType): base(typeof(IFilterTag))
        {
            this.EntityType = entityType;
        }

        public Type EntityType { get; private set; }
    }
}
