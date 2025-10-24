namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Common.Providers;
    using Core.Web.Binding;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models;

    public class ExportModelBinder : IFilteredModelBinder
    {
        public IGlobalSettings GlobalSettings { get; set; }

        public IUserService UserService { get; set; }

        /// <summary>
        /// Binds the model to a value by using the specified controller context and binding context.
        /// </summary>
        /// <returns>
        /// The bound value.
        /// </returns>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="bindingContext">The binding context.</param>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as ExportModel ?? new ExportModel();
            model.Evaluator = helper.BindText("Evaluator");
            model.Id = helper.BindText("Id");

            var entityName = helper.BindText("entity");
            if (!string.IsNullOrEmpty(entityName))
            {
                model.Entity = EntityRegistry.GetType(KnowTypes.ExportableTypes, entityName);
            }

            model.InitDate = helper.BindNullableDateTime("InitDate");
            model.EndDate = helper.BindNullableDateTime("EndDate");

            model.CodeEntitytype = helper.BindText("codeEntitytype");
            model.ParentCode = helper.BindText("parentCode");
            model.NameOrCode = helper.BindText("nameOrCode");

            model.SelectedIdsStrings = helper.BindText("ids_check");
            model.Selected = helper.BindBool("selected");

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

            model.OrganizationType = helper.BindEntityByGuidOrString("organizationType", x => UserService.GetOrganizationType(x), x => UserService.GetOrganizationType(x));
            model.TrdVersionId = helper.BindText("listTrd");

            model.SiteWeb = helper.BindText("siteWebType");
            model.SiteWebModule = helper.BindText("siteWebModule");
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ExportModel));
        }
    }
}
