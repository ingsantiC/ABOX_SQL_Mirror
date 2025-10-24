namespace Adapting.Core.Web.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Contents;

    public class RenderViewModel : BaseViewModel
    {
        public MvcHtmlString Body { get; set; }
        public StaticContent RenderedItem { get; set; }
        public IList<StaticContent> RelatedPages { get; set; }
        public string RenderType { get; set; }

        /// <summary>
        /// Gets the id.
        /// </summary>
        /// <value>The id of the persistent object.</value>
        public Guid Id { get; set; }

        public string Code { get; set; }
    }
}
