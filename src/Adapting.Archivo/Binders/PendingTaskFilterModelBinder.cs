using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Core.Membership;
using Adapting.Core.Tasks;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Settings;
using Microsoft.Practices.ServiceLocation;
using SelectedRoleType = Adapting.Core.Web.Models.Tasks.SelectedRoleType;

namespace Adapting.Archivo.Binders
{
    public class PendingTaskFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }
        public ITaskService TaskService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(PendingTaskFilter).Name;

            var filter = bindingContext.Model as PendingTaskFilter ?? new PendingTaskFilter();

            // Si exite un filtro en sesión, lo precargamos
            var request = controllerContext.HttpContext.Request;
            if (request.Form.AllKeys.Length == 0 && request.QueryString.AllKeys.Length == 0 && session.HasValue(sessionFilterName))
            {
                var sessionFilter = session.GetValue<PendingTaskFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Role = sessionFilter.Role;
                filter.EntidadProductora = sessionFilter.EntidadProductora;
                filter.User = sessionFilter.User;
                filter.ShowAll = sessionFilter.ShowAll;
                filter.CurrentCategory = sessionFilter.CurrentCategory;
                filter.CurrentState = sessionFilter.CurrentState;
                filter.SelectedRoleType = sessionFilter.SelectedRoleType;
                if(filter.Documents==null)
                {
                    filter.Documents=new List<Document.Domain.Document>();
                }
                return filter;
            }

            filter.FilterString = helper.BindText("filterString");

            filter.IsExpired = helper.BindBool("isExpired");

            filter.Role = helper.BindEntityByGuid("role", x => UserService.GetRole(x));

            filter.EntidadProductora = helper.BindEntityByGuid("organization", x => UserService.GetOrganization(x));

            filter.User = helper.BindEntityByGuid("hUsers", x => UserService.GetUser(x));

            filter.CurrentCategory = helper.BindEntityByGuid("category", x => TaskService.GetCategory(x));

            filter.SelectedRoleType = helper.BindEnum<SelectedRoleType>("selectedRoleType");

            TaskState state;

            try
            {
                state = (TaskState)Enum.Parse(typeof(TaskState), helper.BindText("state"));
            }
            catch (Exception)
            {
                state = TaskState.Pending;
            }

            filter.CurrentState = state;

            filter.ShowAll = helper.BindBool("showAll");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(PendingTaskFilter));
        }
    }
}
