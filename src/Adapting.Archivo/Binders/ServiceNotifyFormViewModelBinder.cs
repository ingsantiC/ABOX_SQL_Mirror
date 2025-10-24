using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Membership;
using Adapting.Core.Web.Binding;

namespace Adapting.Archivo.Binders
{
    public class ServiceNotifyFormViewModelBinder : IFilteredModelBinder, IModelBinder
    {
        public IServiceService ServiceService { get; set; }
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var modelBindingHelper = new ModelBindingHelper(bindingContext);
            var notifyFormViewModel1 = bindingContext.Model as ServiceNotifyViewModel ?? new ServiceNotifyViewModel();
            
            notifyFormViewModel1.Id = modelBindingHelper.BindGuid("Id");

            if (modelBindingHelper.BindText("serviceId") != string.Empty)
            {
                notifyFormViewModel1.Code = modelBindingHelper.BindText("serviceId");

                notifyFormViewModel1.Item = this.ServiceService.GetService(notifyFormViewModel1.Code);
                notifyFormViewModel1.Id = notifyFormViewModel1.Item!=null?notifyFormViewModel1.Item.Id:Guid.Empty;
            }
            if (notifyFormViewModel1.Id == Guid.Empty)
            {
                notifyFormViewModel1.Code = modelBindingHelper.BindText("id") == "undefined" ? string.Empty : modelBindingHelper.BindText("id");
            }
            ServiceNotifyViewModel notifyFormViewModel2 = notifyFormViewModel1;
            IList<Service> list;
            if (notifyFormViewModel1.Item != null)
                 list = new List<Service>(){notifyFormViewModel1.Item};
            else
            {list = modelBindingHelper.BindGuidList("ids_check", x => this.ServiceService.GetService(x));}
            notifyFormViewModel2.ServiceToNotify = list;
            string type1 = modelBindingHelper.BindText("type");
            notifyFormViewModel1.NotifyType = (ServiceNotifyViewModel.NotificationType)Enum.Parse(typeof(ServiceNotifyViewModel.NotificationType), type1, true);
            string authority = controllerContext.HttpContext.Request.Url.Authority;
            string scheme = controllerContext.HttpContext.Request.Url.Scheme;
            string type2 = modelBindingHelper.BindText("url");
            notifyFormViewModel1.Url = string.Format("{0}://{1}{2}", scheme, authority, type2);
            notifyFormViewModel1.CustomMessage = HttpUtility.HtmlDecode(modelBindingHelper.BindText("customMessage"));
            notifyFormViewModel1.Subject = modelBindingHelper.BindText("subject");
            notifyFormViewModel1.Recipients = modelBindingHelper.BindGuidList("hUsers", (x => UserService.GetUser(x)));
            string[] strArray = modelBindingHelper.BindText("extraRecipients").Split(new char[1]{'\n'});
            notifyFormViewModel1.ExtraRecipients = new List<string>();
            foreach (string str3 in strArray.Where((extra => !string.IsNullOrEmpty(extra))))
                notifyFormViewModel1.ExtraRecipients.Add(str3);
            return notifyFormViewModel1;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ServiceNotifyViewModel));
        }

        
    }
}
