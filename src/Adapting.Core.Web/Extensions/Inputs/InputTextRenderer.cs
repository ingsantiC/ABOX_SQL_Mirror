namespace Adapting.Core.Web.Extensions.Inputs
{
    using System.Collections.Generic;
    using System.Reflection;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;

    internal class InputTextRenderer : IInputRenderer
    {
        private const int DefaultLength = 150;

        public string Render(HtmlHelper helper, PropertyInfo info)
        {
            var htmlAttributes = new Dictionary<string, object>();

            var lengthAttributes = info.GetCustomAttributes(typeof(NHibernate.Validator.Constraints.LengthAttribute), false);

            if (lengthAttributes.Length > 0)
            {
                var attr = (NHibernate.Validator.Constraints.LengthAttribute) lengthAttributes[0];

                if (attr.Max > 0)
                {
                    htmlAttributes.Add("length", attr.Max * 2);
                }
            }

            return helper.TextBox(info.Name, string.Empty, htmlAttributes).ToString();
        }
    }
}