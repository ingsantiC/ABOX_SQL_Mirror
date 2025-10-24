namespace Adapting.Core.Web.Util
{
    using System.Web.Mvc;
    using Core.Contents;

    public class ContentPresentation
    {
        public ContentRelation ContentRelation { get; set; }

        public MvcHtmlString PresentationString { get; set; }
    }
}
