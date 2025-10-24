namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class EventListViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as EventListViewModel ?? new EventListViewModel();

            model.Article = helper.BindEntityByGuidOrString("itemId", x => NewsService.GetArticle(x), x=>NewsService.GetArticle(x));

            model.Items = helper.BindGuidList("Ids_Check", x => NewsService.GetEvent(x));

            model.id = helper.BindGuid("id");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(EventListViewModel));
        }
    }
}
