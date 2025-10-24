
namespace Adapting.Document.Binders
{
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class FolderListViewModelBinder : IFilteredModelBinder
    {

        public IDocumentService DocumentService { get; set; }

        public bool IsMatch(System.Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (FolderListViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FolderListViewModel ?? new FolderListViewModel();

            model.Items = helper.BindGuidList("ids_check", x => DocumentService.GetFolder(x));

            model.DestinationFolder = helper.BindEntityByGuid("destinationFolder", x => DocumentService.GetFolder(x));

            model.CurrentFolder = helper.BindEntityByGuid("currentFolder", x => DocumentService.GetFolder(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;
        }

    }
}
