namespace Adapting.Network.Tests.TestHelpers
{
    using System.Text.RegularExpressions;

    public static class HtmlStringExtensions
    {
        public static bool ContainsTag(this string input, string tag)
        {
            return input.ContainsTag(tag, 1);
        }

        public static bool ContainsTag(this string input, string tag, int times)
        {
            var longTag = string.Format(@"<{0}.*?<\/{0}>", tag);
            var shortTag = string.Format(@"<{0}.*?\/>", tag);

            MatchCollection matches;
            
            matches = Regex.Matches(input, longTag, RegexOptions.IgnoreCase | RegexOptions.Singleline);

            if (matches.Count == times)
            {
                return true;
            }

            matches = Regex.Matches(input, shortTag, RegexOptions.IgnoreCase | RegexOptions.Singleline);

            if (matches.Count == times)
            {
                return true;
            }

            return false;
        }
    }
}
