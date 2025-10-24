namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Domain;
    using Models;
    using Services;

    public class EventFormViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as EventFormViewModel ?? new EventFormViewModel();

            model.Item = new Event();

            model.Id = helper.BindGuid("id");

            model.Item.Article = helper.BindEntityByGuidOrString("itemId", x => NewsService.GetArticle(x), x => NewsService.GetArticle(x));

            model.Item.Title = helper.BindCultureString("title");

            model.Item.Description = helper.BindCultureString("description");

            model.Item.Code = helper.BindText("code");

            model.Item.Location = helper.BindText("location");

            model.Item.StartDate = helper.BindNullableDateTime("startDate");

            model.Item.EndDate = helper.BindNullableDateTime("endDate");

            model.Item.Contact = helper.BindText("contact");

            model.Item.Email = helper.BindText("email");

            model.Item.Schedule = helper.BindText("schedule");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(EventFormViewModel));
        }
    }
}
