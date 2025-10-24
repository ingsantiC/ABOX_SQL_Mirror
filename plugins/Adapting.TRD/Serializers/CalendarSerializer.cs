namespace Adapting.TRD.Serializers
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(Namespace = "", ElementName = "root")]
    public class CalendarSerializer
    {
        /// <summary>
        /// Gets or sets Code.
        /// </summary>        
        [XmlElement("calendar")]
        public CalendarXml Calendar { get; set; }

        public bool IsIn(DateTime dateTime)
        {
            if (Calendar.Saturdays && dateTime.DayOfWeek == DayOfWeek.Saturday) return true;
            if (Calendar.Sundays && dateTime.DayOfWeek == DayOfWeek.Sunday) return true;

            var year = Calendar.Years.FirstOrDefault(x => x.Value == dateTime.Year);
            var month = year?.Months.FirstOrDefault(x => x.Value == dateTime.Month);
            var day = month?.Days.FirstOrDefault(x => x.Value == dateTime.Day);
            if (day != null) return true;
            return month?.Days.Any(x => !string.IsNullOrWhiteSpace(x.Range) && x.Range.Contains("-") && int.Parse(x.Range.Split('-')[0]) <= dateTime.Day && dateTime.Day <= int.Parse(x.Range.Split('-')[1])) ?? false;
        }
    }

    [Serializable]
    public class CalendarXml
    {
        [XmlAttribute("saturdays")] public bool Saturdays { get; set; }
        [XmlAttribute("sundays")] public bool Sundays { get; set; }

        [XmlArray("years")]
        [XmlArrayItem("year")]
        public List<YearXml> Years { get; set; }
    }

    [Serializable]
    public class YearXml
    {
        [XmlAttribute("value")] public int Value { get; set; }

        [XmlArray("months")]
        [XmlArrayItem("month")]
        public List<MonthXml> Months { get; set; }
    }

    [Serializable]
    public class MonthXml
    {
        [XmlAttribute("value")] public int Value { get; set; }

        [XmlArray("days")]
        [XmlArrayItem("day")]
        public List<DayXml> Days { get; set; }
    }

    [Serializable]
    public class DayXml
    {
        [XmlAttribute("value")] public int Value { get; set; }
        [XmlAttribute("range")] public string Range { get; set; }
    }
}
