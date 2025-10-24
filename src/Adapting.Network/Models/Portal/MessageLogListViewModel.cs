namespace Adapting.Network.Models.Portal
{
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Network.Web.Models.Portal;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using System;

    public class MessageLogListViewModel : NhListViewModel<MessageLog>
    {

        public string Title { get; set; }
        public bool showResults { get; set; }

        public string GetCodeMessageLog(Guid idContent)
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var content = contentService.GetContent(idContent);
            if (content == null) return "NA";
            return content?.Code;
        }

        public bool GetFilterStarDateAndFilterActive(MessageLogListViewModel model)
        {
            if (!model.Filter.IsActive) return true;
            if (model.Filter is MessageLogFilter messageLogFilter && !messageLogFilter.StartDate.HasValue)
                return true;

            return false;
        }
    }

    
}
