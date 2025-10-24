namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Core.Workflow;
    using Models.Membership;

    public class UserTypeFormViewModelBinder : IFilteredModelBinder
    {
        public IWorkflowService WorkflowService { get; set; }
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as UserTypeFormViewModel ?? new UserTypeFormViewModel();

            model.Item = new UserType();

            model.Id = helper.BindGuid("id");

            model.IsPassivePreviousMode = helper.BindBool("isPassivePreviousMode");

            model.Item.Code = helper.BindText("code");

            model.Item.Description = helper.BindText("description");

            model.Item.IsPassive = helper.BindText("mode") == "active" ? false : true;

            model.Item.IsProtected = helper.BindText("isProtected") == "yes" ? true : false;

            var file = controllerContext.HttpContext.Request.Files["image"];

            if (file != null && file.ContentLength > 0)
            {
                model.Image = file;                
            }

            model.Item.Name = helper.BindCultureString("name");

            //model.Item.Schemas = helper.BindDropDownList("schemas")
            
            model.Item.Workflow = helper.BindEntityByGuid("workflow", x => WorkflowService.GetWorkflow(x));
            
            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(UserTypeFormViewModel));
        }
    }
}
