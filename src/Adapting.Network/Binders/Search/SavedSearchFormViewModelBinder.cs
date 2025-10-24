namespace Adapting.Network.Binders.Search
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Search;
    using Core.Web.Binding;
    using Models.Search;
    using Services;

    public class SavedSearchFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }
        public ISearchService SearchService { get; set; }

        /// <summary>
        ///             Binds the model to a value.
        /// </summary>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="bindingContext">The binding context.</param>
        /// <returns>
        /// The bounded value.
        /// </returns>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as SavedSearchFormViewModel ?? new SavedSearchFormViewModel();

            model.Id = helper.BindGuid("Id");
            if (Guid.Empty.Equals(model.Id))
            {
                model.Code = helper.BindText("Id");
            }

            model.Item = new SavedSearch
                             {
                                 User = helper.BindEntityByGuid("user", x => UserService.GetUser(x)),
                                 ModuleName = helper.BindText("actualModule")
                             };


            if (string.IsNullOrEmpty(model.Item.ModuleName))
            {
                //Esto se hace por conflictos entre el buscador avanzado y el buscador simple ya que se puede dar el caso que existan dos hidden con el mismo nombre module.
                var module = helper.BindText("module");
                if (!string.IsNullOrEmpty(module))
                {
                    model.Item.ModuleName = module;
                    bindingContext.ModelState.SetModelValue("actualModule", new ValueProviderResult(module, module, CultureInfo.InvariantCulture));

                }
            }


            model.Item.EntityName = helper.BindText("entity");
            model.Item.Name = helper.BindText("Name");
            model.Item.Code = helper.BindText("code");
            model.Item.Operator = helper.BindText("operator");
            model.Item.SearchUrl = helper.BindHtmlText("searchUrl");

            model.Item.SavedSearchCategory = helper.BindEntityByGuid("category", x => SearchService.GetSavedSearchCategory(x));

            // Bind de roles que podrán ver la búsqueda guardada
            model.Item.ViewRoles = helper.BindGuidAndStringList("hViewRoles", x => UserService.GetRole(x), z => UserService.GetRole(z));

            // Bind de users que podrán ver la búsqueda guardada
            model.Item.ViewUsers = helper.BindGuidAndStringList("hViewUsers", x => UserService.GetUser(x), z => UserService.GetUser(z));

            // Bind de Organizations que podrán ver la búsqueda guardada
            model.Item.ViewOrganizations = helper.BindGuidAndStringList("hViewOrganizations", x => UserService.GetOrganization(x), z => UserService.GetOrganization(z));

            // Bind de roles que podrán editar la búsqueda guardada
            model.Item.EditRoles = helper.BindGuidAndStringList("hEditRoles", x => UserService.GetRole(x), z => UserService.GetRole(z));

            // Bind de users que podrán ver la búsqueda guardada
            model.Item.EditUsers = helper.BindGuidAndStringList("hEditUsers", x => UserService.GetUser(x), z => UserService.GetUser(z));
            
            // Bind de Organizations que podrán ver la búsqueda guardada
            model.Item.EditOrganizations = helper.BindGuidAndStringList("hEditOrganizations", x => UserService.GetOrganization(x), z => UserService.GetOrganization(z));

            var viewRoles = model.Item.ViewRoles.ToList();
            var editRoles = model.Item.EditRoles.ToList();

            var viewUsers = model.Item.ViewUsers.ToList();
            var editUsers = model.Item.EditUsers.ToList();

            var viewOrganizations = model.Item.ViewOrganizations.ToList();
            var editOrganizations = model.Item.EditOrganizations.ToList();

            model.Item.ViewRoles = UserService.GetRolesByUserList(viewUsers, viewRoles);
            model.Item.EditRoles = UserService.GetRolesByUserList(editUsers, editRoles);

            model.Item.ViewRoles = UserService.GetRolesByOrganizationList(viewOrganizations, viewRoles);
            model.Item.EditRoles = UserService.GetRolesByOrganizationList(editOrganizations, editRoles);

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            if(!string.IsNullOrWhiteSpace(model.ActionToRedirect)) model.ActionToRedirect = model.ActionToRedirect.Replace("&amp;", "&");

            model.ReportId = helper.BindText("reportId");

            model.SimpleMode = helper.BindBool("simpleMode");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (SavedSearchFormViewModel));
        }
    }
}
