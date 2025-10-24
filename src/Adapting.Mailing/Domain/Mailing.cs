namespace Adapting.Mailing.Domain
{
    using System;
    using System.Collections.Generic;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Template;
    using Core.Web.Settings;
    using NHibernate.Validator.Constraints;
    using System.Linq;

    public class Mailing : StaticContent, ICloneable, IHasRelatedContents, IAuditable
    {
        public static string RootCode = "rootMailing";
        private string subject;

        public Mailing()
        {
            this.ContentRelations = new List<MailingContentRelation>();
        }

        [NotNullNotEmpty]
        public virtual string Subject { get { return subject; } set
        {
            this.subject = value;
            this.Name = this.subject.Length > 255 ? this.subject.Substring(0, 255) : this.subject;
        }
        }

        [NotNullNotEmpty]
        public virtual string Body { get; set; }

        public virtual string BodyBackup { get; set; }

        public virtual File AttachFile { get; set; }

        public virtual DateTime? SendDate { get; set; }

        public virtual MailList MailList { get; set; }

        public virtual bool IsSended { get; set; }

        public virtual string SendAddresses { get; set; }

        public virtual string NotSentAddresses { get; set; }

        public virtual Template Template { get; set; }

        public virtual string SentHtml { get; set; }

        public virtual bool Errors { get; set; }

        [NotNullNotEmpty]
        public virtual string SenderName { get; set; }

        [NotNullNotEmpty]
        public virtual string SenderEmail { get; set; }

        public virtual IList<MailingContentRelation> ContentRelations { get; set; }


        public override string Reference
        {
            get { return Name; }
        }

        public virtual IList<StaticContent> RelatedContents
        {
            get
            {
                return (from cr in this.ContentRelations select cr.Target).ToList();

            }
        }

        public virtual void SetMailList(MailList mailList)
        {
            this.MailList = mailList;
            mailList.Mailing = this;
        }

        public virtual void SetAttachFile(File file)
        {
            this.AttachFile = file;

            this.AddChildren(file);
        }

        public virtual void ClearAttachFile()
        {
            this.RemoveChildren(this.AttachFile);
            this.AttachFile = null;
        }

        public virtual void AddRelatedContent(MailingContentRelation contentRelation)
        {
            if (this.ContentRelations == null)
            {
                this.ContentRelations = new List<MailingContentRelation>();
            }


            var hasRelation = this.ContentRelations.Where(x => x.Target == contentRelation.Source).Any();

            if (!hasRelation)
            {
                contentRelation.Source = this;
                this.ContentRelations.Add(contentRelation);
                
            }
        }

        public virtual void RemoveRelatedContent(StaticContent content)
        {
            if (this.RelatedContents != null)
            {

                var hasContentRelation = this.ContentRelations.Where(x => x.Target == content).Any();

                if (hasContentRelation)
                {
                    var contentRelation = this.ContentRelations.Where(x => x.Target == content).FirstOrDefault();

                    this.ContentRelations.Remove(contentRelation);
                }
            }
        }

        public virtual object Clone()
        {
            var mailingClone = new Mailing
            {
                Id = Guid.Empty,
                Name = string.Format("{0} (copia)", this.Name),                
                Code = this.Code,
                Subject = this.Subject,
                Body = this.Body,
                AttachFile = this.AttachFile,
                Template = this.Template,
                SenderEmail = this.SenderEmail,
                SenderName = this.SenderName
            };

            if (string.IsNullOrEmpty(mailingClone.SenderEmail))
            {
                mailingClone.SenderName = GlobalSettings.Current.Client;
            }

            if (string.IsNullOrEmpty(mailingClone.SenderEmail))
            {
                mailingClone.SenderEmail = MailSettings.Current.MailingMail;
            }

            if (Parent != null)
            {
                this.Parent.AddChildren(mailingClone);
            }

            return mailingClone;
        }

        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>
        public virtual string Reason
        {
            get; set;
        }
    }
}
