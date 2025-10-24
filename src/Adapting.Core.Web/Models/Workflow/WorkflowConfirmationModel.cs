namespace Adapting.Core.Models.Workflow
{
    using System;
    using Core.Web.Models;

    public class WorkflowConfirmationModel : BaseViewModel
    {
        public string CurrentState { get; set; }

        public string NextState { get; set; }

        public string TransitionName { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del elemento sobre el que actúa el workflow (ejem: Título del documento)
        /// </summary>
        public string ItemName { get; set; }

        public Guid ItemId { get; set; }

        public string ItemCode { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la entidad sobre la que actúa el workflow (ej: documento, noticia, etc.)
        /// </summary>
        public string EntityName { get; set; }

        /// <summary>
        /// Obtiene o establece la url desde donde se llamó al cambio de estado
        /// </summary>
        public string UrlReferer { get; set; }

        public string Version { get; set; }

        public string[] Cultures { get; set; }

    }
}
