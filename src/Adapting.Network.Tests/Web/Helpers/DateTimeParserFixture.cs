namespace Adapting.Network.Tests.Web.Helpers
{
    using System;
    using System.Globalization;
    using Adapting.Core.Web.Extensions.Helpers.Parsers;
    using NUnit.Framework;
   
    [TestFixture]
    public class DateTimeParserFixture
    {
        private DateTimeParser parser;
        private DateTime now;

        [SetUp]
        public void Init()
        {
            parser = new DateTimeParser();
            now = DateTime.Now;
        }

        [Test]
        public void LessThanOneMinute()
        {
            var result = parser.Parse(now.AddSeconds(-59), now);

            const string spanish = "Hace 59 segundos";
            const string english = "59 seconds ago";

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
        }

        [Test]
        public void ExactlyOneMinute()
        {
            var result = parser.Parse(now.AddSeconds(-60), now);

            const string spanish = "Hace 1 minuto";
            const string english = "1 minute ago";

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
        }

        [Test]
        public void LessThanOneHour()
        {
            var result = parser.Parse(now.AddMinutes(-59), now);

            const string spanish = "Hace 59 minutos";
            const string english = "59 minutes ago ";

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
        }

        [Test]
        public void ExactlyOneHour()
        {
            var result = parser.Parse(now.AddMinutes(-60), now);

            const string spanish = "Hace 1 hora y 0 minutos";
            const string english = "1 hour and 0 minutes ago";

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
        }

        [Test]
        public void LessThanOneDay()
        {
            var result = parser.Parse(now.AddDays(-1).AddMinutes(1), now);

            const string spanish = "Hace 23 horas y 59 minutos";
            const string english = "23 hours and 59 minutes ago";

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
        }

        [Test]
        public void ExactlyOneDay()
        {
            var result = parser.Parse(now.AddDays(-1), now);

            string spanish = string.Format("Ayer a las {0}",now.ToShortTimeString());
            string english = string.Format("Yesterday at {0}", now.ToShortTimeString());

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
        }

        [Test]
        public void LessThanTwoDays()
        {
            var result = parser.Parse(now.AddDays(-2).AddMinutes(1), now);

            string spanish = string.Format("Ayer a las {0}", now.AddMinutes(1).ToShortTimeString());
            string english = string.Format("Yesterday at {0}", now.AddMinutes(1).ToShortTimeString());

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
        }

        [Test]
        public void ExactlyTwoDays()
        {
            var result = parser.Parse(now.AddDays(-2), now);

            string spanish = string.Format("Hace 2 días a las {0}", now.ToShortTimeString());
            string english = string.Format("2 days ago, at {0}", now.ToShortTimeString());

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
        }

        [Test]
        public void LessThanThreeDays()
        {
            var result = parser.Parse(now.AddDays(-3).AddMinutes(1), now);

            string spanish = string.Format("Hace 2 días a las {0}", now.AddMinutes(1).ToShortTimeString());
            string english = string.Format("2 days ago, at {0}", now.AddMinutes(1).ToShortTimeString());

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
        }

        [Test]
        public void ExactlyThreeDays()
        {
            var result = parser.Parse(now.AddDays(-3), now);

            Assert.AreEqual(now.AddDays(-3).ToString(new CultureInfo("es-ES")), result);
        }

        [Test]
        public void MoreThanThreeDays()
        {
            var result = parser.Parse(now.AddDays(-4), now);

            Assert.AreEqual(now.AddDays(-4).ToString(new CultureInfo("es-ES")), result);
        }
        
        [Test]
        public void LessThan48HoursAgo()
        {
            var date1 = new DateTime(2011, 2, 25, 18, 30, 00);

            var referenceDate1 = new DateTime(2011, 2, 27, 10, 30, 00);

            var result = parser.Parse(date1, referenceDate1);

            const string spanish = "Hace 2 días a las 18:30";
            const string english = "2 days ago, at 18:30";

            var isSpanish = spanish.Equals(result);
            var isEnglish = english.Equals(result);

            Assert.IsTrue(isEnglish || isSpanish);
            
            var date2 = new DateTime(2011, 2, 25, 11, 30, 00);

            var referenceDate2 = new DateTime(2011, 2, 27, 17, 30, 00);

            var result2 = parser.Parse(date2, referenceDate2);

            const string spanish2 = "Hace 2 días a las 11:30";
            const string english2 = "2 days ago, at 11:30";

            var isSpanish2 = spanish2.Equals(result2);
            var isEnglish2 = english2.Equals(result2);

            Assert.IsTrue(isEnglish2 || isSpanish2);
            
            var date3 = new DateTime(2011, 2, 26, 11, 30, 00);

            var referenceDate3 = new DateTime(2011, 2, 27, 17, 30, 00);

            var result3 = parser.Parse(date3, referenceDate3);

            const string spanish3 = "Ayer a las 11:30";
            const string english3 = "Yesterday at 11:30";

            var isSpanish3 = spanish3.Equals(result3);
            var isEnglish3 = english3.Equals(result3);

            Assert.IsTrue(isEnglish3||isSpanish3);
        }        
    }
}
