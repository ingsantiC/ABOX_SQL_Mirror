namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Models.Membership;

    public class OrganizationTypeListViewModelBinder : IFilteredModelBinder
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

            var model = bindingContext.Model as OrganizationTypeListViewModel ?? new OrganizationTypeListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => UserService.GetOrganizationType(x));


            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (OrganizationTypeListViewModel));
        }
    }
}
