namespace Adapting.Network.Models 
{
    using System.Collections.Generic;

    using Adapting.Core.Contents;
    using Adapting.Core.Interfaces;

    using Core.Metadata;
    using Core.Web.Models;

    public class ResetWorkflowModel : ListViewModel<StaticContent>
    {
        /// <summary>
        /// Tipo de contenido del que se van a resetear todos los contenidos
        /// </summary>
        public EntityTypeBase EntityType;


        /// <summary>
        /// Url desde donde se ha invocado el reseteo de contenidos
        /// </summary>
        public string UrlReferrer;
    }
}
