namespace Adapting.Network.Binders
{
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Binding;
    using Models;
    using System;

    public class ContactFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ContactFormViewModel ?? new ContactFormViewModel();

            model.Item = new Contact();

            model.Id = helper.BindGuid("id");

            model.Item.Code = helper.BindText("code");

            model.Item.Email = helper.BindText("email");
            model.Item.FirstName = helper.BindText("firstName");
            model.Item.LastName = helper.BindText("lastName");
            model.Item.Organization = helper.BindText("organization");
            model.Item.Address = helper.BindText("address");
            model.Item.Location = helper.BindText("location");
            model.Item.Province = helper.BindText("province");
            model.Item.Country = helper.BindText("country");
            model.Item.BirthdayDate = helper.BindNullableDateTime("birthdayDate");

            model.Item.LOPD = helper.BindBool("lopd");

            model.Item.Origen = helper.BindEnum<OrigenType>("origen");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            var subject = helper.BindText("subject");
            var body = helper.BindText("body");

            model.ContactComent=new Comment
                                        {
                                            Subject = subject,
                                            Text = body,
                                            Date = DateTime.Now.ToUniversalTime(),
                                            UserName = model.Item.Email
                                        };
            
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContactFormViewModel));
        }
    }
}
