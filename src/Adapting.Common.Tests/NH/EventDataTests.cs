namespace Adapting.Common.Tests.NH
{
    using System.Collections.Generic;
    using Common.Culture;
    using Common.NH;
    using NUnit.Framework;

    [TestFixture]
    public class EventDataTests
    {
        [Test]
        public void Constructor_FromDictionary_Constructs()
        {
            var d = new Dictionary<string, KeyValuePair<object, object>>
                        {
                            { "prop", new KeyValuePair<object, object>("anterior", "actual") },
                            { "prop2", new KeyValuePair<object, object>("anterior2", "actual2") }
                        };

            var eventData = new EventData(d);
            var xmlData2 = new XmlData(eventData.Xml);

            Assert.That(eventData.Xml, Is.EqualTo(xmlData2.Xml));
            Assert.That(eventData.ToString(), Is.EqualTo(xmlData2.ToString()));
        }

        [Test]
        public void Constructor_FromDictionaryOfCultureStrings_Constructs()
        {
            var oldString = new CultureString("es", "Texto inicial");
            var newString = new CultureString("es", "Texto final");

            var d = new Dictionary<string, KeyValuePair<object, object>>
                        {
                            { "prop", new KeyValuePair<object, object>(oldString, newString) }
                        };

            var eventData = new EventData(d);
            var xmlData2 = new XmlData(eventData.Xml);

            Assert.That(eventData.Xml, Is.EqualTo(xmlData2.Xml));
            Assert.That(eventData.ToString(), Is.EqualTo(xmlData2.ToString()));
        }

        [Test]
        public void Constructor_FromDictionaryOfCollections_Constructs()
        {
            var oldList = new List<string>() {"uno", "dos"};
            var newList = new List<string>() { "uno", "dos", "tres" };

            var d = new Dictionary<string, KeyValuePair<object, object>>
                        {
                            { "prop", new KeyValuePair<object, object>(oldList, newList) }
                        };

            var eventData = new EventData(d);
            var xmlData2 = new XmlData(eventData.Xml);

            Assert.That(eventData.Xml, Is.EqualTo(xmlData2.Xml));
            Assert.That(eventData.ToString(), Is.EqualTo(xmlData2.ToString()));
        }

        [Test]
        public void Constructor_WithNullDictionary_DoesNotCauseException()
        {
            IDictionary<string, KeyValuePair<object, object>> d = null;

            var eventData = new EventData(d);

            Assert.That(eventData.String, Is.EqualTo(string.Empty));
        }
    }
}
