namespace Adapting.Network.Binders
{
    using System;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Core.Metadata;
    using Core.Web.Binding;
    using Models.Contents;

    public class MasterListElementPopupViewModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }
        public IAuthorizationService AuthorizationService { get; set; }


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as MasterListElementPopupViewModel ?? new MasterListElementPopupViewModel();

            model.MasterList = helper.BindEntityByGuid("masterListId", x => CustomFieldService.GetMasterList(x));
            
            model.SelectedIds = helper.BindText("selectedIds");

            model.PopupName = helper.BindText("popupName");

            model.SingleResult = helper.BindBool("singleResult");

            model.FilterExpresion = helper.BindText("regFilterAllList");

            model.IsPartnerOrSuper = AuthorizationService.IsAllAccessUser(HttpContext.Current.User);

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MasterListElementPopupViewModel));
        }
    }
}
