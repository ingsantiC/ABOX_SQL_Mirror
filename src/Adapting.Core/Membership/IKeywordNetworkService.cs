namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Core.Contents;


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