namespace Adapting.Network.Binders.Contents
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Models.Contents;

    public class StaticContentCategoryFormViewModelBinder : IFilteredModelBinder
    {
        public ICategoryService CategoryService { get; set; }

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
            var model = bindingContext.Model as StaticContentCategoryFormViewModel ?? new StaticContentCategoryFormViewModel();
            model.Id = helper.BindGuid("Id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.SelectedItem = helper.BindEntityByGuid("selectedId", x => CategoryService.GetCategory(x));

            model.Item = new StaticContentCategory
                             {
                                 Code = helper.BindText("code"),
                                 Title = helper.BindCultureString("title"),
                                 Description = helper.BindCultureString("description"),
                                 Parent = helper.BindEntityByGuid("parentId", x => CategoryService.GetCategory(x))
                             };

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(StaticContentCategoryFormViewModel));
        }
    }
}
