namespace Adapting.Core.Web.Assets
{
    using System.IO;
    using System.Web;

    public class AssetHandler : IHttpHandler
    {
        private AssetRepository repository;

        public AssetHandler(AssetRepository repository)
        {
            this.repository = repository;
        }

        public AssetHandler() : this(new AssetRepository())
        {
        }

        /// <summary>
        /// Permite el procesamiento de solicitudes Web HTTP mediante un HttpHandler personalizado que implementa la interfaz <see cref="T:System.Web.IHttpHandler"/>.
        /// </summary>
        /// <param name="context">Objeto <see cref="T:System.Web.HttpContext"/> que proporciona referencias a los objetos de servidor intrínsecos (por ejemplo, Request, Response, Session y Server) utilizados para atender las solicitudes HTTP.</param>
        public void ProcessRequest(HttpContext context)
        {
            var id = context.Request.QueryString["id"];

            if (!string.IsNullOrEmpty(id))
            {
                var holder = repository.Load(id);

                if (!string.IsNullOrEmpty(holder.Content))
                {
                    var response = context.Response;

                    response.ContentType = holder.Asset.ContentType;

                    using (var writer = new StreamWriter(response.OutputStream))
                    {
                        writer.Write(holder.Content);
                    }
                }
            }
        }

        /// <summary>
        /// Obtiene un valor que indica si otra solicitud puede utilizar la instancia de <see cref="T:System.Web.IHttpHandler"/>.
        /// </summary>
        /// <value></value>
        /// <returns>
        /// true si se puede volver a utilizar la instancia de <see cref="T:System.Web.IHttpHandler"/>; en caso contrario, false.
        /// </returns>
        public bool IsReusable
        {
            get { return false; }
        }
    }
}
