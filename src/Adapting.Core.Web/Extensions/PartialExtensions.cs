using System.IO;
using System.Text;
using System.Web.UI;

namespace Adapting.Core.Web.Extensions
{
    using System.Web.Mvc;
    using System.Web.Mvc.Html;

    public static class PartialExtensions
    {
        public static void RenderPartial(this HtmlHelper helper, string area, string partialViewName, object model)
        {
            helper.RenderPartial(partialViewName, model, new ViewDataDictionary {{"area", area}});
        }

        public static void RenderExitingPartial(this HtmlHelper helper, string area, string  partialViewName, object model)
        {
            foreach(var e in ViewEngines.Engines)
            {
                var result = e.FindPartialView(helper.ViewContext.Controller.ControllerContext, partialViewName, false);
                if (result.View != null)
                {
                    helper.RenderPartial(partialViewName, model, new ViewDataDictionary { { "area", area } });
                    break;
                }
            }
        }

        public static string RenderPartialToString(this HtmlHelper helper, string area, string  partialViewName, object model)
        {
            
            foreach (var e in ViewEngines.Engines)
            {
                var result = e.FindPartialView(helper.ViewContext.Controller.ControllerContext, partialViewName, false);
                if (result.View != null)
                {
                    using (var sw = new StringWriter())
                    {
                        result.View.Render(helper.ViewContext, sw);
                        return helper.ViewContext.Writer.ToString();
                    }
                }
            }
            return string.Empty;
        }
    }
}
