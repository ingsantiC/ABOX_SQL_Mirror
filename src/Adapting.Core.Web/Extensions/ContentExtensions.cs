using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;

namespace Adapting.Core.Web.Extensions
{
    using Core.Workflow;
    using Core.Contents;
    using Models;

    public static class ContentExtensions
    {
        public static RelatedAction GetWorkflowRelatedAction(this TransitionInfo transitionInfo, StaticContent item, string entityName, string controller, string action, string linkParameters)
        {
            if (transitionInfo.GuardFails)
            {
                return new RelatedAction
                {
                    ActionName = transitionInfo.GetTransitionName(),
                    EntityName = entityName,
                    Controller = controller,
                    Action = action,
                    Parameters = string.Format("?transition={0}{1}", transitionInfo.TransitionName, linkParameters),
                    LinkAttributes = string.Empty,
                    IconName = transitionInfo.TransitionName,
                    IconPath = transitionInfo.IconPath,
                    CssClass = "deshabilitada"
                };
            }


            return new RelatedAction
            {
                ActionName = transitionInfo.GetTransitionName(),
                EntityName = entityName,
                Controller = controller,
                Action = "Confirmation",
                Parameters = string.Format("?itemId={0}&transition={1}&nextState={2}", item.Id, transitionInfo.TransitionName, transitionInfo.FinalStateName),
                LinkAttributes = string.Empty,
                IconName = transitionInfo.TransitionName,
                IconPath = transitionInfo.IconPath
            };
        }

        public static MvcHtmlString NumberBox(this HtmlHelper helper, string labelName, int value, string errorMessage, string onErrorFunction)
        {

            var localLabelName = (!string.IsNullOrEmpty(labelName)) ? labelName : "number_box_default";

            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            var scripts = helper.AddScript(new[]{ urlhelper.Content("~/Content/Javascript/adapting.extensions.numberbox.js"), 
                urlhelper.Content("~/Content/Javascript/jquery.qtip-1.0.0-rc3.min.js")});

            var result = "<script type=\"text/javascript\">" +
                        "$(document).ready(function () {" +
                            "var numberbox=adapting.extensions.numberbox;" +
                            "numberbox.initialAction = function(){ " + onErrorFunction + "};" +
                            "numberbox.onPageReady('" + localLabelName + "');" +
                        "});" +
                    "</script>";
            result += "<span class=\"numberBoxZone\">" + helper.TextBox(localLabelName, value, new { size = 8 });

            result += "<span class=\"field-validation-error\" id=\"" + localLabelName + "_error\">" + errorMessage + "</span></span>";

            return MvcHtmlString.Create(scripts + result);
        }

        public static MvcHtmlString NumberBox(this HtmlHelper helper, string labelName, int value)
        {
            return NumberBox(helper, labelName, value, helper.Resource("Core, NumberBoxValidateMessage"), string.Empty);
        }

        public static MvcHtmlString NumberBox(this HtmlHelper helper, string labelName, int value, string onErrorFunction)
        {
            return NumberBox(helper, labelName, value, helper.Resource("Core, NumberBoxValidateMessage"), onErrorFunction);
        }
    }
}
