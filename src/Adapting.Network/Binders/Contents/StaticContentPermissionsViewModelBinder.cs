namespace Adapting.Network.Binders.Contents
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Models.Contents;

    public class StaticContentPermissionsViewModelBinder : IFilteredModelBinder
    {
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as StaticContentPermissionsFormViewModel ?? new StaticContentPermissionsFormViewModel();
            
            model.Item= new StaticContentPermission();

            model.Item.StaticContent = helper.BindEntityByGuidOrString("Id", x => ContentService.GetContent(x),
                                                                       z => ContentService.GetContentByCode(z));

            var urlreferer = helper.BindText("urlreferer");
            if (!string.IsNullOrEmpty(urlreferer))
            {
                model.UrlReferer = urlreferer;
            }
            else
            {
                model.UrlReferer = controllerContext.HttpContext.Request.UrlReferrer == null ? string.Empty : controllerContext.HttpContext.Request.UrlReferrer.PathAndQuery;
            }
            
            model.ClickButtomPermission = helper.BindText("SelectPermission");
            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");
            model.NotAssignPermissionChildren = helper.BindBool("notAssignPermissionChildren");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(StaticContentPermissionsFormViewModel));
        }
    }
}
