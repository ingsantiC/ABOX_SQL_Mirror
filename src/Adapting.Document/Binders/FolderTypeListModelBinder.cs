namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Adapting.Document.Models;
    using Adapting.Document.Services;

    public class FolderTypeListModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FolderTypeListViewModel ?? new FolderTypeListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => DocumentService.GetFolderType(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FolderTypeListViewModel));
        }
    }
}
