using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Network.Utils
{
    class ExternalReportStringBuilder
    {
        public ExternalReportStringBuilder(string valueString) 
        {
            if (!string.IsNullOrEmpty(valueString))
            {
                var props = valueString.Split('|');

                foreach (var item in props)
                {
                    if (item.Split('=')?.Length == 2)
                    {
                        var propertyInfo = this.GetType().GetProperty(item.Split('=')[0].Trim());

                        if (propertyInfo != null)
                        {
                            var val = item.Split('=')[1].Trim();

                            propertyInfo.SetValue(this, val, null);
                        }
                    }
                }
            }
        }
        public string NAME { get; set; }
        public string URL_ID { get; set; }
        public string ALT { get; set; }
    }
}
