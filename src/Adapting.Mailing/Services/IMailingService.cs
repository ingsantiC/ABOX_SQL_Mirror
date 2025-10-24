namespace Adapting.Mailing.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Common.Messaging;
    using Core.Contents;
    using Domain;
    using Helpers;


    public interface IMailingService : IService
    {
        Mailing SaveMailing(Mailing mailing);
        Mailing GetMailing(Guid id);
        Mailing GetMailing(string code);
        Mailing SetMailingAsSent(Mailing mailing, IList<ISingleAddress> sentAddreses,IList<ISingleAddress>notSentAddreses, string sentMessage);
        Mailing RestartMailing(Mailing mailing);
        void DeleteMailing(Mailing mailing);

        string GenerateMailingCode();
        bool IsMailingCodeEditable();

        IQueryable<Mailing> FindAllMailings();
        IQueryable<Mailing> FindAllVisibleMailings();
        IQueryable<Mailing> FindMailingsBySendDate(DateTime date);

        MailList SaveMailList(MailList mailList);
        MailList GetMailList(Guid id);
        IQueryable<MailList> FindAllMailLists();

        IMessageData CreateMessage(Controller controller, Mailing mailing, string cancelUrl, string mailingLink, string baseUrl, IPrincipal user);
        IMultipleAddress GetAddresses(MailList mailList);
        IList<SentMailInfo> GetAddressesFromSendedMailing(Mailing mailing);
        Mailing GetRootMailing();
        Mailing CreateAndSaveMailingCopy(Mailing mailing);

        Mailing AddRelatedContents(Mailing mailing, IList<StaticContent> contents);

        Mailing RemoveRelatedContents(Mailing mailing, IList<StaticContent> contents);

        Mailing UpdateRelatedContents(Mailing mailing, IList<MailingContentRelation> contentRelations);

        IList<MailingContentRelation> FindAllMailingContentRelation(StaticContent content);
        void DeleteMailingContentRelation(MailingContentRelation relation);

    }
}
