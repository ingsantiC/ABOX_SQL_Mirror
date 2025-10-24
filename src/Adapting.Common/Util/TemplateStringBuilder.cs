using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Adapting.Common.Util
{
    /// <summary>
    /// Look for condition and value in the code.
    /// </summary>
    public class TemplateStringBuilder
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="code"></param>
        public TemplateStringBuilder(string code)
        {
            if (!string.IsNullOrEmpty(code))
            {
                var props = code.Split('$');

                if (props.Length == 2)
                {                    
                    var nameAndValue = props[1].Split('(');

                    if (nameAndValue.Length == 2)
                    {
                        var propertyName = nameAndValue[0].Trim();
                        var value = nameAndValue[1].Trim(')');
                        PropertyInfo propertyCondition = this.GetType().GetProperty("Condition");
                        PropertyInfo propertyValue = this.GetType().GetProperty("Value");
                        PropertyInfo propertyCode = this.GetType().GetProperty("Code");

                        if (propertyCondition != null)
                        {
                            propertyCondition.SetValue(this, propertyName, null);
                            propertyValue.SetValue(this, value, null);
                            propertyCode.SetValue(this, props[0], null);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Property code
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// Property condition (NoEqual,Equal)
        /// </summary>
        public string Condition { get; set; }
        /// <summary>
        /// Property value
        /// </summary>
        public string Value { get; set; }
    }
}
