namespace Adapting.Network.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Membership;
    using Core.Search;
    using Core.Web.Models;
    using Core.Web.Extensions;
    using Services;
    using Microsoft.Practices.ServiceLocation;

    public class SavedSearchFormViewModel : FormViewModel<SavedSearch, Guid>
    {
        public IList<SavedSearchCategory> Categories { get; set; }

        public IDictionary<string, string> Operators { get; set; }

        public string ReportId { get; set; }

        public bool IsSuperUser { get; set; }

        public string CompleteUrl
        {
            get
            {
                return string.Format("actualModule={0}&entity={1}&operator={2}&{3}", this.Item.ModuleName, this.Item.EntityName, this.Item.Operator, this.Item.SearchUrl);
            }
        }

        /// <summary>
        /// Indica si se ocultan campos de la vista de busqueda avanzada
        /// </summary>
        public bool SimpleMode { get; set; }

        public SearchFormViewModel SearchModel { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty || (!string.IsNullOrEmpty(this.ReportId) && this.Item != null && (this.Item.Code == null || !this.Item.Code.StartsWith(this.Item.GetInitalTempSec())));
        }

        public override void UpdateItem(SavedSearch item)
        {
            item.Name = this.Item.Name;
            item.Code = this.Item.Code;
            item.ModuleName = this.Item.ModuleName;
            item.EntityName = this.Item.EntityName;
            item.SearchUrl = this.Item.SearchUrl;
            item.Operator = this.Item.Operator;

            item.EditRoles = this.Item.EditRoles;
            item.ViewRoles = this.Item.ViewRoles;

            item.EditUsers = this.Item.EditUsers;
            item.ViewUsers = this.Item.ViewUsers;

            item.EditOrganizations = this.Item.EditOrganizations;
            item.ViewOrganizations = this.Item.ViewOrganizations;

            item.SavedSearchCategory = Item.SavedSearchCategory;

            if (this.IsNew())
            {
                item.User = this.Item.User;
            }
        }

        public IList<KeyValuePair<string, ValueProviderResult>> GetSearchValueProvider
        {
            get
            {
                var list = new List<KeyValuePair<string, ValueProviderResult>>();

                if (this.Item != null && !string.IsNullOrEmpty(this.CompleteUrl))
                {

                    var qs = System.Web.HttpUtility.ParseQueryString(this.CompleteUrl);

                    foreach (string q in qs.Keys)
                    {
                        list.Add(new KeyValuePair<string, ValueProviderResult>(q, new ValueProviderResult(qs.Get(q), qs.Get(q), CultureInfo.InvariantCulture)));
                    }
                }

                return list;
            }
        }

        public RouteValueDictionary CriteriaTableRouteValues
        {
            get
            {
                var routeDictionary = new RouteValueDictionary();

                foreach (var pair in this.GetSearchValueProvider)
                {
                    if (pair.Key!=null && pair.Value!=null)
                    {
                        routeDictionary.Add(pair.Key, pair.Value.AttemptedValue);
                    }
                }

                return routeDictionary;
            }

        }

        public override void Validate(Controller controller)
        {
            var searchService = ServiceLocator.Current.GetInstance<ISearchService>();

            var search = searchService.GetSavedSearch(this.Item.Code);
            if (search != null && (this.Id == Guid.Empty || !search.Id.Equals(Id)))
            {
                controller.ModelState.AddModelError("code", controller.S("InvalidCode", "Core"));
            }

            if (string.IsNullOrEmpty(Item.Name))
            {
                controller.ModelState.AddModelError("name", controller.S("Name", "Core"));
            }

            if (string.IsNullOrEmpty(Item.Code))
            {
                controller.ModelState.AddModelError("code", controller.S("Code", "Core"));
            }
        }

    }
}
