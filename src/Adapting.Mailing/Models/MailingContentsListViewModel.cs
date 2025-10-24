namespace Adapting.Mailing.Models
{
    using System;
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;
    using Core.Web.Util;
    using Mailing.Domain;


    public class MailingContentsListViewModel :BaseViewModel
    {
        public Guid Id { get; set; }
        public IList<StaticContent> Contents { get; set; }
        public Mailing Item { get; set; }

        public IList<ContentPresentation> NoneAreaContents { get; set; }
        public IDictionary<MailingArea, IList<ContentPresentation>> GroupedContents { get; set; }
        public IList<ContentPresentation> ContentsPresentation { get; set; }

        public IList<MailingContentRelation> ContentRelations { get; set; }
        public MailingFormStep FormStep { get; set; }
        public bool Preview { get; set; }
    }
}
