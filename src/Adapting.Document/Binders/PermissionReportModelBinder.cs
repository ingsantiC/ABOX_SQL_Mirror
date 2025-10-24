namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Common.Providers;
    using Core.Membership;
    using Core.Web.Binding;
    using Models;

    public class PermissionReportModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        /// <summary>
        /// Binds the model to a value by using the specified controller context and binding context.
        /// </summary>
        /// <returns>
        /// The bound value.
        /// </returns>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="bindingContext">The binding context.</param>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            Type entity = null;

            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as PermissionReportModel ?? new PermissionReportModel();

            model.SelectedEntityName = helper.BindText("selectedEntityName");

            if (!string.IsNullOrEmpty(model.SelectedEntityName))
            {
                entity = EntityRegistry.GetType(model.SelectedEntityName);
            }

            if (entity!=null)
            {
                if (entity.IsAssignableFrom(typeof(User)))
                {
                    var selectedId = helper.BindGuid("selectedEntityId");

                    var user = UserService.GetUser(selectedId);

                    model.SelectedEntity = user;
                }

                if (entity.IsAssignableFrom(typeof(Organization)))
                {
                    var selectedId = helper.BindGuid("selectedEntityId");

                    var organization = UserService.GetOrganization(selectedId);
                    model.SelectedEntity = organization;

                }

                if (entity.IsAssignableFrom(typeof(Role)))
                {
                    var selectedId = helper.BindGuid("selectedEntityId");

                    var role = UserService.GetRole(selectedId);

                    model.SelectedEntity = role;
                }

            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (PermissionReportModel));
        }
    }
}
