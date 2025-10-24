namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Core.Web.Models;
    using Common.Interfaces;
    using Common.Messaging;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Contents;
    using Core.Workflow;
    using NHibernate;
    using Core.Application;

    public interface IKeywordNetworkService : IService
    {

        KeywordNetwork GetKeyword(Guid id);
        KeywordNetwork GetKeyword(string code);
        KeywordNetwork SaveKeyword(KeywordNetwork keyword);
        KeywordNetwork UpdateKeyword(KeywordNetwork keyword);
        bool DeleteKeyword(KeywordNetwork keyword);
        bool DeleteKeyword(Guid id);
        IList<KeywordNetwork> FindAllKeywords();
        IQueryable<KeywordNetwork> FindAllKeywordsQueryable();



    }
}