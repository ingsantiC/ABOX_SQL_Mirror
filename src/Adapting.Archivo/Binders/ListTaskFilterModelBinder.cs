using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Models.Tasks;
using Adapting.Core.Web.Settings;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Binders
{
    public class ListTaskFilterModelBinder:IFilteredModelBinder
    
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(TaskFilter).Name;

            var filter = bindingContext.Model as TaskFilter ?? new TaskFilter();
            var request = controllerContext.HttpContext.Request;
            if (request.Form.AllKeys.Length == 0 && request.QueryString.AllKeys.Length == 0 && session.HasValue(sessionFilterName))
            {
                var sessionFilter = session.GetValue<TaskFilter>(sessionFilterName);
                //filterString=&state=Pending&selectedRoleType=Role&role=a8004e0f-6954-4af1-9dc0-07483fde9516&organization=&hUsers=&isExpired=false&category=&orderBy=ExpirationDate%2Cfalse
                filter.FilterString = sessionFilter.FilterString;
                filter.States = sessionFilter.States;
                filter.SelectedRoleType = sessionFilter.SelectedRoleType;
                filter.Role = filter.Role;
                filter.Organization = filter.Organization;
                filter.Users = filter.Users;
                filter.IsExpired = filter.IsExpired;
                filter.CurrentCategory = filter.CurrentCategory;
                
                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            
            //filter.CaseFolderType = helper.BindEntityByGuid("CaseFolderType", x => DocumentService.GetCaseFolderType(x));
            filter.IsArchived = helper.BindBool("folderArchived");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }


        public bool IsMatch(Type modelType)
        {
            throw new NotImplementedException();
        }
    }
}
