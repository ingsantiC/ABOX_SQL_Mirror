using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Network.Services
{
    using System.Web;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Models;
    using Core.Web.Providers;

    public class RenderFileService : IRenderFileService
    {
        public ContentPresentationProvider PresentationProvider { get; set; }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        public void Initialize()
        {
            
        }

        /// <summary>
        /// Renderiza un listado de descargables
        /// </summary>
        /// <param name="model"></param>
        /// <param name="controller"></param>
        /// <returns></returns>
        public MvcHtmlString RenderListDownloadFile(RenderListViewModel<DownloadFile> model, Controller controller)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation(new DownloadFile());

            if (contentPresentation != null)
            {
                sb.Append(
                    contentPresentation.GetListPresentation(controller, model).ToString());
            }

            return new MvcHtmlString(HttpUtility.HtmlDecode(sb.ToString()));
        }
    }
}
