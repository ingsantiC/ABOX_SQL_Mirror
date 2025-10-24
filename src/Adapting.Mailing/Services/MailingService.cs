namespace Adapting.Mailing.Services
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Web.Mvc;
    using Common.Providers;
    using CodeGenerators.Context;
    using Common.Data;
    using Common.Messaging;
    using Common.Validation;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Core.Template;
    using Core.Web.Providers;
    using Domain;
    using Helpers;
    using Messaging;
    using Network.Domain.Messaging;
    using Common.Events;
    using Common.Exceptions;
    using Network.Helpers;

    public class MailingService : IMailingService
    {
        private IContentRepository<Mailing> MailingRepository { get; set; }
        private IRepository<MailList> MailListRepository { get; set; }
        private IRepository<MailingContentRelation> MailingContentRelationsRepository { get; set; }
        private IRepository<ContentRelation> ContentRelationsRepository { get; set; }
        public ContentPresentationProvider PresentationProvider { get; set; }
        public CodeGenerationProvider CodeGenerationProvider { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public ITemplateService TemplateService { get; set; }

        public MailingService(IContentRepository<Mailing> mailingRepository, IRepository<MailList> mailListRepository, IRepository<MailingContentRelation> mailingContentRelations, IRepository<ContentRelation> contentRelationsRepository, IRepositoryService repositoryService, ITemplateService templateService)
        {
            this.MailingRepository = mailingRepository;
            this.MailListRepository = mailListRepository;
            this.MailingContentRelationsRepository = mailingContentRelations;
            this.ContentRelationsRepository = contentRelationsRepository;
            this.RepositoryService = repositoryService;
            this.TemplateService = templateService;
        }

        public void Initialize()
        {

        }

        public Mailing SaveMailing(Mailing mailing)
        {
            return this.MailingRepository.SaveOrUpdateContent(mailing, true);
        }

        public Mailing GetMailing(Guid id)
        {
            return this.MailingRepository.Get(id);
        }

        public Mailing GetMailing(string code)
        {
            return this.MailingRepository.FindOne(x => x.Code == code);
        }

        public Mailing SetMailingAsSent(Mailing mailing, IList<ISingleAddress> sentAddreses, IList<ISingleAddress> notSentAddreses, string sentMessage)
        {

            var success = from address in sentAddreses select string.Format("{0},{1}", address.Address, address.Name);


            var errors = from address in notSentAddreses select string.Format("{0},{1}", address.Address, address.Name);


            mailing.SendAddresses = success.ToString(";");

            mailing.NotSentAddresses = errors.ToString(";");


            mailing.IsSended = true;
            mailing.SendDate = DateTime.Now;
            mailing.SentHtml = sentMessage;

            // Almacenamos mailing enviado en el repositorio
            var repositoryPath = RepositoryService.GetRepository(MailingModule.MailingRepository).RootPath;

            var mailingFilePath = Path.Combine(repositoryPath, mailing.Id + ".htm");

            using (var mailingFile = System.IO.File.CreateText(mailingFilePath))
            {
                mailingFile.Write(sentMessage);
            }


            return MailingRepository.SaveOrUpdate(mailing);

        }

        public Mailing RestartMailing(Mailing mailing)
        {
            if (!string.IsNullOrEmpty(mailing.BodyBackup))
            {
                var body = mailing.Body;
                mailing.Body = mailing.BodyBackup;
                mailing.BodyBackup = body;
            }

            return MailingRepository.SaveOrUpdate(mailing);
        }

        public void DeleteMailing(Mailing mailing)
        {
            var e = new DeleteEventArgs();

            OnDeletingMailingValidation(mailing, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingMailing(mailing, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            //Borramos el mailing
            this.MailingRepository.Delete(mailing);
        }

        public string GenerateMailingCode()
        {
            var code = string.Empty;

            var generator = CodeGenerationProvider.GetGenerator(typeof(Mailing));
            var context = new MailingCodeGenerationContext(this);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public bool IsMailingCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Mailing));

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return false;
        }

        public IQueryable<Mailing> FindAllMailings()
        {
            return this.MailingRepository.FindAll();
        }

        public IQueryable<Mailing> FindAllVisibleMailings()
        {
            return this.MailingRepository.FindAll().Where(x => x.Code != Mailing.RootCode);
        }

        public IQueryable<Mailing> FindMailingsBySendDate(DateTime date)
        {
            var allMailings = this.MailingRepository.FindAll();

            var initDate = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0);
            var endDate = new DateTime(date.Year, date.Month, date.Day, 23, 59, 59);

            var mailings = from mailing in allMailings
                           where mailing.SendDate >= initDate && mailing.SendDate <= endDate
                           select mailing;

            return mailings;
        }

        public MailList SaveMailList(MailList mailList)
        {
            return this.MailListRepository.SaveOrUpdate(mailList);
        }

        public MailList GetMailList(Guid id)
        {
            return this.MailListRepository.Get(id);
        }

        public IQueryable<MailList> FindAllMailLists()
        {
            return this.MailListRepository.FindAll();
        }

        public IMultipleAddress GetAddresses(MailList mailList)
        {
            return new MailingAddress(mailList);
        }

        public IList<SentMailInfo> GetAddressesFromSendedMailing(Mailing mailing)
        {
            var result = new List<SentMailInfo>();
            if (mailing.IsSended)
            {

                if (!string.IsNullOrEmpty(mailing.SendAddresses))
                {
                    var addresses = mailing.SendAddresses.Split(';');


                    foreach (var addressPair in addresses)
                    {
                        var address = addressPair.Split(',');
                        var email = address[0];
                        if (!string.IsNullOrEmpty(email))
                        {
                            if (ValidationHelpers.IsEmail(email.Trim()))
                            {

                                var addressname = addressPair.Substring(address[0].Length, addressPair.Length - address[0].Length);

                                var singleAddress = new MailAddress(addressname.TrimStart(','), address[0]);

                                result.Add(new SentMailInfo { Address = singleAddress, Sent = true });
                            }
                        }


                    }
                }

                if (!string.IsNullOrEmpty(mailing.NotSentAddresses))
                {
                    var notSentAddresses = mailing.NotSentAddresses.Split(';');

                    foreach (var addressPair in notSentAddresses)
                    {
                        var address = addressPair.Split(',');

                        var email = address[0];

                        if (!string.IsNullOrEmpty(email))
                        {
                            if (ValidationHelpers.IsEmail(email.Trim()))
                            {
                                var addressname = addressPair.Substring(address[0].Length, addressPair.Length - address[0].Length);

                                var singleAddress = new MailAddress(addressname.TrimStart(','), address[0]);

                                result.Add(new SentMailInfo { Address = singleAddress, Sent = false });
                            }
                        }


                    }
                }
            }

            return result;
        }

        public IMessageData CreateMessage(Controller controller, Mailing mailing, string cancelUrl, string mailingLink, string baseUrl, IPrincipal user)
        {
            var areasHtml = new Dictionary<string, string>();

            var highLightsHtml = this.GetHighlightHtml(controller, mailing, baseUrl, user);
            if (!string.IsNullOrEmpty(highLightsHtml))
            {
                areasHtml.Add(MailingArea.Highlights.ToString(), highLightsHtml);
            }

            var contents1Html = this.GetContents1Html(controller, mailing, baseUrl, user);

            if (!string.IsNullOrEmpty(contents1Html))
            {
                areasHtml.Add(MailingArea.Contents1.ToString(), contents1Html);
            }

            var contents2Html = this.GetContents2Html(controller, mailing, baseUrl, user);

            if (!string.IsNullOrEmpty(contents2Html))
            {
                areasHtml.Add(MailingArea.Contents2.ToString(), contents2Html);
            }

            if (mailing.AttachFile != null)
            {
                return new MailingWithAttachmentsMessage(mailing, baseUrl, cancelUrl, mailingLink, mailing.AttachFile, areasHtml);
            }

            return new MailingMessage(mailing, baseUrl, cancelUrl, mailingLink, areasHtml);
        }

        internal string GetHighlightHtml(Controller controller, Mailing mailing, string baseUrl, IPrincipal user)
        {
            var sb = new StringBuilder();

            sb.AppendFormat(
                "<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"188\"><tbody><tr><td width=\"190\" height=\"33\" align=\"left\" valign=\"top\"><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td><span class=\"Estilo15\">Destacados</span></td></tr><tr><td><img src=\"{0}\" width=\"185\" height=\"18\" /></td></tr></table></td></tr><tr><td><!-- Contenidos destacados 1 -->", string.Format("{0}/Content/Mailing/ima_menu.jpg", baseUrl));


            var highlightsContents = mailing.ContentRelations.Where(x => x.Area == MailingArea.Highlights).OrderBy(x => x.Position);


            sb.Append(this.GetContentsHtml(controller, highlightsContents, baseUrl, user));

            sb.Append("</td></tr></tbody></table>");

            return sb.ToString();

        }

        internal string GetContents1Html(Controller controller, Mailing mailing, string baseUrl, IPrincipal user)
        {

            var sb = new StringBuilder();


            sb.Append("<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"401\">");
            sb.Append("<tbody>");
            sb.Append("<tr>");
            sb.Append("<!-- Zona Contenidos 1 -->");


            var contents1Contents = mailing.ContentRelations.Where(x => x.Area == MailingArea.Contents1).OrderBy(x => x.Position);

            var count = 0;
            foreach (var content in contents1Contents)
            {
                sb.Append("<td align=\"left\" valign=\"top\" width=\"188\">");

                sb.Append(this.GetContentHtml(controller, content, baseUrl, user));

                sb.Append("</td>");

                count++;
                if (count < contents1Contents.Count())
                {
                    sb.Append("<td class=\"zd-email-vr\">&nbsp;</td>");
                }
            }
            sb.Append("</tr>");
            sb.Append("</tbody>");
            sb.Append("</table>");

            return sb.ToString();
        }

        internal string GetContents2Html(Controller controller, Mailing mailing, string baseUrl, IPrincipal user)
        {
            var sb = new StringBuilder();

            sb.Append(
                "<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"99%\"><tbody>");

            sb.Append("<tr><!-- Contenidos zona contenidos 2 --><td height=\"32\" colspan=\"2\" class=\"zd-email-hr\">&nbsp;</td></tr>");

            var contents2Contents =
                mailing.ContentRelations.Where(x => x.Area == MailingArea.Contents2).OrderBy(x => x.Position);


            foreach (var contentRelation in contents2Contents)
            {
                sb.Append(
                    "<tr valign=\"top\"><td style=\"font-family: Arial,Tahoma,Helvetica,sans-serif; font-size: 12px; color: rgb(102, 102, 102);\">");

                sb.Append(this.GetContentHtml(controller, contentRelation, baseUrl, user));


                sb.Append("</td></tr>");
            }

            sb.Append("</tbody></table>");

            return sb.ToString();
        }

        private string GetContentsHtml(Controller controller, IEnumerable<MailingContentRelation> contentRelations, string baseUrl, IPrincipal user)
        {
            var sb = new StringBuilder();

            foreach (var contentRelation in contentRelations)
            {
                sb.Append(this.GetContentHtml(controller, contentRelation, baseUrl, user));
            }

            return sb.ToString();
        }

        private string GetContentHtml(Controller controller, MailingContentRelation contentRelation, string baseUrl, IPrincipal user)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation(contentRelation.Target);

            if (contentPresentation != null)
            {
                var typeStaticContent = contentRelation.Target.GetType().Name;

                TemplateEntity entity;

                var template = new Template();

                if (Enum.TryParse(typeStaticContent, true, out entity))
                {
                    template = TemplateService.GetDefaultTemplateByEntityAndType((TemplateEntity)entity,
                                                                                TemplateType.MailingSummary);

                }

                sb.Append(contentPresentation.GetPresentation(controller, contentRelation.Target, baseUrl, template, user));
            }

            return sb.ToString();
        }

        public Mailing GetRootMailing()
        {
            return this.MailingRepository.FindOne(x => x.Parent == null);
        }

        public void RenameMailing(Mailing mailingCopy)
        {
            var name = mailingCopy.Name;

            do
            {
                name = string.Format("{0}(Copia)", name);

            } while (this.MailingRepository.FindAll().Where(x => x.Name == name).Count() > 0);

            mailingCopy.Name = name;

        }

        public Mailing CreateAndSaveMailingCopy(Mailing mailing)
        {
            var code=GenerateMailingCode();
            var mailingClone = mailing.Clone() as Mailing;
            if(mailingClone!=null)
            {
                mailingClone.Code = code;    
            }

            RenameMailing(mailingClone);

            this.SaveMailing(mailingClone);

            if (mailing.MailList != null)
            {
                var mailListClone = mailing.MailList.Clone() as MailList;

                if (mailing.MailList.Users != null && mailing.MailList.Users.Count > 0)
                {
                    mailListClone.Users = new List<User>();

                    foreach (var user in mailing.MailList.Users)
                    {
                        mailListClone.Users.Add(user);
                    }
                }
                if (mailing.MailList.Roles != null && mailing.MailList.Roles.Count > 0)
                {
                    mailListClone.Roles = new List<Role>();

                    foreach (var role in mailing.MailList.Roles)
                    {
                        mailListClone.Roles.Add(role);
                    }
                }
                if (mailing.MailList.Organizations != null && mailing.MailList.Organizations.Count > 0)
                {
                    mailListClone.Organizations = new List<Organization>();

                    foreach (var organization in mailing.MailList.Organizations)
                    {
                        mailListClone.Organizations.Add(organization);
                    }
                }
                if (mailing.MailList.UserTypes != null && mailing.MailList.UserTypes.Count > 0)
                {
                    mailListClone.UserTypes = new List<UserType>();

                    foreach (var userType in mailing.MailList.UserTypes)
                    {
                        mailListClone.UserTypes.Add(userType);
                    }
                }

                if (mailing.MailList.NotRegisteredMails != null && mailing.MailList.NotRegisteredMails.Count > 0)
                {
                    mailListClone.NotRegisteredMails = new List<string>();

                    foreach (var notRegisteredMail in mailing.MailList.NotRegisteredMails)
                    {
                        mailListClone.NotRegisteredMails.Add(notRegisteredMail);
                    }
                }

                mailingClone.SetMailList(mailListClone);


                foreach (var mailingContentRelation in mailing.ContentRelations)
                {
                    var mailingRelationClone = mailingContentRelation.Clone() as MailingContentRelation;

                    mailingClone.AddRelatedContent(mailingRelationClone);

                    this.MailingContentRelationsRepository.SaveOrUpdate(mailingRelationClone);

                }

                this.SaveMailList(mailListClone);

                this.SaveMailing(mailingClone);
            }

            return mailingClone;
        }

        public Mailing AddRelatedContents(Mailing mailing, IList<StaticContent> contents)
        {
            if (mailing == null)
            {
                throw new ArgumentNullException(nameof(mailing));
            }

            if (contents == null)
            {
                throw new ArgumentNullException(nameof(contents));
            }

            foreach (var content in contents)
            {

                var mailingRelation = new MailingContentRelation { Target = content, Area = MailingArea.Highlights };

                mailing.AddRelatedContent(mailingRelation);

                this.MailingContentRelationsRepository.SaveOrUpdate(mailingRelation);

            }


            return this.MailingRepository.SaveOrUpdate(mailing);
        }

        public Mailing RemoveRelatedContents(Mailing mailing, IList<StaticContent> contents)
        {
            if (mailing == null)
            {
                throw new ArgumentNullException(nameof(mailing));
            }

            if (contents == null)
            {
                throw new ArgumentNullException(nameof(contents));
            }

            foreach (var content in contents)
            {

                if (mailing.RelatedContents.Contains(content))
                {
                    mailing.RemoveRelatedContent(content);
                }
            }

            return this.MailingRepository.SaveOrUpdate(mailing);
        }

        public Mailing UpdateRelatedContents(Mailing mailing, IList<MailingContentRelation> contentRelations)
        {
            if (mailing == null)
            {
                throw new ArgumentNullException(nameof(mailing));
            }

            if (contentRelations == null)
            {
                throw new ArgumentNullException(nameof(contentRelations));
            }

            foreach (var contentRelation in mailing.ContentRelations)
            {
                this.MailingContentRelationsRepository.Delete(contentRelation);
            }

            mailing.ContentRelations.Clear();



            foreach (var contentRelation in contentRelations)
            {

                mailing.AddRelatedContent(contentRelation);
                this.MailingContentRelationsRepository.SaveOrUpdate(contentRelation);

            }

            return this.MailingRepository.SaveOrUpdate(mailing);
        }

        public IList<MailingContentRelation> FindAllMailingContentRelation(StaticContent content)
        {
            var result = new List<MailingContentRelation>();

            var relations = from cr in ContentRelationsRepository where cr.Target == content select cr;

            foreach (var contentRelation in relations)
            {
                var mailingRelation = this.MailingContentRelationsRepository.Get(contentRelation.Id);

                result.Add(mailingRelation);
            }

            return result;
        }

        public void DeleteMailingContentRelation(MailingContentRelation relation)
        {
            MailingContentRelationsRepository.Delete(relation);
        }

        #region Eventos

        public static event EventHandler<DeleteEventArgs> DeletingMailingValidation;

        public void OnDeletingMailingValidation(Mailing mailing, DeleteEventArgs e)
        {
            if (DeletingMailingValidation != null)
            {
                DeletingMailingValidation(mailing, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingMailing;

        public void OnBeforeDeletingMailing(Mailing mailing, DeleteEventArgs e)
        {
            if (BeforeDeletingMailing != null)
            {
                BeforeDeletingMailing(mailing, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSendingMailing;

        public static void OnBeforeSendingMailing(Mailing mailing, SaveEventArgs e)
        {
            if (BeforeSendingMailing != null)
            {
                BeforeSendingMailing(mailing, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSendingMailing;

        public static void OnAfterSendingMailing(Mailing mailing, SaveEventArgs e)
        {
            if (AfterSendingMailing != null)
            {
                AfterSendingMailing(mailing, e);
            }
        }
        #endregion
    }
}
