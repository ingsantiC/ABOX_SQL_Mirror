namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Models;

    public class DocumentStatsListViewModelBinder : IFilteredModelBinder
    {
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as DocumentStatsListViewModel ?? new DocumentStatsListViewModel();

            model.StartDate = helper.BindNullableDateTime("startDate");

            model.EndDate = helper.BindNullableDateTime("endDate");

            model.Entity = helper.BindText("entity");

            model.Items = helper.BindGuidList("ids_check", x => ContentService.GetContentLog(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentStatsListViewModel));
        }
    }
}
