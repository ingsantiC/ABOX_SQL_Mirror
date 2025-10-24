namespace Adapting.Mailing.Binders
{
    using System;
    using System.Globalization;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models;

    public class MailingFilterBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as MailingFilter ?? new MailingFilter();

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(MailingFilter).Name;
            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión    
                var sessionFilter = session.GetValue<MailingFilter>(sessionFilterName);

                model.FilterString = sessionFilter.FilterString;
                model.EndDate = sessionFilter.EndDate;
                model.EndSendDate = sessionFilter.EndSendDate;
                model.InitDate = sessionFilter.InitDate;
                model.InitSendDate = sessionFilter.InitSendDate;

                var isSended = sessionFilter.IsSended;

                if (isSended != null)
                {
                    var sendedValue = 1;

                    if (!isSended.Value)
                    {
                        sendedValue = 2;
                    }

                    model.SendedValue = sendedValue;
                    bindingContext.ModelState.SetModelValue("IsSended", new ValueProviderResult(sendedValue, sendedValue.ToString(), CultureInfo.InvariantCulture));
                }

                return model;
            }

            model.FilterString = helper.BindText("filterString");
            model.InitDate = helper.BindNullableDateTime("InitDate");
            model.EndDate = helper.BindNullableDateTime("EndDate");
            model.InitSendDate = helper.BindNullableDateTime("InitSendDate");
            model.EndSendDate = helper.BindNullableDateTime("EndSendDate");

            if(model.InitDate!=null)
            {
                model.InitDate = model.InitDate.Value.ToUniversalTime();
            }

            if (model.EndDate != null)
            {
                model.EndDate = model.EndDate.Value.ToUniversalTime();
            }

            model.SendedValue = helper.BindInt("IsSended");

            switch (model.SendedValue)
            {
                case 1:
                    model.IsSended = true;
                    break;
                case 2:
                    model.IsSended = false;
                    break;

                default:
                    model.IsSended = null;
                    break;
            }

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, model);

            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MailingFilter));
        }
    }
}
