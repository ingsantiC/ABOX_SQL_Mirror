using System;
using System.Web;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Settings;

namespace Adapting.Archivo.Binders
{
    public class ContainerViewModelBinder : IFilteredModelBinder
    {
        public IGlobalSettings GlobalSettings { get; set; }
        public IArchivoService ArchivoService { get; set; }
        public IServiceService ServiceService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            HttpRequestBase request = controllerContext.HttpContext.Request;

            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as ContainerViewModel ?? new ContainerViewModel();

            model.Id = helper.BindGuid("Id");
            model.Code = helper.BindText("Id");
            model.DocumentPageInfo = new ListInfo();


            if (model.Id == Guid.Empty)
            {
                if(model.Code==string.Empty || model.Code.Equals("undefined"))
                {
                    model.Item = ArchivoService.GetRootContainer();
                }
                else
                {
                    model.Item = ArchivoService.GetContainer(model.Code);
                }
            }
            else
            {
                model.Item = ArchivoService.GetContainer(model.Id);
            }
            
            
            
            //Paginador de documentos
            int documentpage;
            
            model.DocumentPageInfo.Page = int.TryParse(request.QueryString["documentpage"], out documentpage)
                                               ? documentpage
                                               : 1;

            int documentpageSize;

            model.DocumentPageInfo.PageSize = int.TryParse(request.QueryString["documentpageSize"],
                                                            out documentpageSize)
                                                   ? documentpageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;
            model.SubContainersListInfo = new ListInfo();
            int result1;
            model.SubContainersListInfo.Page = int.TryParse(request.QueryString["containerpage"], out result1) ? result1 : 1;
            int result2;
            model.SubContainersListInfo.PageSize = int.TryParse(request.QueryString["containerpageSize"], out result2) ? result2 : Core.Web.Settings.GlobalSettings.Current.PageSize;
            //Paginador de contenedores
           
            model.ContainerPageInfo = new ListInfo();
            int containerpage;

            model.ContainerPageInfo.Page = int.TryParse(request.QueryString["containerpage"], out containerpage)
                                                ? containerpage
                                                : 1;

            int containerpagesize;
            model.ContainerPageInfo.PageSize = int.TryParse(request.QueryString["containerpagesize"], out containerpagesize)
                                                    ? containerpagesize
                                                    : Core.Web.Settings.GlobalSettings.Current.PageSize;

            model.Prefix = helper.BindText("prefix");

            if (model.Prefix.Equals("DocsFromContainersMultSelection")) model.PopupMultiDocumentResult = true;
            if (model.Prefix.Equals("ContainerMultipleSelection")) model.PopupMultiContainerResult = true;

            model.Service = helper.BindEntityByString("serviceId", x => ServiceService.GetService(x));

            model.InitImport = helper.BindInt("init");
            model.BatchSizeImport = helper.BindInt("batchSize");

            return model;
        
        
        
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContainerViewModel));
        }
    }
}
