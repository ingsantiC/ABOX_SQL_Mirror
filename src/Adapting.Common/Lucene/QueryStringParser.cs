namespace Adapting.Common
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;

    public class QueryStringParser
    {
        public IList<string> Parse(string queryString)
        {
            Match a = Regex.Match(queryString, @"(?<="").*(?="")");
            if (!string.IsNullOrEmpty(a.Value))
            {
                return new List<string> { a.Value };
            }
            return (from str in queryString.Split(' ') where str.Length > 1 select str).ToList();
        }

        public IList<string> SingleSearchParse(string queryString)
        {
           string[] a = Regex.Split(queryString, @"\s*(""[^""]+""|[^\s]+)");

           if (a.Count()>0)
           {
               return a;
           }
           return (from str in queryString.Split(' ') where str.Length > 1 select str).ToList();
        }
    }
}
