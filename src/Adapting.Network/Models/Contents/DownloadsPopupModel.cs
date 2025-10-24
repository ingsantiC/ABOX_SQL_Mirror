namespace Adapting.Network.Models.Contents
{
    using Core.Contents;
    using Core.Web.Models;
    using Dialogs;

    public class DownloadsPopupModel : DialogViewModel<DownloadFile>
    {
        public bool Downloads { get; set; }

        public bool Banner { get; set; }

        public string BaseUrl { get; set; }
    }
}
