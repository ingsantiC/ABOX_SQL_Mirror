namespace Adapting.Core.Web.Search
{
    using System;
    using Common.Interfaces;
    using Models;

    public interface ICriteriaProvider: IProvider
    {
        ICriteriaModel GetCriteria(Type criteriaType, string  name);
    }
}
