namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Binding;
    using Adapting.Network.Web.Models.Portal;
    using Core.Portal;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class MessageLogFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MessageLogFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            //var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            //var sessionFilterName = typeof(MessageLogFilter).Name;

            var filter = bindingContext.Model as MessageLogFilter;

            if (filter == null)
            {
                filter = new MessageLogFilter();
            }

            //// Si exite un filtro en sesión, lo precargamos
            //if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            //{
            //    var sessionFilter = session.GetValue<MessageLogFilter>(sessionFilterName);

            //    filter.Sender = sessionFilter.Sender;
            //    filter.Subject = sessionFilter.Subject;
            //    filter.Transport = sessionFilter.Transport;
            //    filter.Recipient = sessionFilter.Recipient;
            //    filter.StartDate = sessionFilter.StartDate;
            //    filter.EndDate = sessionFilter.EndDate;

            //    return filter;
            //}

            filter.Sender = helper.BindText("sender");
            filter.Status = helper.BindText("status");
            filter.Subject = helper.BindText("subject");
            filter.Transport = helper.BindText("transport");
            filter.Recipient = helper.BindText("recipient");
            filter.StartDate = helper.BindNullableDateTime("startDate");
            filter.EndDate = helper.BindNullableDateTime("endDate");
            filter.PageSize = helper.BindInt("pageSize");

            //// Almacenamos filtro en la sesión             
            //session.SetValue(sessionFilterName, filter);

            return filter;
        }
    }
}
