namespace Adapting.Mailing.Binders
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Template;
    using Core.Web.Binding;
    using Core.Web.Models;
    using Models;
    using Domain;
    using System.Collections.Generic;
    using System.Web;

    public class MailingFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }
        public ITemplateService TemplateService { get; set; }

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
            var request = controllerContext.HttpContext.Request;

            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as MailingFormViewModel ?? new MailingFormViewModel();

            model.Id = helper.BindGuid("Id");
            model.Item = new Mailing
                             {
                                 Code = helper.BindText("Code"),
                                 Subject = helper.BindText("Subject"),
                                 Body = helper.BindText("Body"),
                                 Template = helper.BindEntityByGuid("Template", x => TemplateService.GetTemplate(x)),
                                 SenderEmail = helper.BindText("senderEmail"),
                                 SenderName = helper.BindText("senderName")
                             };

            model.FormStep = (MailingFormStep)helper.BindInt("FormStep");

            var mailList = new MailList
                               {
                                   Users = helper.BindGuidList("hUsers", x => UserService.GetUser(x)),
                                   Contacts = helper.BindGuidList("hContacts", x => UserService.GetContact(x)),
                                   Roles = helper.BindGuidList("roles", x => UserService.GetRole(x)),
                                   Organizations =
                                       helper.BindGuidList("hOrganizations", x => UserService.GetOrganization(x)),
                                   UserTypes = helper.BindGuidList("userTypes", x => UserService.GetUserType(x))
                               };

            var aux = helper.BindText("NotRegisteredUsers").Replace("&#13;", "\r");
            aux = aux.Replace("&#10;", "\n");
            var notRegisteredUsersString = aux.Split('\n');

            mailList.NotRegisteredMails = new List<string>();

            foreach (var extra in notRegisteredUsersString.Where(extra => !string.IsNullOrEmpty(extra)))
            {
                mailList.NotRegisteredMails.Add(extra.TrimEnd('\r'));
            }            

            model.Item.SetMailList(mailList);

            model.Preview = helper.BindBool("Preview");

            bindingContext.ModelState.SetModelValue("Preview", new ValueProviderResult("False", "False", CultureInfo.InvariantCulture));

            model.ActionToRedirect = helper.BindText("actionToRedirect");



            model.MailListUsertTypesListInfo = new ListInfo();

            model.MailListUsersListInfo = new ListInfo();
            model.MailListRolesListInfo = new ListInfo();
            model.MailListOrganizationsListInfo = new ListInfo();
            model.MailListContactsListInfo= new ListInfo();
            model.AddressesListInfo = new ListInfo();

            string userorderBy = request.QueryString["userorderBy"];

            if (!string.IsNullOrEmpty(userorderBy))
            {
                var order = userorderBy.Split(',');

                model.MailListUsersListInfo.SortColumn = order[0];
                model.MailListUsersListInfo.SortAscending = bool.Parse(order[1]);
            }

            int userpage;

            model.MailListUsersListInfo.Page = int.TryParse(request.QueryString["userpage"], out userpage)
                                               ? userpage
                                               : 1;

            int userpageSize;

            model.MailListUsersListInfo.PageSize = int.TryParse(request.QueryString["userpageSize"],
                                                            out userpageSize)
                                                   ? userpageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;

            string contactorderBy = request.QueryString["contactorderBy"];

            if (!string.IsNullOrEmpty(contactorderBy))
            {
                var order = contactorderBy.Split(',');

                model.MailListContactsListInfo.SortColumn = order[0];
                model.MailListContactsListInfo.SortAscending = bool.Parse(order[1]);
            }

            int contactpage;

            model.MailListContactsListInfo.Page = int.TryParse(request.QueryString["contactpage"], out contactpage)
                                               ? contactpage
                                               : 1;

            int contactpageSize;

            model.MailListContactsListInfo.PageSize = int.TryParse(request.QueryString["contactpageSize"],
                                                            out contactpageSize)
                                                   ? contactpageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;


            string roleorderBy = request.QueryString["roleorderBy"];

            if (!string.IsNullOrEmpty(roleorderBy))
            {
                var order = roleorderBy.Split(',');

                model.MailListRolesListInfo.SortColumn = order[0];
                model.MailListRolesListInfo.SortAscending = bool.Parse(order[1]);
            }

            int rolepage;

            model.MailListRolesListInfo.Page = int.TryParse(request.QueryString["rolepage"], out rolepage)
                                               ? rolepage
                                               : 1;

            int rolepageSize;

            model.MailListRolesListInfo.PageSize = int.TryParse(request.QueryString["rolepageSize"],
                                                            out rolepageSize)
                                                   ? rolepageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;


            string userTypeorderBy = request.QueryString["userTypeorderBy"];

            if (!string.IsNullOrEmpty(userTypeorderBy))
            {
                var order = userTypeorderBy.Split(',');

                model.MailListUsertTypesListInfo.SortColumn = order[0];
                model.MailListUsertTypesListInfo.SortAscending = bool.Parse(order[1]);
            }

            int userTypepage;

            model.MailListUsertTypesListInfo.Page = int.TryParse(request.QueryString["userTypepage"], out userTypepage)
                                               ? userTypepage
                                               : 1;

            int userTypepageSize;

            model.MailListUsertTypesListInfo.PageSize = int.TryParse(request.QueryString["userTypepageSize"],
                                                            out userTypepageSize)
                                                   ? userTypepageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;

            string organizationorderBy = request.QueryString["organizationorderBy"];

            if (!string.IsNullOrEmpty(organizationorderBy))
            {
                var order = organizationorderBy.Split(',');

                model.MailListUsersListInfo.SortColumn = order[0];
                model.MailListUsersListInfo.SortAscending = bool.Parse(order[1]);
            }

            int organizationpage;

            model.MailListOrganizationsListInfo.Page = int.TryParse(request.QueryString["organizationpage"], out organizationpage)
                                               ? organizationpage
                                               : 1;

            int organizationpageSize;

            model.MailListOrganizationsListInfo.PageSize = int.TryParse(request.QueryString["organizationpageSize"],
                                                            out organizationpageSize)
                                                   ? organizationpageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;


            string addressesorderBy = request.QueryString["addressesorderBy"];

            if (!string.IsNullOrEmpty(addressesorderBy))
            {
                var order = addressesorderBy.Split(',');

                model.AddressesListInfo.SortColumn = order[0];
                model.AddressesListInfo.SortAscending = bool.Parse(order[1]);
            }

            int addressespage;

            model.AddressesListInfo.Page = int.TryParse(request.QueryString["addressespage"], out addressespage)
                                                  ? addressespage
                                               : 1;

            int addressespageSize;

            model.AddressesListInfo.PageSize = int.TryParse(request.QueryString["addressespageSize"],
                                                            out addressespageSize)
                                                   ? addressespageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;


            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["attachFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.AttachFile = file;
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta el fichero
            }

            model.SelectedTab = helper.BindText("selectedTab");


            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MailingFormViewModel));
        }
    }

}
