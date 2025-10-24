namespace Adapting.News.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Binding;
    using Domain;
    using Models;
    using Services;

    public class ArticleRelationFormViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleRelationFormViewModel));
        }


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ArticleRelationFormViewModel ?? new ArticleRelationFormViewModel();

            model.Id = helper.BindInt("id");
            model.Item = new ContentRelation();

            model.Item.Source = helper.BindEntityByGuidOrString("itemId", x => NewsService.GetArticle(x),x=> NewsService.GetArticle(x));
            

            model.Targets = new List<Article>();

            var targetIds = helper.BindText("targetArticles");
            if (!string.IsNullOrEmpty(targetIds))
            {
                targetIds = targetIds.TrimEnd(',');
                foreach (var targetId in targetIds.Split(','))
                {
                    if (targetId.IsGuid())
                    {
                        model.Targets.Add(NewsService.GetArticle(new Guid(targetId)));
                    }
                }
            }

            model.Bidirectional = helper.BindText("bidirectional") == "true" ? true : false;


            return model;

        }
    }
}
