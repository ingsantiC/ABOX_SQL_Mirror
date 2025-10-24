namespace Adapting.AboxReport.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Core.Metadata;

    public class MetadataFilter : IViewFilter<Field>
    {
        public string SchemaId { get; set; }

        #region IViewFilter<Field> Members

        public void Validate()
        {
        }

        public IEnumerable<Field> Apply(IEnumerable<Field> collection)
        {
            if (!string.IsNullOrEmpty(SchemaId))
            {
                collection = collection.Where(x => x.Schema.Id == int.Parse(SchemaId));
                return collection;
            }

            return new List<Field>();
        }

        public bool IsActive
        {
            get { return true; }
        }

        public int PageSize { get; set; }

        #endregion
    }
}