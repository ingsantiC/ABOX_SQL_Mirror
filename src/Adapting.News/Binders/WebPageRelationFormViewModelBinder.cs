namespace Adapting.News.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Common.Util;
    using Adapting.Core.Contents;
    using Adapting.Core.Web.Binding;
    using Adapting.News.Domain;
    using Adapting.News.Models;
    using Adapting.News.Services;

    public class WebPageRelationFormViewModelBinder : IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageRelationFormViewModel));
        }


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WebPageRelationFormViewModel ?? new WebPageRelationFormViewModel();

            model.Id = helper.BindInt("id");
            model.Item = new ContentRelation();

            model.Item.Source = helper.BindEntityByGuidOrString("itemId", x => WebManagerService.GetWebPage(x), x => WebManagerService.GetWebPage(x));


            model.Targets = new List<WebPage>();

            var targetIds = helper.BindText("targetWebPages");
            if (!string.IsNullOrEmpty(targetIds))
            {
                targetIds = targetIds.TrimEnd(',');
                foreach (var targetId in targetIds.Split(','))
                {
                    if (targetId.IsGuid())
                    {
                        model.Targets.Add(WebManagerService.GetWebPage(new Guid(targetId)));
                    }
                }
            }

            model.Bidirectional = helper.BindText("bidirectional") == "true" ? true : false;


            return model;

        }
    }
}
