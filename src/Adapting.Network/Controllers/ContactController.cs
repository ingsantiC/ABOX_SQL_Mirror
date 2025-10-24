namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Messaging;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Attributes;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain.Messaging;
    using Helpers.Messaging;
    using Models.Membership;
    using Core.Web.Controllers;
    using Models;


    [ManagesEntity("Contact")]
    [Area("Network")]
    public class ContactController : CommonController<Contact, Guid, ContactListViewModel, ContactFormViewModel>
    {
        public IUserService UserService { get; set; }
        public IMessagingService MessagingService { get; set; }
        public IContentService ContentService { get; set; }

        protected override void OnList(ContactListViewModel model)
        {
            model.ListInfo.SetDefaults("FirstName", false);
            model.Items = this.UserService.FindAllContact();
        }

        protected override bool OnMultipleDelete(ContactListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.UserService.DeleteContact(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        protected override IViewFilter<Contact> BindFilter()
        {
            var filter = new ContactFilter
                             {
                                 AllOrigenTypes = from OrigenType s in Enum.GetValues(typeof(OrigenType))
                                                  select new
                                                             {
                                                                 Id = (int)s,
                                                                 Name = this.Resource(string.Format("Core,{0}", s))
                                                             }
                             };

            UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(ContactListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ContactListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Contact LoadItem(ContactFormViewModel model)
        {
            return this.UserService.GetContact(model.Id);
        }

        protected override void LoadFormModelData(ContactFormViewModel model)
        {
            model.AllOrigenTypes = from OrigenType s in Enum.GetValues(typeof(OrigenType))
                                   select new
                                   {
                                       Id = (int)s,
                                       Name = this.Resource(string.Format("Core,{0}", s.ToString()))
                                   };
        }

        protected override void OnNew(ContactFormViewModel model)
        {
            model.Item.Code = UserService.GenerateContactCode();
        }

        protected override void OnEdit(ContactFormViewModel model)
        {

        }

        protected override void OnSave(ContactFormViewModel model, Contact item)
        {
            if (model.IsNew())
            {
                item.Parent = UserService.GetContact(Core.Membership.Contact.RootCode);
            }

            item.AddComment(model.ContactComent);

            ContentService.SaveComment(model.ContactComent);

            this.UserService.SaveContact(item);
            
            
        }

        protected override void OnDelete(ContactFormViewModel model, Contact item)
        {
            try
            {
                this.UserService.DeleteContact(item);

                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }

        }

        protected override void OnShow(ContactFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(ContactFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Contact_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(ContactFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(ContactFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, Comments"), this.Url.Action("ShowComments","Contact",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ContactFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Contact",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                       };


        }

        protected IList<RelatedAction> GetCommentsFormRightTabs(ContactFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, Comments"), this.Url.Action("ShowComments","Contact",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                       };
        }

        protected IList<RelatedAction> GetCommentsFormLeftTabs(ContactFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Contact",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ContactFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print")};

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };

        }


        protected override ActionResult GetListResult(ContactListViewModel model)
        {
            var excludedProperties = new List<string> { "Id", "Reference", "Reason", "AclCacheHierarchies", "Contents", "Parent", "NoInheritPermissions", "Children", "FieldValues", "Comments", "MetaTitle", "MetaDescription", "MetaKeyWords", "Schemas", "HasCachedAcl", "AclEntries" };

            if (model.ListInfo.Format == ListFormat.Csv)
            {
                return new CsvResult(model.Items, excludedProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                return new XmlResult<Contact>(model.Items);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"FirstName", this.Resource("Core, FirstName")},
                                             {"LastName", this.Resource("Core, LastName")},
                                             {"Email", this.Resource("Core, Email")},
                                             {"DateCreated", this.Resource("Core, DateCreated")},
                                             {"DateModified", this.Resource("Core, DateModified")},

                                         };

                return new PdfResult(model.Items, "Listado de contactos", properties);
            }
            else if(model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"FirstName", this.Resource("Core, FirstName")},
                                                {"LastName", this.Resource("Core, LastName")},
                                                {"Email", this.Resource("Core, Email")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, Contacts"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }


        protected override PageInfo GetPageInfo(ContactFormViewModel model)
        {
            return new PageInfo
            {

                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Core, Contact"), this.Resource("Core, New")) : this.Resource("News, Contact") + "," + model.Item.FirstName + " " + model.Item.LastName,

            };
        }


        [RequiresPermission("")]
        [IsVisible]
        public ActionResult Contact(ContactFormViewModel model)
        {
            return View("ContactPopup", model);
        }

        [RequiresPermission("")]
        public ActionResult SendContact(ContactFormViewModel model)
        {
            var item = new Contact();

            model.Item.Origen = OrigenType.FormContact;

            var contact = UserService.GetContactByEmail(model.Item.Email);
            if (contact != null)
            {
                item = contact;
                model.Item.Code = item.Code;
            }
            else
            {
                model.Item.Code = UserService.GenerateContactCode();
            }

            model.ValidateFormContact(this);

            if (ModelState.IsValid)
            {
                model.UpdateItem(item);

                TempData[MessageType.Success] = this.Resource("Messages, FormOK");

                this.OnSave(model, item);

                SendMail(model);

                model.Item = item;

                return View("SendContact", model);
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            return View("ContactPopup", model);
        }

        [RequiresPermission("View")]
        public ActionResult ShowComments(ContactFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.RelatedActions = this.GetFormRelatedActions(model);
            model.LeftTabsActions = this.GetCommentsFormLeftTabs(model);
            model.RigthTabsActions = this.GetCommentsFormRightTabs(model);
            model.PageInfo = this.GetPageInfo(model);

            return View("ShowComments", model);
        }

        private bool SendMail(ContactFormViewModel model)
        {
            var sender = new MailAddress(GlobalSettings.Current.Client, MailSettings.Current.ContactMail);

            var subject = string.Format("{0} - {1}", this.Resource("Core, FormContact"), GlobalSettings.Current.Client);

            var contactMessageData = new ContactNotificationMessage(this.HttpContext, subject, model);

            var recipients = new MailAddress("WebMaster", MailSettings.Current.WebmasterMail);
            
            return MessagingService.Send(sender, recipients, contactMessageData);;
        }


        [PopupAction]
        [RequiresPermission("")]
        public ActionResult ShowAuthorizedContactsPopup(AuthorizedContactPopupViewModel model, ListInfo listInfo)
        {
            model.All = UserService.FindAllContact().Where(x => x.LOPD);

            model.Selected = new List<Contact>();
            model.ListInfo = listInfo;
            model.ListInfo.SetDefaults("Name", false);

            model.Filter = BindFilter();

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.All = model.Filter.Apply(model.All);
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            model.All = model.All
                .OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

            return View("AuthorizedContactsPopup", model);
        }
    }
}
