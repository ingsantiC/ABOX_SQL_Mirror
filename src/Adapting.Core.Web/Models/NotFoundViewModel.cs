namespace Adapting.Core.Web.Models
{
    using Core.Contents;

    public class NotFoundViewModel : BaseViewModel
    {
        public string RequestedUrl { get; set; }
        public string ReferrerUrl { get; set; }
        public File ErrorImage { get; set; }

        public string Host { get; set; }
        public int Code { get; set; }
        public string TypeError { get; set; }
        public string Error { get; set; }
        public string IdElmah { get; set; }

    }
}
