namespace Adapting.Core.Web.Extensions.Inputs
{
    using System.Reflection;
    using System.Web.Mvc;

    internal interface IInputRenderer
    {
        string Render(HtmlHelper helper, PropertyInfo info);
    }
}