namespace Adapting.Core.Web.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Representa un grupo de acciones relacionadas, normalmente son las acciones que aparecerán 
    /// en el marco derecho de la web
    /// </summary>
    public class RelatedActionsGroup
    {
        /// <summary>
        /// Obtiene o establece el título del grupo de acciones
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Obtiene no establece las acciones del grupo
        /// </summary>
        public IList<RelatedAction> RelatedActions { get; set; }

        public bool HasActionHidden { get; set; }
    }
}
