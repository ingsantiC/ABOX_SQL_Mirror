namespace Adapting.Mailing.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Messaging;
    using Common.Util;
    using Common.Validation;
    using Core.Contents;
    using Core.Template;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Network.Helpers;
    using System.Web;

    public class MailingFormViewModel : FormViewModel<Mailing, Guid>
    {
        public ListInfo MailListRolesListInfo { get; set; }
        public ListInfo MailListContactsListInfo { get; set; }
        public ListInfo MailListUsersListInfo { get; set; }
        public ListInfo MailListUsertTypesListInfo { get; set; }
        public ListInfo MailListOrganizationsListInfo { get; set; }
        public ListInfo AddressesListInfo { get; set; }
        public IMessageData MailingMessage { get; set; }
        public IEnumerable<ISingleAddress> Addresses { get; set; }
        public IEnumerable<SentMailInfo> SentAddresses { get; set; }
        public MailingFormStep FormStep { get; set; }
        public bool Preview { get; set; }
        public IList<Template> AllTemplates { get; set; }
        public HttpPostedFileBase AttachFile { get; set; }

        /// <summary>
        /// Indica si el código del documento es editable en el alta (en la edición nunca)
        /// </summary>
        public bool IsCodeEditable { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(Mailing item)
        {
            if (this.IsNew())
            {
                item.Code = this.Item.Code;
            }

            item.Subject = this.Item.Subject;
            item.Template = Item.Template;

            if (!this.IsNew())
            {
                if (this.Item.Body != item.Body)
                {
                    item.BodyBackup = item.Body;
                }

            }

            item.Body = this.Item.Body;

            item.SenderName = this.Item.SenderName;
            item.SenderEmail = this.Item.SenderEmail;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            if (Item.Template == null)
            {
                controller.ModelState.AddModelError("Template", controller.S("SelectTemplate", "Mailing"));
            }

            var contents = contentService.FindContentsByCodeExceptActualContent(Item.Code,Id);

            if (contents.Count > 0)
            {
                controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
            }

            if (string.IsNullOrEmpty(Item.Body))
            {
                controller.ModelState.AddModelError("body", controller.Resource("Mailing, BodyMissing"));
            }

            if (!string.IsNullOrEmpty(Item.SenderEmail) && !ValidationHelpers.IsEmail(Item.SenderEmail))
            {
                controller.ModelState.AddModelError("senderEmail", controller.S("NoValidEmail"));
            }

            if (this.AttachFile != null && this.AttachFile.ContentLength > 0)
            {
                if (this.AttachFile.ContentLength > GlobalSettings.Current.MaxFileSize)
                {
                    controller.ModelState.AddModelError("attachFile", controller.Resource("Mailing, ToLargeAttachFile", GlobalSettings.Current.MaxFileSize));
                }

                if (!ValidationHelpers.IsSupportedExtension(this.AttachFile.FileName, GlobalSettings.Current.SupportedExtensions))
                {
                    if (!ValidationHelpers.IsSupportedExtension(this.AttachFile.FileName, GlobalSettings.Current.SupportedImageExtensions))
                    {
                        controller.ModelState.AddModelError("attachFile", controller.Resource("Core, UnSupportedExtension", ListExtensions.ToString(GlobalSettings.Current.SupportedExtensions) + ", " + ListExtensions.ToString(GlobalSettings.Current.SupportedImageExtensions)));
                    }
                }
                
            }

        }

        public void ValidateMailList(Controller controller)
        {
            var ulBuilder = new TagBuilder("ul");

            if (this.Item.MailList.NotRegisteredMails != null && this.Item.MailList.NotRegisteredMails.Count > 0)
            {
                bool isvalid = true;
                var notValidEmails = new StringBuilder();
                var sbInvalidMailsli = new StringBuilder();

                foreach (var notRegisteredMail in this.Item.MailList.NotRegisteredMails)
                {

                    if (!string.IsNullOrEmpty(notRegisteredMail) && !ValidationHelpers.IsEmail(notRegisteredMail))
                    {
                        isvalid = false;
                        notValidEmails.AppendFormat("{0}, ", notRegisteredMail);
                        var liBuilder = new TagBuilder("li")
                                            {
                                                InnerHtml = string.Format("{1}, {0}", notRegisteredMail, controller.Resource("Mailing, NotRegisteredUsers"))
                                            };

                        sbInvalidMailsli.Append(liBuilder.ToString(TagRenderMode.Normal));
                    }

                }

                if (!isvalid)
                {
                    ulBuilder.InnerHtml = sbInvalidMailsli.ToString();
                    controller.TempData[MessageType.Error] = string.Format("{0} <br/> {1}",
                                                                           controller.Resource("Mailing, InvalidMails"),
                                                                           ulBuilder.ToString(TagRenderMode.Normal));


                    controller.ModelState.AddModelError("NotRegisteredUsers", string.Format("{0}: {1}", controller.Resource("Mailing, InvalidMails"), notValidEmails));
                }
            }
        }

        public void UpdateMailList(MailList list, Mailing item)
        {
            if (item.MailList != null)
            {
                item.MailList.Users = list.Users;
                item.MailList.Roles = list.Roles;
                item.MailList.UserTypes = list.UserTypes;
                item.MailList.Organizations = list.Organizations;
                item.MailList.Contacts = list.Contacts;
                item.MailList.NotRegisteredMails = list.NotRegisteredMails;

            }
            else
            {
                item.SetMailList(list);
            }


        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary(new { Id = this.Item.Id, Preview = this.Preview });
        }

        public void SendMailingValidate(Controller controller)
        {
            if (this.Item.MailList == null)
            {
                controller.ModelState.AddModelError("MailList", controller.Resource("Mailing, NoMailList"));
            }
            else
            {
                this.ValidateMailList(controller);
            }

            base.Validate(controller);
        }
    }

    public enum MailingFormStep
    {
        BasicData = 1,
        MailList,
        Contents,
        SendConfirmation
    }
}
