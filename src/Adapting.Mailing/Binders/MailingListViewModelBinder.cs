namespace Adapting.Mailing.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class MailingListViewModelBinder : IFilteredModelBinder
    {
        public IMailingService MailingService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as MailingListViewModel ?? new MailingListViewModel();

            model.Items = helper.BindGuidList("ids_check", x => MailingService.GetMailing(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MailingListViewModel));
        }
    }
}
