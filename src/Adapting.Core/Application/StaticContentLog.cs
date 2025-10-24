namespace Adapting.Core.Application
{
    using System;
    using Common;
    using Contents;
    using Membership;

    /// <summary>
    /// Representa una estadística sobre un contenido estático
    /// </summary>
    public class StaticContentLog : PersistentObject
    {
        /// <summary>
        /// Obtiene o establece el usuario al que se contabiliza la estadística
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// Obtiene o establece el contenido estático 
        /// </summary>
        public virtual StaticContent StaticContent { get; set; }

        /// <summary>
        /// Obtiene o establece la fecha y hora en que tuvo lugar
        /// </summary>
        public virtual DateTime Date { get; set; }

        /// <summary>
        /// Obtiene o estable la ip del usuario
        /// </summary>
        public virtual string Ip { get; set; }
        
        /// <summary>
        /// Gets or sets the target type name of the event.
        /// </summary>
        /// <value>The target type name.</value>
        public virtual Type Target { get; set; }

        /// <summary>
        /// Gets or sets the module name
        /// </summary>
        public virtual string Module { get; set; }
    }
}