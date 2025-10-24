namespace Adapting.Common.Tests.NH
{
    using System.Linq;
    using System.Xml.Linq;
    using Common.NH;
    using NUnit.Framework;

    [TestFixture]
    public class XmlDataFixture
    {
        [Test]
        public void Constructor_WithSimpleXml_Constructs()
        {
            var s = "<xml><data>datos1</data><data>datos2</data></xml>";
            XmlData xmlData = new XmlData(s);
            XDocument xml = xmlData.Xml;
            Assert.That(string.IsNullOrEmpty(xmlData.String), Is.False);
            Assert.That(xml.Elements(XName.Get("xml")).Count(), Is.EqualTo(1));
            Assert.That(xml.Elements(XName.Get("xml")).Elements(XName.Get("data")).Count(), Is.EqualTo(2));
            Assert.That(xmlData.String, Is.EqualTo(s));
        }

        [Test]
        public void Constructor_FromXDocument_Constructs()
        {
            var s = "<xml><data>datos1</data><data>datos2</data></xml>";
            XmlData xmlData = new XmlData(s);
            XmlData xmlData2 = new XmlData(xmlData.Xml);
            Assert.That(xmlData.Xml, Is.EqualTo(xmlData2.Xml));
            Assert.That(xmlData.String, Is.EqualTo(xmlData2.String));
        }

        [Test]
        public void Constructor_FromArray_GeneratesCorrectData()
        {
            object[] objects = new object[] { "string1", 1 };
            XmlData xmlData = new XmlData(objects);
            XmlData xmlData2 = new XmlData(xmlData.Xml);
            Assert.That(xmlData.Xml, Is.EqualTo(xmlData2.Xml));
            Assert.That(xmlData.ToString(), Is.EqualTo(xmlData.ToString()));
        }

        [Test]
        public void Constructor_WithNullString_DoesNotCauseException()
        {
            string d = null;
            XmlData xmlData = new XmlData(d);
            Assert.That(xmlData.String, Is.EqualTo(string.Empty));
        }

        [Test]
        public void Constructor_WithNullArray_DoesNotCauseException()
        {
            object[] d = null;
            XmlData xmlData = new XmlData(d);
            Assert.That(xmlData.String, Is.EqualTo(string.Empty));
        }
    }
}