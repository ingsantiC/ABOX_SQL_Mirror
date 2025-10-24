using System;
using System.Web.Mvc;

namespace Adapting.Document.Binders
{
    using Core.Contents;
    using Core.Web.Binding;
    using Models;

    public class DocumentStatisticsListViewModelBinder : IFilteredModelBinder
    {
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as DocumentStatisticsListViewModel ?? new DocumentStatisticsListViewModel();

            model.OptionSelected = helper.BindText("id");
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentStatisticsListViewModel));
        }

    }
}
