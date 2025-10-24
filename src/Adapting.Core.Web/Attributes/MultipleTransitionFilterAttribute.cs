namespace Adapting.Core.Web.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Common.Interfaces;
    using Interfaces;

    ///<summary>
    /// Usado para registrar filtros de las transiciones múltiples
    ///</summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class MultipleTransitionFilterAttribute : ExportAttribute, IFilterMultipleTransitionMetadata
    {
        ///<summary>
        /// </summary>
        ///<param name="entityType">Tipo de la entidad del filtro de etiquetado</param>
        public MultipleTransitionFilterAttribute(Type entityType): base(typeof(IMultipleTransitionFilter))
        {
            this.EntityType = entityType;
        }

        public Type EntityType { get; private set; }
    }
}
