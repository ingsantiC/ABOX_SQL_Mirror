using System.Web.Mvc;

namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using Common.Interfaces;

    public  class SearchBoxViewModel
    {
        public IModule Module { get; set; }
        public Type Entity { get; set; }
        public IDictionary<string, string> KnownEntities { get; set; }
        public string Query { get; set; }
        public string AvailableEntities { get; set; }
        public IEnumerable<KeyValuePair<string, string>> ModuleEntities { get; set; }
        public string DefaultSearch { get; set; }

        public bool UserSearchBox { get; set; }

    }
}
