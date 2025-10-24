namespace Adapting.Common.Tests.Util
{
    using System.IO;
    using System.Linq;
    using System.Xml;
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class CryptoUtilsTests
    {
        [Test]
        public void SignXml_WithSimpleXmlAndDefaultCert_CreatesSignature()
        {
            var reader = XmlReader.Create(new FileStream("TestItems\\workflow.xml", FileMode.Open, FileAccess.Read));

            var writer = XmlWriter.Create(new FileStream("TestItems\\workflow_signed.xml", FileMode.Create, FileAccess.Write),
                                          new XmlWriterSettings {Indent = true});

            CryptoUtils.SignXml(reader, writer);
        }

        [Test]
        [Ignore("Se ignora porque pide contraseña")]
        public void SignXml_WithSpecified509Cert_CreatesSignature()
        {
            var reader = XmlReader.Create(new FileStream("TestItems\\workflow.xml", FileMode.Open, FileAccess.Read));

            var writer = XmlWriter.Create(new FileStream("TestItems\\workflow_signed_509.xml", FileMode.Create, FileAccess.Write),
                                          new XmlWriterSettings { Indent = true });

            var serial = CryptoUtils.GetAvailableKeys(false).First();

            CryptoUtils.SignXml(serial.Key, reader, writer);
        }

        [Test]
        public void SignXml_WithSpecified509CertFile_CreatesSignature()
        {
            var reader = XmlReader.Create(new FileStream("TestItems\\workflow.xml", FileMode.Open, FileAccess.Read));

            var writer = XmlWriter.Create(new FileStream("TestItems\\workflow_signed_509_File.xml", FileMode.Create, FileAccess.Write),
                                          new XmlWriterSettings { Indent = true });

            CryptoUtils.SignXmlFile("TestItems\\crt1234.pfx", "1234", reader, writer);
        }

        [Test]
        [Ignore("Es muy lento y no es necesario este método.")]
        public void VerifySignature_WithSignedXml_IsTrue()
        {
            CryptoUtils.InitializeCryptoOids();

            var reader = XmlReader.Create(new FileStream("TestItems\\workflow_signed_509.xml", FileMode.Open, FileAccess.Read));

            var result = CryptoUtils.VerifyXml(reader);

            Assert.That(result, Is.True);
        }

        [Test]
        public void VerifySignatue_WithUnsignedXml_IsFalse()
        {
            CryptoUtils.InitializeCryptoOids();

            var reader = XmlReader.Create(new FileStream("TestItems\\workflow.xml", FileMode.Open, FileAccess.Read));

            var result = CryptoUtils.VerifyXml(reader);

            Assert.That(result, Is.False);
        }

        [Test]
        [Ignore("No hay certificados en el servidor de prueba, por lo que falla.")]
        public void GetCertificates_WithoutParams_GetsList()
        {
            var list = CryptoUtils.GetAvailableKeys(false);

            Assert.That(list.Count, Is.GreaterThan(0));
        }
    }
}
