using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Adapting.Document.Helpers
{
    using Adapting.Document.Domain;

    public static class TrdExtensions
    {
        public static MvcHtmlString XmlTRDEntityTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, string controller, string action, int maxLevel, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, IList<Trd> selectedLocations, bool showCode = false)
        {
            return new XmlTRDEntityTreeRenderer(htmlHelper, rootLocations, locationRenderer, selectedLocations, maxLevel, showCode).Render(browserName, liClass, ulClass, controller, action, htmlHelper, false);
        }
    }
}
