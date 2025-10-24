namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Adapting.Common.Interfaces;
    using Adapting.Core.Contents;

    public class DocumentRelationFilter : IViewFilter<ContentRelation>
    {
        public int PageSize { get; set; }

        public void Validate()
        {            
        }

        public IEnumerable<ContentRelation> Apply(IEnumerable<ContentRelation> collection)
        {
            return collection;
        }

        public bool IsActive
        {
            get { return false; }
        }
    }
}
