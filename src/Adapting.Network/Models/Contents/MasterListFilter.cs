namespace Adapting.Network.Models.Contents
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Metadata;

    public class MasterListFilter : IViewFilter<MasterList>
    {
        public string FilterString { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<MasterList> Apply(IEnumerable<MasterList> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection =
                    collection.Where(
                        x => x.Name.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()) || x.Code.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            return collection;
        }

        public bool IsActive
        {
            get { return !string.IsNullOrEmpty(FilterString); }
        }
    }
}
