namespace Adapting.Network.Services
{
    using System.Web.Mvc;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Web.Models;

    public interface IRenderFileService : IService
    {
        /// <summary>
        /// Renderiza un listado de descargables
        /// </summary>
        /// <param name="model"></param>
        /// <param name="controller"></param>
        /// <returns></returns>
        MvcHtmlString RenderListDownloadFile(RenderListViewModel<DownloadFile> model, Controller controller);
    }
}
