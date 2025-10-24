namespace Adapting.Core.Web.Extensions.Helpers.Parsers
{
    using System;
    using Common.Interfaces;

    public class DateTimeParser : IParser<DateTime>
    {
         public string Parse(DateTime date)
        {
            return Parse(date, DateTime.Now);
        }

        public string Parse(DateTime date, DateTime referenceDate)
        {
            return Parse(date, referenceDate, string.Empty);
        }

        public string Parse(DateTime date, DateTime referenceDate, string format)
        {
            string niceDate;

            if (date < referenceDate)
            {
                TimeSpan span = referenceDate - date;

                if (span.TotalMinutes < 1)
                {
                    niceDate = string.Format(Properties.Resources.NSecondsAgo, span.Seconds);
                }
                else if (span.TotalHours < 1)
                {
                    niceDate = span.Minutes == 1
                                   ? string.Format(Properties.Resources._1MinuteAgo, span.Minutes)
                                   : string.Format(Properties.Resources.NMinutesAgo, span.Minutes);
                }
                else
                {
                    if (span.TotalDays < 1)
                    {
                        var minutes = (int)(span.TotalMinutes - (span.Hours * 60));

                        if (date.Hour > referenceDate.Hour)
                        {
                            niceDate = string.Format(Properties.Resources.YesterdayAt, date.ToShortTimeString());
                        }
                        else
                        {
                            niceDate = span.Hours == 1
                                      ? string.Format(Properties.Resources._1HourAgo, minutes)
                                      : string.Format(Properties.Resources.NHoursAgo, span.Hours, minutes);
                        }                                               
                    }
                    else if (span.TotalDays < 2)
                    {
                        if (date.Hour > referenceDate.Hour)
                        {
                            niceDate = string.Format(Properties.Resources.NDaysAgoAt, span.Days+1, date.ToShortTimeString());
                        }
                        else
                        {
                            niceDate = string.Format(Properties.Resources.YesterdayAt, date.ToShortTimeString());
                        }
                    }
                    else if (span.TotalDays < 3)
                    {
                        var daysAgo = span.Days;
                        
                        if (date.Hour > referenceDate.Hour)
                        {
                            daysAgo += 1;
                        }

                        niceDate = string.Format(Properties.Resources.NDaysAgoAt, daysAgo, date.ToShortTimeString());
                    }
                    else
                    {
                        niceDate = date.ToString(format);
                    }
                }

            }
            else if (date == referenceDate)
            {
                niceDate = Properties.Resources.Now;
            }
            else
            {
                // TODO :: Gestionar fechas futuras
                return date.ToString(format);
            }

            return niceDate;
        }
    }
}
