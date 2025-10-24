namespace Adapting.Network.Models.TempData
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.TempData;

    public class TempDataFilter : IViewFilter<TempData>
    {

        public string FilterString { get; set; }
        public string FilterStringUserName { get; set; }

        public void Validate()
        {
           
        }

        public IEnumerable<TempData> Apply(IEnumerable<TempData> collection)
        {
            if (!string.IsNullOrEmpty(FilterString) && !string.IsNullOrEmpty(FilterStringUserName))
            {
                collection = collection.Where(x => x.Code.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()) && x.Username.RemoveAccentsAndLowercase().Contains(FilterStringUserName.RemoveAccentsAndLowercase()));
                return collection;
            }
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Code.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
                return collection;
            }
            if (!string.IsNullOrEmpty(FilterStringUserName))
            {
                collection = collection.Where(x => x.Username.RemoveAccentsAndLowercase().Contains(FilterStringUserName.RemoveAccentsAndLowercase()));
                return collection;
            }

            return collection;
        }

        public bool IsActive { get { return !string.IsNullOrEmpty(FilterString) || !string.IsNullOrEmpty(FilterStringUserName); } }
        public int PageSize { get; set; }
    }
}
