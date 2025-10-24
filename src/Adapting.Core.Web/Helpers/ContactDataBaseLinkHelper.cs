namespace Adapting.Core.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Web.Mvc;
    using Adapting.Common;
    using Adapting.Core.Web.Extensions;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Criterion;

    public static class ContactDataBaseLinkHelper  
    {
        public static MvcHtmlString TextBox(string name, string value, string size, string defaultValue)
        {
            return TextBoxNotEditable(name, value, size, defaultValue, false);
        }
        public static MvcHtmlString TextBoxNotEditable(string name, string value, string size, string defaultValue, bool notEditable)
        {
            var val = string.Empty;

            if(string.IsNullOrEmpty(value))
            {
                val = defaultValue;
            }
            else
            {
                val = value;
            }

            return MvcHtmlString.Create(string.Format("<input id=\"{0}\" name=\"{0}\" type=\"text\" value=\"{1}\" size=\"{2}\" {3}>", name, val, size, notEditable ? "readonly" : ""));
        }    
      
        
    }
}
