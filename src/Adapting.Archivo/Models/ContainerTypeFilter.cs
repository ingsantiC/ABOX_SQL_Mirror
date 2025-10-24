/** 
 * @Author Karen Gómez
 */
namespace Adapting.Archivo.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Util;
    using Adapting.Archivo.Domain;
    public class ContainerTypeFilter: IViewFilter<ContainerType>
    {
        public string FilterString { get; set; }
        public int PageSize { get; set; }
        public string Author { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public void Validate()
        {
        }

        public IEnumerable<ContainerType> Apply(IEnumerable<ContainerType> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Name.ToString(Thread.CurrentThread.CurrentCulture.Name).RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }
            if (!string.IsNullOrEmpty(Code))
            {
                collection = collection.Where(x => x.Code.
               RemoveAccentsAndLowercase().Contains(Code.RemoveAccentsAndLowercase()));
            }
            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString)); }
        }
       
    }
}
