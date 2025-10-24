namespace Adapting.Common.Tests.Culture
{
    using System.IO;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Text;
    using System.Xml;
    using Common.Culture;
    using NUnit.Framework;

    [TestFixture]
    public class CultureStringFixture
    {
        private string xml;

        [SetUp]
        public void Setup()
        {
            this.xml = "<string default=\"es-ES\"><value lang=\"es-ES\">Texto en español</value></string>";
        }

        [Test]
        public void Constructor_WithLangAndValue_Works()
        {
            var cs = new CultureString("en-GB", "Test string");

            Assert.That(cs.DefaultLanguage, Is.EqualTo("en-GB"));
            Assert.That(cs.Languages.Count(), Is.EqualTo(1));
            Assert.That(cs.ToString(), Is.EqualTo("Test string"));
        }

        [Test]
        public void Constructor_WithSimpleXml_Works()
        {
            var cs = new CultureString(this.xml);

            Assert.That(cs.DefaultLanguage, Is.EqualTo("es-ES"));
            Assert.That(cs.Languages.Count(), Is.EqualTo(1));
            Assert.That(cs.Languages.First(), Is.EqualTo("es-ES"));
            Assert.That(cs.ToString(), Is.EqualTo("Texto en español"));
        }

        [Test]
        public void DefaultLanguage_Changed_Changes()
        {
            var cs = new CultureString(this.xml);

            cs.DefaultLanguage = "en-GB";

            Assert.That(cs.DefaultLanguage, Is.EqualTo("en-GB"));
            Assert.That(cs.ToString(), Is.EqualTo("Texto en español"));
        }

        [Test]
        public void AddValue_WithNewValue_AddsValue()
        {
            var cs = new CultureString(this.xml);

            cs.AddValue("en-GB", "Text in english");

            Assert.That(cs.ToString(), Is.EqualTo("Texto en español"));
            Assert.That(cs.Languages.Count(), Is.EqualTo(2));
        }

        [Test]
        public void RemoveValue_RemovesValue()
        {
            var cs = new CultureString(this.xml);

            cs.AddValue("en-GB", "Text in english");

            Assert.That(cs.Languages.Count(), Is.EqualTo(2));

            cs.DefaultLanguage = "en-GB";
            cs.RemoveValue("es-ES");

            Assert.That(cs.Languages.Count(), Is.EqualTo(1));
            Assert.That(cs.ToString(), Is.EqualTo("Text in english"));
        }

        [Test]
        public void GetEnumerator_EnumeratesKeyValuePair()
        {
            var cs = new CultureString(this.xml);

            cs.AddValue("en-GB", "Text in english");

            foreach (var c in cs)
            {
                Assert.That(c, Is.Not.Null);
                Assert.That(c.Key.Length, Is.EqualTo(5));
                Assert.That(c.Value, Is.Not.Empty);
            }
        }

        [Test]
        public void ToString_WithSpecifiedLanguage_EqualsDefault()
        {
            var cs = new CultureString(this.xml);

            Assert.That(cs.ToString(), Is.EqualTo(cs.ToString(cs.DefaultLanguage)));
        }

        [Test]
        public void ToXmlString_ReturnsXml()
        {
            var cs = new CultureString(this.xml);

            cs.AddValue("en-GB", "Text in english");

            Assert.That(cs.ToXmlString(), Is.EqualTo("<string default=\"es-ES\"><value lang=\"es-ES\">Texto en español</value><value lang=\"en-GB\">Text in english</value></string>"));
        }

        [Test]
        public void ToXmlString_WithSomeEmptyData_ReturnsXmlWithoutThem()
        {
            var cs = new CultureString(this.xml);

            cs.AddValue("en-GB", "&amp;lt;p&amp;gt;&amp;nbsp;&amp;lt;/p&amp;gt;");
            cs.AddValue("en-AU", "   ");

            Assert.That(cs.ToXmlString(), Is.EqualTo("<string default=\"es-ES\"><value lang=\"es-ES\">Texto en español</value></string>"));
        }

        [Test]
        public void Contains_ExistingLanguage_IsTrue()
        {
            var cs = new CultureString(this.xml);

            Assert.That(cs.Languages.Contains("es-ES"));
        }

        [Test]
        public void Contains_UnexistingLanguage_IsFalse()
        {
            var cs = new CultureString(this.xml);

            Assert.That(!cs.Languages.Contains("kr-KO"));
        }

        [Test]
        public void Equals_EqualStrings_IsTrue()
        {
            var cs1 = new CultureString(this.xml);
            var cs2 = new CultureString(this.xml);

            Assert.IsTrue(cs1.Equals(cs2));
        }

        [Test]
        public void Equals_DifferentConstructors_IsTrue()
        {
            var cs1 = new CultureString(this.xml);
            var cs2 = new CultureString("es-ES", "Texto en español");

            Assert.IsTrue(cs1.Equals(cs2));
        }


        [Test]
        public void Equals_DifferentStrings_IsFalse()
        {
            var cs1 = new CultureString(this.xml);
            var cs2 = new CultureString(this.xml);

            cs2.AddValue("kr-KO", "Korean Text");

            Assert.IsTrue(!cs1.Equals(cs2));
        }

        [Test]
        public void Clone_CreatesEqual()
        {
            var cs1 = new CultureString(this.xml);

            var cs2 = cs1.Clone();

            Assert.IsTrue(cs1.Equals(cs2));
        }

        [Test]
        public void Serialize_Serializes()
        {
            var cs1 = new CultureString(this.xml);

            var s = new DataContractSerializer(typeof(CultureString));

            var sb = new StringBuilder();
            var w = XmlWriter.Create(sb);

            s.WriteObject(w, cs1);
            w.Flush();

            Assert.That(sb.ToString(), Is.Not.Empty);
        }

        [Test]
        public void SerializeAndDeserialize_Copies()
        {
            var cs1 = new CultureString(this.xml);

            var s = new DataContractSerializer(typeof(CultureString));

            var sb = new StringBuilder();
            var w = XmlWriter.Create(sb);

            s.WriteObject(w, cs1);
            w.Flush();

            var serialized = sb.ToString();

            var r = XmlReader.Create(new StringReader(serialized));
            var cs2 = s.ReadObject(r);

            Assert.That(cs1.Equals(cs2));
        }

        [DataContract]
        public class SerializationTest
        {
            [DataMember]
            public CultureString Culture { get; set; }
        }
    }
}