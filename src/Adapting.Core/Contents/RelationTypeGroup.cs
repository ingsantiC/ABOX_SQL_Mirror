namespace Adapting.Core.Contents
{
    using System;
    public class RelationTypeGroup
    {
        public virtual Guid Id { get; protected set; }
        /// <summary>
        /// Obtiene o establece el nombre del grupo de tipos de relación
        /// </summary>
        public virtual string Name { get; set; }
        /// <summary>
        /// Obtiene o establece el tipo de relación para el contenido origen
        /// </summary>
        public virtual RelationType RelationTypeForSourceContent { get; set; }
        /// <summary>
        /// Obtiene o establece el tipo de relación para el contenido final
        /// </summary>
        public virtual RelationType RelationTypeIdForTargetContent { get; set; }
    }
}
