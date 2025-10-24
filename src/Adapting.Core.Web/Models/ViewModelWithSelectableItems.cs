namespace Adapting.Core.Web.Models
{
    using Common.Interfaces;
    using System.Collections.Generic;

    public interface IViewModelWithSelectableItems<T>
    {
        string SelectedIds { get; set; }
        IList<T> Selected { get; set; }
        ListInfo ListInfo { get; set; }
        IViewFilter<T> Filter { get; set; }
        IEnumerable<T> All { get; set; }
    }
}
