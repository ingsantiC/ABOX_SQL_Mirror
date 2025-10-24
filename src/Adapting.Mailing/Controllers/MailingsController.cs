namespace Adapting.Mailing.Controllers
{
    using Adapting.Common.Events;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;

    using Adapting.Core.Portal;

    using Common.Attributes;
    using Common.Interfaces;
    using Common.Messaging;
    using Common.Util;
    using Core.Contents;
    using Core.Template;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Providers;
    using Core.Web.Util;
    using Domain;
    using System;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Controllers;
    using Network.Domain.Messaging;
    using Services;
    using Common.Exceptions;
    using Core.Web.Settings;
    using Core.Web.Models;

    using System.IO;

    [Area("Mailing")]
    [ManagesEntity("Mailings")]
    public class MailingsController : CommonController<Mailing, Guid, MailingListViewModel, MailingFormViewModel>
    {
        public IMailingService MailingService { get; set; }

        public IMessagingService MessagingService { get; set; }

        public ITemplateService TemplateService { get; set; }

        public IContentService ContentService { get; set; }

        public IRepositoryService RepositoryService { get; set; }

        public ISessionContainer SessionContainer { get; set; }

        public ISiteService SiteService { get; set; }

        [RequiresPermission("Edit")]
        public ActionResult ConfirmContentsCollector(MailingFormViewModel model)
        {
            var contentsCollector = this.SessionContainer.GetValue<ContentsCollector>(ContentsCollectorController.CollectorName);

            if (contentsCollector == null)
            {
                TempData[MessageType.Error] = this.Resource("Core, NoContentCollectorCreated");

                return RedirectToAction("List");
            }

            var item = this.LoadItem(model);

            if (item == null)
            {
                TempData[MessageType.Error] = this.Resource("Mailing, MailingNotFound");

                return RedirectToAction("List");
            }

            var contents = contentsCollector.GetContents();

            if (contents != null)
            {
                this.MailingService.AddRelatedContents(item, contents);
            }

            this.SessionContainer.SetValue(ContentsCollectorController.CollectorName, null);

            TempData[MessageType.Success] = this.Resource("Mailing, ContentsAddedSuccessfull");

            return RedirectToAction("ShowContents", new { Id = model.Id });
        }

        [RequiresPermission("Edit")]
        public ActionResult SortContents(MailingFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Mailing), model.Id);
            }

            CheckPermission(model.Item, ContentPermissionType.View);

            return View("Contents", model);

        }

        [RequiresPermission("Edit")]
        public ActionResult ShowContents(MailingContentsListViewModel model)
        {
            model.Item = this.MailingService.GetMailing(model.Id);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Mailing), model.Id);
            }

            CheckPermission(model.Item, ContentPermissionType.View);

            model.ContentsPresentation = new List<ContentPresentation>();

            var contentPresentationProvider = ServiceLocator.Current.GetInstance<ContentPresentationProvider>();

            if (contentPresentationProvider != null)
            {
                if (model.Item.ContentRelations.Count == 0)
                {
                    TempData[MessageType.Info] = this.Resource("Mailing, HasntRelatedContentsInfo");
                }

                var contentRelationsOrdered = model.Item.ContentRelations.GroupBy(x => x.Area);

                model.GroupedContents = new Dictionary<MailingArea, IList<ContentPresentation>>();


                foreach (var contentRelationGroup in contentRelationsOrdered)
                {
                    var presentationList = new List<ContentPresentation>();

                    foreach (var contentRelation in contentRelationGroup.OrderBy(x => x.Position))
                    {
                        var contentPresentation = contentPresentationProvider.GetContentPresentation(contentRelation.Target);

                        if (contentPresentation != null)
                        {
                            var typeStaticContent = contentRelation.Target.GetType().Name;

                            var algo = (TemplateEntity)Enum.Parse(typeof(TemplateEntity), typeStaticContent, true);

                            var template = TemplateService.GetDefaultTemplateByEntityAndType(algo, TemplateType.MailingSummary);

                            var contentListHtml = contentPresentation.GetPresentation(this, contentRelation.Target, BaseUrlHelper.GetBaseUrl(HttpContext), template, this.User);

                            var contentPresentationItem = new ContentPresentation
                            {
                                ContentRelation = contentRelation,

                                PresentationString = contentListHtml
                            };

                            presentationList.Add(contentPresentationItem);
                        }
                    }

                    if (contentRelationGroup.Key != MailingArea.None)
                    {
                        model.GroupedContents.Add(contentRelationGroup.Key, presentationList);
                    }
                    else
                    {
                        model.NoneAreaContents = presentationList;
                    }
                }

                if (!model.GroupedContents.ContainsKey(MailingArea.Highlights))
                {
                    model.GroupedContents.Add(MailingArea.Highlights, new List<ContentPresentation>());
                }

                if (!model.GroupedContents.ContainsKey(MailingArea.Contents1))
                {
                    model.GroupedContents.Add(MailingArea.Contents1, new List<ContentPresentation>());
                }

                if (!model.GroupedContents.ContainsKey(MailingArea.Contents2))
                {
                    model.GroupedContents.Add(MailingArea.Contents2, new List<ContentPresentation>());
                }
                if (model.NoneAreaContents == null)
                {
                    model.NoneAreaContents = new List<ContentPresentation>();
                }


                model.GroupedContents = model.GroupedContents.OrderBy(x => x.Key).ToDictionary(x => x.Key, y => y.Value);
            }

            model.PageInfo = this.SetStepPageInfo(this.Resource("Mailing, ShowContents"), model.Item);

            return View("Contents", model);
        }

        [RequiresPermission("Edit")]
        public ActionResult SaveContents(MailingContentsListViewModel model)
        {
            if (model.Item == null)
            {
                TempData[MessageType.Error] = this.Resource("Mailing, MailingNotFound");

                return RedirectToAction("List");
            }

            if (model.ContentRelations != null)
            {
                model.Item = this.MailingService.UpdateRelatedContents(model.Item, model.ContentRelations);

                TempData[MessageType.Success] = this.Resource("Mailing, ContentsRemovedSuccessfull");
            }

            switch (model.FormStep)
            {
                case MailingFormStep.MailList:
                    return RedirectToAction("ShowMailList", new { Id = model.Item.Id });
                case MailingFormStep.SendConfirmation:
                    return RedirectToAction("SendConfirmation", new { Id = model.Item.Id });

            }

            return RedirectToAction("ShowContents", new { Id = model.Item.Id, Preview = model.Preview });
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteContents(MailingContentsListViewModel model)
        {
            if (model.Item == null)
            {
                TempData[MessageType.Error] = this.Resource("Mailing, MailingNotFound");

                return RedirectToAction("List");
            }

            if (model.Contents != null)
            {
                model.Item = this.MailingService.RemoveRelatedContents(model.Item, model.Contents);

                TempData[MessageType.Success] = this.Resource("Mailing, ContentsRemovedSuccessfull");
            }

            return RedirectToAction("ShowContents", new { Id = model.Item.Id });
        }

        [RequiresPermission("Copy")]
        [IsVisible]
        public ActionResult CreateCopyMultiple(MailingListViewModel model)
        {
            foreach (var mailing in model.Items)
            {
                CopyMailing(mailing);
            }

            TempData[MessageType.Success] = this.Resource("Messages, CopyOK");

            return RedirectToAction("List");

        }

        [RequiresPermission("Copy")]
        [IsVisible]
        public ActionResult CreateCopy(MailingFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Mailing), model.Id);
            }

            model.Item = CopyMailing(model.Item);

            TempData["success"] = this.Resource("Messages, CopyOK");

            return RedirectToAction("Show", new { Id = model.Item.Id });

        }

        [NonAction]
        private Mailing CopyMailing(Mailing mailing)
        {
            var copyMailing = MailingService.CreateAndSaveMailingCopy(mailing);

            return copyMailing;
        }

        [RequiresPermission("Send")]
        [IsVisible]
        public ActionResult Send(MailingFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Mailing), model.Id);
            }

            CheckPermission(model.Item, ContentPermissionType.Edit);

            var e = new SaveEventArgs();

            Services.MailingService.OnBeforeSendingMailing(model.Item, e);

            if (!e.Cancel)
            {
                model.SendMailingValidate(this);

                if (ModelState.IsValid)
                {
                    SendMailing(model);
                    Services.MailingService.OnAfterSendingMailing(model.Item, e);
                    return RedirectToAction("List");
                }

                var multipleAddress = MailingService.GetAddresses(model.Item.MailList);
                model.Addresses = multipleAddress.Addresses;

                model.AddressesListInfo.SetDefaults("Address", true);

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");
                }

            }
            else
            {
                throw new OperationNotPossibleException(e.Message);
            }

            LoadFormModelData(model);

            model.PageInfo = GetPageInfo(model);
            model.RigthTabsActions = GetFormRightTabs(model);
            model.LeftTabsActions = GetFormLeftTabs(model);

            return View("SendConfirmation", model);

        }


        private void SendMailing(MailingFormViewModel model)
        {
            var isSent = true;
            var sender = new MailAddress(model.Item.SenderName, model.Item.SenderEmail);

            var addresses = MailingService.GetAddresses(model.Item.MailList);

            var mailingUrl = Url.Action("Preview", "Mailings", new { Id = model.Item.Id });

            var sentsMails = 0;
            var sentAddresses = new List<ISingleAddress>();
            var notSentMails = 0;
            var notSentAddresses = new List<ISingleAddress>();

            var sbErrors = new StringBuilder();
            foreach (var address in addresses.Addresses)
            {
                var cancelUrl = Url.Action("CancelSuscription", "Account", new { area = "Network", email = address.Address });

                var message = MailingService.CreateMessage(this, model.Item, cancelUrl, mailingUrl, BaseUrlHelper.GetBaseUrl(HttpContext), this.User);

                bool success;

                var result = MessagingService.Send(sender, address, message, out success);

                if (!success)
                {
                    isSent = false;
                    notSentMails++;
                    notSentAddresses.Add(address);

                    sbErrors.AppendFormat(
                        "[{0}] Error al enviar el mailing al correo {1} el error es el siguiente: {2} \r\n", DateTime.Now,
                        result.Recipient, result.Error);

                }
                else
                {
                    sentsMails++;
                    sentAddresses.Add(address);
                }
            }

            if (isSent)
            {
                TempData[MessageType.Success] = this.Resource("Mailing, MailingSentSuccessfully", sentsMails, Url.Action("Show", "Mailings", new { Area = "Mailing", Id = model.Item.Id, selectedTab = "tabMailListResult" }));
            }
            else
            {
                TempData[MessageType.Warning] = this.Resource("Mailing, MailingSentWarning", sentsMails,
                                                              notSentMails,
                                                              Url.Action("Show", "Mailings", new { Area = "Mailing", Id = model.Item.Id, selectedTab = "tabMailListResult" }));

                // Almacenamos mailing enviado en el repositorio
                var repositoryPath = RepositoryService.GetRepository(MailingModule.MailingRepository).RootPath;

                var mailingErrorFilePath = Path.Combine(repositoryPath, "errors" + model.Item.Id + ".txt");

                using (var mailingFile = System.IO.File.CreateText(mailingErrorFilePath))
                {
                    mailingFile.Write(sbErrors);
                }

                model.Item.Errors = true;
            }

            var sentMessage = MailingService.CreateMessage(this, model.Item, string.Empty, mailingUrl, BaseUrlHelper.GetBaseUrl(HttpContext), this.User);

            MailingService.SetMailingAsSent(model.Item, sentAddresses, notSentAddresses, sentMessage != null ? sentMessage.Body : string.Empty);
        }

        [RequiresPermission("Edit")]
        public ActionResult Restart(MailingFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Mailing), model.Id);
            }


            MailingService.RestartMailing(model.Item);

            TempData[MessageType.Success] = this.Resource("Mailing, SuccessRestart");

            return RedirectToAction("Edit", model.GetFormRouteValues());
        }

        [RequiresPermission("View")]
        public ActionResult Preview(MailingFormViewModel model)
        {

            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Mailing), model.Id);
            }

            CheckPermission(model.Item, ContentPermissionType.View);

            var defaultSiteView = this.SiteService.GetDefaultSiteView()
                                  ?? HttpContext.Items[HttpContextKeys.SiteView] as SiteView
                                  ?? SiteViewHelpers.GetSiteViewFromUrl(this.HttpContext);

            model.MailingMessage = MailingService.CreateMessage(this, model.Item,
                                                                    Url.Action("CancelSuscription", "Account", new { area = "Network" }),
                                                                    Url.Action("Preview", "Mailings", new { Id = model.Item.Id }),
                                                                    BaseUrlHelper.GetBaseUrl(HttpContext),
                                                                    this.User);

            return View("Preview", model.MailingMessage);
        }

        [RequiresPermission("View")]
        public ActionResult ShowMailList(MailingFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Mailing), model.Id);
            }

            CheckPermission(model.Item, ContentPermissionType.View);

            model.PageInfo = this.SetStepPageInfo(this.Resource("Mailing, MailList"), model.Item);

            return View("MailList", model);
        }

        private PageInfo SetStepPageInfo(string stepName, Mailing item)
        {
            return new PageInfo
            {

                Title = stepName + "," + item.Name,
                Header = this.Resource("Mailing, SingularMailing"),
                SubHeader = this.Resource("Mailing, SingularMailing"),
            };
        }

        [RequiresPermission("Edit")]
        public ActionResult SaveMailist(MailingFormViewModel model)
        {

            var item = LoadItem(model);

            if (item == null)
            {
                throw new ResourceNotFoundException(typeof(Mailing), model.Id);
            }

            model.ValidateMailList(this);

            if (ModelState.IsValid)
            {
                model.UpdateMailList(model.Item.MailList, item);

                MailingService.SaveMailList(item.MailList);
                MailingService.SaveMailing(item);

                SetRedirectToAction(model, item);

                model.Item = item;

                TempData[MessageType.Success] = this.Resource("Messages, EditOK");

                if (!string.IsNullOrEmpty(model.ActionToRedirect))
                {
                    return Redirect(model.ActionToRedirect);
                }

                model.PageInfo = this.SetStepPageInfo(this.Resource("Mailing, MailList"), model.Item);
                model.RigthTabsActions = GetFormRightTabs(model);
                model.LeftTabsActions = GetFormLeftTabs(model);



                return View("MailList", model);
            }

            if (!TempData.ContainsKey(MessageType.Error))
            {
                TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");
            }

            LoadFormModelData(model);

            model.PageInfo = this.SetStepPageInfo(this.Resource("Mailing, MailList"), model.Item);
            model.RigthTabsActions = GetFormRightTabs(model);
            model.LeftTabsActions = GetFormLeftTabs(model);

            return View("MailList", model);

        }

        [RequiresPermission("View")]
        public ActionResult SendConfirmation(MailingFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Mailing), model.Id);
            }

            CheckPermission(model.Item, ContentPermissionType.View);

            var defaultSiteView = this.SiteService.GetDefaultSiteView()
                                    ?? HttpContext.Items[HttpContextKeys.SiteView] as SiteView
                                    ?? SiteViewHelpers.GetSiteViewFromUrl(this.HttpContext);

            var siteViewUrl = SiteViewHelpers.GetSiteViewUrl(this.HttpContext, defaultSiteView.Domain);

            model.MailingMessage = MailingService.CreateMessage(this, model.Item,
                                                                     Url.Action("CancelSuscription", "Account", new { area = "Network" }),
                                                                     Url.Action("Preview", "Mailings", new { Id = model.Item.Id }),
                                                                     BaseUrlHelper.GetBaseUrl(HttpContext),
                                                                     this.User);

            var multipleAddress = MailingService.GetAddresses(model.Item.MailList);
            model.Addresses = multipleAddress.Addresses;

            model.MailListUsersListInfo.SetDefaults("FullName", true);
            model.MailListUsertTypesListInfo.SetDefaults("Name", true);
            model.MailListRolesListInfo.SetDefaults("Name", true);
            model.MailListOrganizationsListInfo.SetDefaults("Name", true);

            if (model.Item.MailList != null)
            {
                model.Item.MailList.Users.OrderBy(model.MailListUsersListInfo.SortColumn,
                                                  model.MailListUsersListInfo.SortAscending);

                model.Item.MailList.UserTypes.OrderBy(model.MailListUsertTypesListInfo.SortColumn,
                                                      model.MailListUsertTypesListInfo.SortAscending);


                model.Item.MailList.Roles.OrderBy(model.MailListRolesListInfo.SortColumn,
                                                  model.MailListRolesListInfo.SortAscending);


                model.Item.MailList.Organizations.OrderBy(model.MailListOrganizationsListInfo.SortColumn,
                                                  model.MailListOrganizationsListInfo.SortAscending);

            }

            model.AddressesListInfo.SetDefaults("Address", true);

            model.Addresses = model.Addresses.OrderBy(model.AddressesListInfo.SortColumn,
                                                      model.AddressesListInfo.SortAscending);



            model.PageInfo = this.SetStepPageInfo(this.Resource("Mailing, SendMailing"), model.Item);

            return View("SendConfirmation", model);
        }

        protected override void OnList(MailingListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            model.Items = MailingService.FindAllVisibleMailings();
        }

        protected override IViewFilter<Mailing> BindFilter()
        {
            var filter = new MailingFilter();

            UpdateModel(filter);

            filter.SendOptions = new Dictionary<int, string>
                                     {
                                         {0, this.Resource("Core, All")},
                                         {1, this.Resource("Core, Yes")},
                                         {2, this.Resource("Core, No")}
                                     };

            return filter;
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteAttachFile(MailingFormViewModel model)
        {
            var item = this.LoadItem(model);

            if (item != null)
            {

                CheckPermission(model.Item, ContentPermissionType.Edit);

                var attachfile = item.AttachFile;

                item.ClearAttachFile();

                this.MailingService.SaveMailing(item);

                ContentService.DeleteFile(attachfile);

                return Content("OK");
            }

            return Content("Error");
        }

        [RequiresPermission("View")]
        public ActionResult ShowErrorsReport(Guid id)
        {
            var repository = RepositoryService.GetRepository(MailingModule.MailingRepository);

            var fileName = "errors" + id + ".txt";

            var mailingFilePath = Path.Combine(repository.RootPath, fileName);

            var content = repository.GetContent(mailingFilePath);

            return this.File(content, "text/html", fileName);
        }

        [RequiresPermission("View")]
        public ActionResult ShowSentHtml(Guid id)
        {
            var repository = RepositoryService.GetRepository(MailingModule.MailingRepository);

            var fileName = id + ".htm";

            var mailingFilePath = Path.Combine(repository.RootPath, fileName);

            var content = repository.GetContent(mailingFilePath);

            return this.File(content, "text/html", fileName);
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
            return new List<ListAction>
                       {
                        new ListAction("CreateCopyMultiple",this.Resource("Mailing, CreateCopy",new{controller="Mailings"}))
                       };
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(MailingListViewModel model)
        {


            return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedAction> GetListRightTabs(MailingListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(MailingListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Mailing LoadItem(MailingFormViewModel model)
        {
            return MailingService.GetMailing(model.Id);
        }

        protected override void LoadFormModelData(MailingFormViewModel model)
        {
            model.AllTemplates = TemplateService.FindAllTemplatesByEntity(TemplateEntity.Mailing);
            model.IsCodeEditable = MailingService.IsMailingCodeEditable();
        }

        protected override void OnNew(MailingFormViewModel model)
        {
            model.Item.SenderName = GlobalSettings.Current.Client;

            model.Item.SenderEmail = MailSettings.Current.MailingMail;

            model.Item.Code = MailingService.GenerateMailingCode();
        }

        protected override void OnEdit(MailingFormViewModel model)
        {

        }

        protected override void OnSave(MailingFormViewModel model, Mailing item)
        {

            if (model.IsNew())
            {
                var rootMailing = MailingService.GetRootMailing();

                rootMailing.AddChildren(item);
            }

            if (model.AttachFile != null)
            {
                var ext = Path.GetExtension(model.AttachFile.FileName);
                var name = Path.GetFileName(model.AttachFile.FileName);
                
                if (name != null && ext != null)
                {
                    var fileName = name.Replace(ext, string.Empty).Sanitize();

                    var file = new Core.Contents.File
                        {
                            Code = item.Code + "_file",
                            Name = fileName,
                            Path = item.Id + item.Code + ext,
                            Size = model.AttachFile.ContentLength,
                            MimeType = model.AttachFile.ContentType,
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.Now,
                            RepositoryName = MailingModule.MailingRepository
                        };

                    RepositoryService.GetRepository(MailingModule.MailingRepository).SaveContent(model.AttachFile.InputStream, file);

                    ContentService.SaveFile(file, true, false);

                    file.Parent = item;

                    item.SetAttachFile(file);
                }
            }

            MailingService.SaveMailing(item);

            if (item.AttachFile != null)
            {
                ContentService.SaveFile(item.AttachFile, true, true);
            }


            SetRedirectToAction(model, item);
        }

        protected override void OnDelete(MailingFormViewModel model, Mailing item)
        {
            this.MailingService.DeleteMailing(item);
        }

        protected override void OnShow(MailingFormViewModel model)
        {
            var item = model.Item;

            UpdateModel(model);

            model.Item = item;

            if (!model.Item.IsSended)
            {
                return;
            }

            model.SentAddresses = MailingService.GetAddressesFromSendedMailing(model.Item);

            if (model.AddressesListInfo != null)
            {
                switch (model.AddressesListInfo.SortColumn)
                {
                    case "Address":
                        model.SentAddresses = model.AddressesListInfo.SortAscending
                                                    ? model.SentAddresses.OrderBy(x => x.Address.Address)
                                                    : model.SentAddresses.OrderByDescending(x => x.Address.Address);
                        break;
                    case "Name":
                        model.SentAddresses = model.AddressesListInfo.SortAscending
                                                    ? model.SentAddresses.OrderBy(x => x.Address.Name)
                                                    : model.SentAddresses.OrderByDescending(x => x.Address.Name);
                        break;
                    case "Sent":
                        model.SentAddresses = model.AddressesListInfo.SortAscending
                                                    ? model.SentAddresses.OrderBy(x => x.Sent)
                                                    : model.SentAddresses.OrderByDescending(x => x.Sent);
                        break;
                    default:
                        model.SentAddresses = model.SentAddresses.OrderBy(x => x.Address.Address);
                        break;
                }
            }
        }

        protected override IList<ListAction> GetFormActions(MailingFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsSended)
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Mailings_Edit" }) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                }
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Mailings_Delete" }) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User, model.Item))
                {
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }

            }

            return actions;
        }

        protected override ListAction GetCancelAction(MailingFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(MailingFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(MailingFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(MailingFormViewModel model)
        {
            if (model.Item == null)
            {
                return new List<RelatedActionsGroup>();
            }

            var actionsGroup = new List<RelatedActionsGroup>();

            var group = new RelatedActionsGroup { Title = this.Resource("Core, Actions") };

            var createCopyAction = new RelatedAction(this.Resource("Mailing, CreateCopy"),
                                                     Url.Action("CreateCopy", "Mailings", new { Id = model.Item.Id }),
                                                     string.Empty);

            group.RelatedActions = new List<RelatedAction> { createCopyAction };

            actionsGroup.Add(group);

            return actionsGroup;
        }

        private void SetRedirectToAction(MailingFormViewModel model, Mailing item)
        {
            switch (model.FormStep)
            {
                case MailingFormStep.BasicData:
                    model.ActionToRedirect = Url.Action("Edit", new { Id = item.Id });
                    break;
                case MailingFormStep.MailList:
                    model.ActionToRedirect = Url.Action("ShowMailList", new { Id = item.Id });
                    break;
                case MailingFormStep.SendConfirmation:
                    model.ActionToRedirect = Url.Action("SendConfirmation", new { Id = item.Id });
                    break;
                case MailingFormStep.Contents:
                    model.ActionToRedirect = Url.Action("ShowContents", new { Id = model.Id });
                    break;
            }
        }

        protected override bool CheckCustomPermissions(Mailing item, ContentPermissionType permission)
        {
            if (item.IsSended && permission == ContentPermissionType.Edit)
            {
                AuditService.RegisterAccessDenied(this.User, item, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            return true;
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(false);
                }
            }

            var content = ContentService.GetContentByCode(code);

            return Json(content == null);
        }

        protected override PageInfo GetPageInfo(MailingFormViewModel model)
        {
            return new PageInfo
            {

                Title = model.IsNew()
                        ? string.Format("{0} : {1}", this.Resource("Mailing, SingularMailing"), this.Resource("Core, New"))
                        : this.Resource("Mailing, SingularMailing") + "," + model.Item.Name,
                Header = this.Resource("Mailing, SingularMailing"),
                SubHeader = this.Resource("Mailing, SingularMailing"),
            };
        }

        protected override bool OnMultipleDelete(MailingListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.MailingService.DeleteMailing(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

    }
}
