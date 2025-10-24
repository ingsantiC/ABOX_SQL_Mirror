namespace Adapting.Network.Helpers.Parsers
{
    using System;
    using Common.Interfaces;

    public class StringParser : IParser<String>
    {
        public string Parse(string data)
        {
            return Parse(data, 255);
        }

        public string Parse(String value, int stringLength)
        {
            if (!string.IsNullOrEmpty(value) && (value.Length > stringLength))
            {
                value = string.Format("{0}...", value.Substring(0, stringLength));
            }

            return value;
        }
    }
}
