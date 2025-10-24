namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Models;

    public class AuthorizedUserPopupModelBinder : IFilteredModelBinder
    {
        public IContentService ContentService { get; set; }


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
            var model = bindingContext.Model as AuthorizedUserPopupViewModel ?? new AuthorizedUserPopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");
            model.SelectedIdsToChoose = helper.BindText("selectedIdsToChoose");
            model.SingleResult = helper.BindBool("singleResult");

            model.Content = helper.BindEntityByGuid("content", x => ContentService.GetContent(x));
            model.LabelName = helper.BindText("labelName");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (AuthorizedUserPopupViewModel));
        }
    }
}
