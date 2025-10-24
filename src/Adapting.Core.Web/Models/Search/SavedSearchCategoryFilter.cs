using Adapting.Core.Search;

namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Tasks;

    public class SavedSearchCategoryFilter : IViewFilter<SavedSearchCategory>
    {
        public string FilterString { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<SavedSearchCategory> Apply(IEnumerable<SavedSearchCategory> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection =
                    collection.Where(
                        x => x.Name.SingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            return collection;
        }

        public bool IsActive
        {
            get { return !string.IsNullOrEmpty(FilterString); }
        }

        public int PageSize { get; set; }
    }
}