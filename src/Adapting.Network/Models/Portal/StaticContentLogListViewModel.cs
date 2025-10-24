namespace Adapting.Network.Models.Portal
{
    using System.Web.Mvc;
    using Adapting.Network.Web.Models.Portal;
    using Core.Application;
    using Core.Web.Models;

    public class StaticContentLogListViewModel : NhListViewModel<StaticContentLog>
    {
        public string Entity { get; set; }

        public SelectList Entities { get; set; }


        public bool GetFilterStarDateAndFilterActive(StaticContentLogListViewModel model)
        {
            if (!model.Filter.IsActive) return true;
            if (model.Filter is StaticContentLogFilter staticContentLogFilter && !staticContentLogFilter.StartDate.HasValue)
                return true;

            return false;
        }
    }
}
