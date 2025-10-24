namespace Adapting.Core.Forms
{
    using Common.Interfaces;
    using System.Collections.Generic;
    using System.Linq;

    public class FormFilter : IViewFilter<Form>
    {
        public string FilterString { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<Form> Apply(IEnumerable<Form> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Name.SingleString.ToLower().Contains(FilterString.ToLower()));
            }
            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString)); }
        }
    }
}
