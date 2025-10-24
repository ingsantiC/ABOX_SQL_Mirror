namespace Adapting.Network.Web.Models.Portal
{
    using Adapting.Core.Application;
    using Adapting.Core.Web.Models;
    using NHibernate;
    using Adapting.Network.Web.Models.Portal;

    public class AccessLogViewModel : NhListViewModel<AccessLog>
    {
        public bool GetFilterStarDateAndFilterActive(AccessLogViewModel model)
        {
            if (!model.Filter.IsActive) return true;
            if (model.Filter is AccessLogFilter accessLogFilter && !accessLogFilter.StartDate.HasValue)
                return true;

            return false;
        }
    }
}
