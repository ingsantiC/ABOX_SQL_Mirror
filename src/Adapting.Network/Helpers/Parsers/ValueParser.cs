namespace Adapting.Network.Helpers.Parsers
{
    using System.Globalization;
    using System.Web;
    using Common.Interfaces;
    using System;
    using Common.Util;

    public class ValueParser: IParser<string>
    {
        private const NumberStyles DecimalNumberStyles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;

        public string Parse(string data)
        {
            DateTime outData;
            if (DateTime.TryParse(data, out outData))
            {
                return outData.ToLocalTime().ToString();
            }

            Decimal outDecimal;
            if (decimal.TryParse(data, DecimalNumberStyles, CultureInfo.InvariantCulture, out outDecimal))
            {
                return outDecimal.ToString(CultureInfo.CurrentCulture);
            }
            
            return HttpUtility.HtmlDecode(data).StripHtml();
        }
    }
}
