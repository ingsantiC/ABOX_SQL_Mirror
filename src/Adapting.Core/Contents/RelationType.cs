namespace Adapting.Core.Contents
{
    using Common;
    using System;
    public class RelationType
    {
        public virtual Guid Id { get; protected set; }
        /// <summary>
        /// Obtiene o establece el código del tipo de relación
        /// </summary>
        public virtual string Code { get; set; }
        /// <summary>
        /// Obtiene o establece el nombre del tipo de relación
        /// </summary>
        public virtual string Name { get; set; }
        /// <summary>
        /// Obtiene o establece el nombre del ícono del tipo de relación
        /// </summary>
        public virtual string Icon { get; set; }
        /// <summary>
        /// Obtiene o establece el nombre de la clase CSS del tipo de relación
        /// </summary>
        public virtual string ClassName { get; set; }
    }
}
