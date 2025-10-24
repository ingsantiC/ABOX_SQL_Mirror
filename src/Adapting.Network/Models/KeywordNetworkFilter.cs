using Adapting.Common.Util;

namespace Adapting.Network.Models
{
    using Common.Interfaces;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using Core.Contents;

    public class KeywordNetworkFilter : IViewFilter<KeywordNetwork>
    {
        public string FilterString { get; set; }
        
        public string Definition { get; set; }

        public string EntityTypeFilter { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<KeywordNetwork> Apply(IEnumerable<KeywordNetwork> collection)
        {            
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection =
                    collection.Where(
                        x => x.Word.ToString(Thread.CurrentThread.CurrentCulture.Name).ToLower().Contains(FilterString.ToLower()));
            }

            if (!string.IsNullOrEmpty(Definition))
            {
                collection =
                    collection.Where(
                        x => x.Definition.ToString(Thread.CurrentThread.CurrentCulture.Name).ToLower().Contains(Definition.ToLower()));
            }

            if (!string.IsNullOrEmpty(EntityTypeFilter))
            {
                collection =
                    collection.Where(
                        x => x.EntityTypeFilter != null && x.EntityTypeFilter.RemoveAccentsAndLowercase().Contains(EntityTypeFilter.RemoveAccentsAndLowercase()));
            }

            return collection;
        }

        public bool IsActive
        {
            get
            {
                return !string.IsNullOrEmpty(FilterString) ||
                       !string.IsNullOrEmpty(Definition) ||
                !string.IsNullOrEmpty(EntityTypeFilter);

            }
        }
    }
}
