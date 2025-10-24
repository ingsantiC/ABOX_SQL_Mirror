namespace Adapting.Archivo.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using Adapting.Archivo.Domain;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Util;
       
    public class ServiceTypeFilter : IViewFilter<ServiceType>
    {
        public string FilterString { get; set; }
        public int PageSize { get; set; }
        public string Author { get; set; }
        public string Code { get; set; }

        public void Validate()
        {
        }

        public IEnumerable<ServiceType> Apply(IEnumerable<ServiceType> collection)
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
