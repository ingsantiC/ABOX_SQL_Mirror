namespace Adapting.Common.Tests.XML
{    
    using System.IO;
    using System.Text;
    using Common.XML;
    using NUnit.Framework;

    [TestFixture]
    public class XmlValidatorTests
    {
        [Test]
        public void Validate_WithValidXsd_IsTrue()
        {
            var result = XMLValidator.Validate("TestItems\\workflow.xml", "TestItems\\workflow.xsd", "urn:workflow-configuration");

            Assert.That(result.Message, Is.Empty);
            Assert.That(result.Result, Is.EqualTo(XmlValidationResult.Ok));
        }

        [Test]
        public void Validate_WithUnexistingXsdFile_IsFalse()
        {
            var result = XMLValidator.Validate("TestItems\\workflow.xml", "TestItems\\xxxxxxx.xsd", "urn:workflow-configuration");

            Assert.That(result.Message, Is.Empty);
            Assert.That(result.Result, Is.EqualTo(XmlValidationResult.XsdFileNotFound));
        }

        [Test]
        public void Validate_WithUnexistingXmlFile_IsFalse()
        {
            var result = XMLValidator.Validate("TestItems\\xxxxxxxx.xml", "TestItems\\workflow.xsd", "urn:workflow-configuration");

            Assert.That(result.Message, Is.Empty);
            Assert.That(result.Result, Is.EqualTo(XmlValidationResult.XmlFileNotFound));
        }

        [Test]
        public void Validate_WithInvalidXmlFile_IsFalse()
        {
            var xml = new MemoryStream(Encoding.ASCII.GetBytes(string.Empty));
            var xsd = new FileStream("TestItems\\workflow.xsd", FileMode.Open, FileAccess.Read);

            var result = XMLValidator.Validate(xml, xsd, "urn:workflow-configuration");

            Assert.That(result.Message, Is.Not.Empty);
            Assert.That(result.Result, Is.EqualTo(XmlValidationResult.Invalid));
        }
    }
}
