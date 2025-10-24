namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Contents;
    using Core.Web.Binding;
    using Models;

    public class ContentCollectorModelBinder : IFilteredModelBinder
    {
        public IContentService ContentsService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ContentsCollectorModel ?? new ContentsCollectorModel();

            model.Content = helper.BindEntityByGuid("content", x => ContentsService.GetContent(x));

            model.Items = helper.BindGuidList("ids_check", x => ContentsService.GetContent(x));

            

            model.ConfirmationAction = helper.BindText("confirmationAction");
            model.SourceAction = helper.BindText("sourceAction");
            model.SourceArea = helper.BindText("sourceArea");
            model.SourceController = helper.BindText("sourceController");
            model.SourceContent = helper.BindEntityByGuid("sourceContent", x => ContentsService.GetContent(x));

            model.TargetUrl = helper.BindText("targetUrl");
            
            model.ActionName = helper.BindText("targetAction");
            
            var controller = helper.BindText("targetController");
            var area = helper.BindText("targetArea");
            
            model.RouteValues = new RouteValueDictionary(new { Controller = controller, Area = area });

            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContentsCollectorModel));

        }
    }
}
