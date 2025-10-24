namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;

    using Adapting.Core.Membership;

    using Core.Contents;
    using Core.Portal;
    using Core.Web.Binding;
    using Models.Portal;

    public class MenuFormViewModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public IUserService UserService { get; set; }

        public IContentService ContentService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MenuFormViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as MenuFormViewModel ?? new MenuFormViewModel();

            model.Item = new Menu();

            model.Id = helper.BindInt("id");
            model.SiteViewId = helper.BindInt("siteView");
            model.Item.SiteView = helper.BindEntityById("siteView", x => SiteService.GetSiteView(x));

            model.Item.Name = helper.BindCultureString("name");
            model.Item.Code = helper.BindText("code");

            model.Item.ViewRoles = helper.BindGuidAndStringList("RoleLinkDefaultValue", x => UserService.GetOrCreateAnyRol(x), x => UserService.GetOrCreateAnyRol(x));

            model.LinkType = helper.BindEnum<LinkType>("linkType");

            model.Item.ModuleName = model.LinkType == LinkType.Internal ? helper.BindText("ModuleName") : "Network";
            
            switch (model.LinkType)
            {
                case LinkType.Internal:
                    model.ControllerName = helper.BindText("controllerName");
                    model.ActionName = helper.BindText("actionName");
                    model.Parameters = helper.BindText("parameters");
                    model.Item.DefaultRoute = string.Format("{0}/{1}?{2}", model.ControllerName, model.ActionName, model.Parameters);
                    break;
                case LinkType.WebPage:
                    model.Item.StaticContent = helper.BindEntityByGuid("webPage", x => ContentService.GetContent(x));
                    break;
                case LinkType.NoContent:
                    break;
                default:                    
                    var url = helper.BindText("url");
                    model.Item.DefaultRoute = url.Contains("://") ? url : string.Format("http://{0}", url);
                    break;
            }

            model.Item.DefaultRouteTarget = helper.BindBool("defaultRouteTarget") ? "_blank" : string.Empty;

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.Item.Position = helper.BindInt("position");

            if (model.IsNew())
            {
                model.Item.Position = SiteService.GetMaxMenuPosition(model.Item.SiteView) + 1;
            }

            return model;
        }
    }
}
