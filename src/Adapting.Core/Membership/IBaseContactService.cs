namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;    
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Portal;

    using Common.Interfaces;
    using Contents;    

    public interface IBaseContactService : IService
    {     
        BaseContact GetBaseContact(Guid id);

        BaseContact GetBaseContact(string code);
        void DeleteBaseContact(BaseContact baseContact);
        IQueryable<BaseContact> FindAllBaseContacts();

        IQueryable<BaseContact> FindAllBaseContactsFiltered(string filter);

        IQueryable<BaseContact> FindAllBaseContactsFilteredForCode(string filter);

        MvcHtmlString GetMetadataView(BaseContact baseContact, HtmlHelper helper);

        string GetMetadataString(BaseContact baseContact, HtmlHelper helper);
        BaseContact SaveOrUpdateContact(BaseContact baseContact, Dictionary<string, string> o);

    }
}