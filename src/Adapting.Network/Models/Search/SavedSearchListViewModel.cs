namespace Adapting.Network.Models.Search
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Search;
    using Core.Web.Models;

    public class SavedSearchListViewModel : ListViewModel<SavedSearch>
    {
        public bool CanCreateSavedSearch { get; set; }

        public IList<KeyValuePair<string, ValueProviderResult>> GetSearchValueProvider(SavedSearch entry)
        {

            var list = new List<KeyValuePair<string, ValueProviderResult>>();

            if (entry != null && !string.IsNullOrEmpty(entry.SearchUrl))
            {

                var completeUrl = string.Format("module={0}&entity={1}&operator={2}&{3}", entry.ModuleName, entry.EntityName, entry.Operator, entry.SearchUrl);

                var qs = System.Web.HttpUtility.ParseQueryString(completeUrl);

                foreach (string q in qs.Keys)
                {
                    list.Add(new KeyValuePair<string, ValueProviderResult>(q, new ValueProviderResult(qs.Get(q), qs.Get(q), CultureInfo.InvariantCulture)));
                }
            }

            return list;

        }

        public RouteValueDictionary CriteriaTableRouteValues(SavedSearch entry)
        {

            var routeDictionary = new RouteValueDictionary();

            foreach (var pair in this.GetSearchValueProvider(entry))
            {
                if (pair.Value != null)
                {
                    routeDictionary.Add(pair.Key, pair.Value.AttemptedValue);
                }
            }

            return routeDictionary;

        }
    }
}
