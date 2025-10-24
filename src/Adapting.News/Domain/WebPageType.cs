namespace Adapting.News.Domain
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Core.Metadata;
    using Core.Template;

    [DataContract(Name = "WebPageType", Namespace = "Adapting.News.Domain")]
    public class WebPageType : EntityTypeBase
    {
        /// <summary>
        /// Código con el que se identifica el tipo de carpata raíz, del que heredan todos
        /// </summary>
        public static string RootCode = "RootWebPageType";

        /// <summary>
        /// Imagen por defecto para representar gráficamente al tipo (docType.gif)
        /// </summary>
        public static string DefaultWebPageTypeImageId = "D817340A-AF9D-40F2-A72A-14C20B95507E";

        public WebPageType()
        {
            this.Entity = "WebPage";

            Schemas = new List<Schema>();
            Children = new List<EntityTypeBase>();
        }                       
    }
}
