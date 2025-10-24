namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Models.Membership;

    public class OrganizationTypeFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }
        /// <summary>
        /// Enlaza el modelo a un valor utilizando el contexto del controlador y el contexto de enlace especificados.
        /// </summary>
        /// <returns>
        /// Valor enlazado.
        /// </returns>
        /// <param name="controllerContext">Contexto del controlador.</param><param name="bindingContext">Contexto de enlace.</param>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as OrganizationTypeFormViewModel ?? new OrganizationTypeFormViewModel();

            model.Item = new OrganizationType();

            model.Id = helper.BindGuid("Id");
            model.Item.Code = helper.BindText("code");
            model.Item.Description = helper.BindText("description");
            model.Item.Name = helper.BindCultureString("name");

            model.Item.Parent = helper.BindEntityByGuid("organizationType", x => UserService.GetOrganizationType(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (OrganizationTypeFormViewModel));
        }

        
    }
}
