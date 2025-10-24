namespace Adapting.Network.Helpers
{    
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Extensions;    
    using Microsoft.Web.Mvc;
    using Microsoft.Web.Mvc.Html;

    public static class LoginExtensions
    {
        public static MvcHtmlString LoginBox(this HtmlHelper helper, UrlHelper urlHelper)
        {
            return LoginBox(helper, urlHelper, false, string.Empty, string.Empty);
        }

        public static MvcHtmlString LoginBox(this HtmlHelper helper, UrlHelper urlHelper, bool isLoginPage)
        {
            return LoginBox(helper, urlHelper, isLoginPage, string.Empty, string.Empty);
        }

        /// <summary>
        /// Pinta el cajetín de login
        /// </summary>
        /// <param name="isLoginPage">Indica si se pinta en cajetín en la página principal de login, o es un cajetín que se pinta dentro de alguna página</param>        
        /// <param name="divIdName">Identificador de la capa que engloga el cajetín. Por defecto "LoginBox"</param>
        /// <param name="divClassName">Nombre del estilo de la capa que engloga el cajetín</param>
        public static MvcHtmlString LoginBox(this HtmlHelper helper, UrlHelper urlHelper, bool isLoginPage, string divIdName, string divClassName)
        {
            var sb = new StringBuilder();

            if (string.IsNullOrEmpty(divIdName) && !isLoginPage)
            {
                divIdName = "LoginBox";
            }

            sb.AppendFormat("<div id=\"{0}\" class=\"{1}\">", divIdName, divClassName);            
            
            var action = urlHelper.Action("Index", "Login", new {area = string.Empty});

            sb.AppendFormat("<form id=\"loginForm\" name=\"loginForm\" action=\"{0}\" method=\"post\">", action);

            // Agregar el token Anti-CSRF
            sb.AppendFormat("{0}", helper.AntiForgeryToken().ToHtmlString());

            //var returnUrl = isLoginPage ? HttpContext.Current.Request.Params["ReturnUrl"] : HttpContext.Current.Request.Url.PathAndQuery;

            //if (!string.IsNullOrEmpty(returnUrl))
            //{
            //    returnUrl = returnUrl.Replace("\"", "");
            //    var returnUrlHidden = helper.Hidden("ReturnUrl", returnUrl);

            //    sb.AppendFormat(returnUrlHidden.ToHtmlString());
            //}

            sb.AppendFormat("<table><tr><th colspan=\"2\">{0}</th></tr>", helper.Resource("Core, AddLogin"));

            sb.AppendFormat("<tr><td><label for=\"username\">{0}</label></td><td>{1}{2}</td></tr>", helper.Resource("Core, User"), HttpUtility.HtmlEncode(helper.TextBox("UserName").ToString()), helper.ValidationMessage("UserName"));
            
            sb.AppendFormat("<tr><td><label for=\"password\">{0}</label></td><td>{1}{2}</td></tr>", helper.Resource("Core, Password"), helper.Password("password"), helper.ValidationMessage("password"));
        
            sb.AppendFormat("<tr><td></td><td><label for=\"rememberMe\">{0} {1}</label></td></tr>", helper.CheckBox("rememberMe"), helper.Resource("Core, RememberMe"));

            sb.AppendFormat("<tr><td colspan=\"2\" class=\"td-login-button\">{0}</td></tr></table>", helper.SubmitButton("submit", helper.Resource("Core, SignIn")));

            var urlReminder = urlHelper.Action("Reminder", "Login", new {area = string.Empty});
            var urlBasicChecks = urlHelper.Action("CheckBasicUser", "Configuration", new {area = "Network"});

            var reminderLink = string.Format("<a href=\"{0}\">{1}</a>", urlReminder, helper.Resource("Core, PasswordReminderQuestion"));

            reminderLink += string.Format(" | <a href=\"{0}\" style=\"margin-right: 70px;\">{1}</a>", urlBasicChecks, helper.Resource("Core, CheckBasicUser"));

            sb.AppendFormat("<br /><table><tr><td colspan=\"2\" class=\"td-login-button\">{0}</td></tr></table>", reminderLink);

            sb.Append("</form>");
            
            sb.AppendFormat("</div>");
            

            return MvcHtmlString.Create(HttpUtility.HtmlDecode(sb.ToString()));
        }
    }
}
