namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Util;
    using Adapting.Document.Domain;

    public class FolderTypeFilter : IViewFilter<FolderType>
    {
        public string FilterString { get; set; }
        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<FolderType> Apply(IEnumerable<FolderType> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Name.ToString(Thread.CurrentThread.CurrentCulture.Name).RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString)); }
        }
    }
}
