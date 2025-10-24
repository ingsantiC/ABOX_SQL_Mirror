namespace Adapting.Network.Web.Helpers.Parsers
{
    using System;
    using Common.Interfaces;

    [Obsolete("No usar éste método. Usar el que está en Adapting.Core.Web.Extensions.Helpers.Parsers")]
    public class DateTimeParser : IParser<DateTime>
    {
        public string Parse(DateTime date)
        {
            return new Core.Web.Extensions.Helpers.Parsers.DateTimeParser().Parse(date);
        }

        public string Parse(DateTime date, DateTime referenceDate)
        {
            return new Core.Web.Extensions.Helpers.Parsers.DateTimeParser().Parse(date, referenceDate);
        }
    }
}
