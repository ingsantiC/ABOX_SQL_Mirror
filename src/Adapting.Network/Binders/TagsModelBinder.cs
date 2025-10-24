namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Common.Providers;
    using Core.Web.Binding;
    using Core.Web.Models;
    using Core.Web.Providers;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models;

    public class TagsModelBinder : IFilteredModelBinder
    {
        public IGlobalSettings GlobalSettings { get; set; }
        
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as TagModel ?? new TagModel();

            model.Id = helper.BindText("Id");

            var entityName = helper.BindText("entity");
            if (!string.IsNullOrEmpty(entityName))
            {
                model.Entity = EntityRegistry.GetType(KnowTypes.LabeledTypes,entityName);
            }

            model.InitDate = helper.BindNullableDateTime("InitDate");
            model.EndDate = helper.BindNullableDateTime("EndDate");

            model.InitLabeledDate = helper.BindNullableDateTime("InitLabeledDate");
            model.EndLabeledDate = helper.BindNullableDateTime("EndLabeledDate");

            model.IsLabeled = helper.BindBool("isLabeled");

            model.SelectedIdsStrings = helper.BindText("ids_check");
            model.ElementsAmount = helper.BindText("elementsAmount");
            model.FirstPosition = helper.BindText("firstPosition");

            model.Selected = helper.BindBool("selected");

            model.FileId = helper.BindText("file");

            if (model.FileId.Contains(","))
            {
                model.FileId = model.FileId.Substring(model.FileId.LastIndexOf(",")+1);
            }

            model.ListInfo = new ListInfo();

            var page = helper.BindInt("page") == 0 ? 1 : helper.BindInt("page");
            model.ListInfo.Page = page == 0 ? 1 : page;

            var pageSize = helper.BindInt("pagesize");

            model.ListInfo.PageSize = pageSize == 0 ? GlobalSettings.PageSize : pageSize;

            string orderBy = helper.BindText("orderBy");

            if (!string.IsNullOrEmpty(orderBy))
            {
                var order = orderBy.Split(',');

                model.ListInfo.SortColumn = order[0];
                model.ListInfo.SortAscending = bool.Parse(order[1]);
            }

            string format = helper.BindText("format");

            model.ListInfo.Format = string.IsNullOrEmpty(format) ? string.Empty : format;

            if (model.Entity != null)
            {
                var filterTagProvider = ServiceLocator.Current.GetInstance<FilterTagProvider>();

                model.FilterTag = filterTagProvider.GetFilterTag(model.Entity);

                model.FilterTag.BindModel(controllerContext,bindingContext);
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TagModel));
        }
    }
}
