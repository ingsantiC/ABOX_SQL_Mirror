namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Common.Interfaces;
    using Common.Util;
    using Core.Metadata;
    using Domain;
    using System.Linq;

    public class CaseFolderTypeFilter : IViewFilter<CaseFolderType>
    {
        public string FilterString { get; set; }
        public string Code { get; set; }

        public int PageSize { get; set; }

        public IList<EntityTypeBase> SelectedParentsCaseFolderTypes { get; set; }
        public bool CanEdit { get; set; }
        public EntityTypeBase Parent { get; set; }

        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(FilterString) && string.IsNullOrEmpty(Code) &&
                         Parent == null);
            }
        }

        public bool ShowFullFilter
        {
            get
            {
                return false;
            }
        }

        public void Validate()
        {
        }

        public IEnumerable<CaseFolderType> Apply(IEnumerable<CaseFolderType> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Name.SingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(Code))
            {
                collection = collection.Where(x => x.Code.RemoveAccentsAndLowercase().Contains(Code.RemoveAccentsAndLowercase()));
            }

            if (Parent != null)
            {
                collection = collection.Where(x => x.Parent == Parent);
            }

            return collection;
        }
    }
}
