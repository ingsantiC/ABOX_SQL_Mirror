namespace Adapting.Network.Binders
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Core.Web.Models;
    using Models;
    using Common.Providers;
    using Core.Metadata;
    using Core.Web.Helpers;
    using Core.Web.Providers;
    using Services;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class SearchFormViewModelBinder : IFilteredModelBinder
    {
        public ISearchService SearchService { get; set; }
        public IUserService UserService { get; set; }
        public IApplicationService ApplicationService { get; set; }
        public IModuleProvider ModuleProvider { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public IAuthorizationService AuthorizationService { get; set; }


        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(SearchFormViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var request = controllerContext.HttpContext.Request;
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as SearchFormViewModel ?? new SearchFormViewModel();
            

            var moduleName = helper.BindText("actualModule");

            if (string.IsNullOrEmpty(moduleName))
            {
                //Esto se hace por conflictos entre el buscador avanzado y el buscador simple ya que se puede dar el caso que existan dos hidden con el mismo nombre module.
                var module = helper.BindText("module");

                if (!string.IsNullOrEmpty(module))
                {
                    moduleName = module;
                    bindingContext.ModelState.SetModelValue("actualModule", new ValueProviderResult(module, module, CultureInfo.InvariantCulture));

                }

            }


            if (!string.IsNullOrEmpty(moduleName))
            {
                model.Module = ApplicationService.GetModule(moduleName);
            }

            if (model.Module== null)
            {
                moduleName = helper.BindText("actualModule");
                model.Module = ApplicationService.GetModule(moduleName);
            }

            var entityName = helper.BindText("entity");
            model.RawEntity = entityName;
            if (!string.IsNullOrEmpty(entityName))
            {
                model.Entity = EntityRegistry.GetType(entityName);
            }

            model.Operator = helper.BindText("operator");

            if (model.Entity != null)
            {
                model.Criterias = SearchHelper.GetCriterionsByEntity(model.Entity);

                foreach (var criteria in model.Criterias)
                {
                    criteria.ModuleName = moduleName;
                    criteria.BindModel(controllerContext, bindingContext);
                }
            }

            model.ListInfo = new ListInfo();

            int page;
            model.ListInfo.Page = int.TryParse(request.QueryString["page"], out page)
                                                ? page
                                                : 1;

            int pageSize;
            model.ListInfo.PageSize = int.TryParse(request.QueryString["pageSize"],
                                                             out pageSize)
                                                    ? pageSize
                                                    : GlobalSettings.Current.PageSize;

            var value = bindingContext.ValueProvider.GetValue("update");

            if (value != null)
            {
                bool update;

                if (bool.TryParse(value.AttemptedValue, out update))
                {
                    model.UpdateForm = update;
                }

                bindingContext.ModelState.SetModelValue("update", new ValueProviderResult("false", "false", CultureInfo.InvariantCulture));
            }

            model.SavedSearch = helper.BindEntityByGuid("savedSearchId", x => SearchService.GetSavedSearch(x));
            
            if (model.SavedSearch != null)
            {

                model.CanEditSavedSearch = HttpContext.Current.User.Identity.Name == model.SavedSearch.User.UserName
                                           || model.SavedSearch.EditRoles.Any(
                                               role =>
                                               role.Code == Role.All || role.Code == Role.Registered ||
                                               HttpContext.Current.User.IsInRole(role.Code));
            }

            model.hideEditSearch = (helper.BindBool("hideEditSearch") != null ? helper.BindBool("hideEditSearch") : false);
            model.CountLuceneOrAbox = (helper.BindBool("CountLuceneOrAbox") != null ? helper.BindBool("CountLuceneOrAbox") : false);

            model.CanCreateSavedSearch = AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "SavedSearch_New" });

            return model;
        }
    }
}
