namespace Adapting.Network.Models.Contents
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Metadata;


    public class SchemaFilter: IViewFilter<Schema>
    {
        public int PageSize { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<Schema> Apply(IEnumerable<Schema> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = from u in collection
                             where u.Name.SingleString.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase())
                             select u;
            }

            if (this.EntityType != null)
            {
                collection = from u in collection where u.Types.Contains(this.EntityType) select u;
            }

            return collection;
        }

        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(FilterString) &&
                         this.EntityType == null );
            }
        }

        public bool ShowFullFilter
        {
            get
            {
                return false;
            }
        }

        public string FilterString { get; set; }

        public EntityTypeBase EntityType { get; set; }

        public string EntityName { get; set; }

        public bool SortableList { get; set; }

    }
}
