namespace Adapting.Core.Web.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;

    public class RenderContentsHelper
    {
        public IList<string> FindKeyword(string queryString)
        {
            var a = Regex.Match(queryString, @"(?<=\#).*(?=\#)");

            if (!string.IsNullOrEmpty(a.Value))
            {
                return new List<string> { a.Value };
            }

            return (from str in queryString.Split(' ') where str.Length > 1 select str).ToList();
        }
    }
}
