namespace Adapting.Network.Tests.Services
{
    using Adapting.Core.Application;
    using Adapting.Core.Messaging;
    using Domain.Messaging;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Collections.Generic;

    [TestFixture]
    public class MailTransportTests
    {
        private MailTransport transport;

        [SetUp]
        public void Init()
        {
            var mocks = new MockRepository();

            var configurationService = mocks.DynamicMock<IConfigurationService>();

            SetupResult.For(configurationService.GetStringValue("MailService", "Server")).Return("tierra.adapting.local");

            configurationService.Replay();

            transport = new MailTransport(configurationService);
        }

        [Test]
        public void Constructor_SetsHostName()
        {
            Assert.That(transport.Host, Is.Not.Empty);
            Assert.That(transport.Name, Is.Not.Empty);
        }

        [Test]
        [Ignore("Envia un correo.")]
        public void Send_WithValidAddress_SendsMail()
        {
            var from = new MailAddress("Test", "dev@adapting.com");
            var to = new MailAddress("Test", "dev@adapting.com");

            var message = new MailMessageData("Prueba", "Este es un correo de prueba.");

            var result = transport.Send(from, to, message);

            Assert.That(result.Error, Is.Empty);
            Assert.That(result.IsSuccess);
        }

        [Test]
        [Ignore("Envia un correo.")]
        public void Send_WithoutNames_SendsMail()
        {
            var from = new MailAddress(null, "dev@adapting.com");
            var to = new MailAddress(string.Empty, "dev@adapting.com");

            var message = new MailMessageData("Prueba", "<html><body><p>Este es un correo de prueba.</p></body></html>");

            var result = transport.Send(from, to, message);

            Assert.That(result.Error, Is.Empty);
            Assert.That(result.IsSuccess);
        }
        
        [Test]
        [Ignore("Envia un correo.")]
        public void Send_WithUnexistingButValidRecipient_SendsMail()
        {
            var from = new MailAddress("Test", "dev@adapting.com");
            var to = new MailAddress("Test", "devXXX@adapting.com");

            var message = new MailMessageData("Prueba", "Este es un correo de prueba.");

            var result = transport.Send(from, to, message);

            Assert.That(result.Error, Is.Empty);
            Assert.That(result.IsSuccess);
        }

        [Test]
        public void Send_WithMissingSender_ReturnsMessage()
        {
            var from = new MailAddress(string.Empty, string.Empty);
            var to = new MailAddress("Test", "dev@adapting.com");

            var message = new MailMessageData("Prueba", "Este es un correo de prueba.");

            var result = transport.Send(from, to, message);

            Assert.That(result.Error.Contains("sender"));
            Assert.That(!result.IsSuccess);
        }

        [Test]
        public void Send_WithMissingRecipient_ReturnsMessage()
        {
            var from = new MailAddress("Test", "dev@adapting.com");
            var to = new MailAddress(string.Empty, string.Empty);

            var message = new MailMessageData("Prueba", "Este es un correo de prueba.");

            var result = transport.Send(from, to, message);

            Assert.That(result.Error.Contains("recipient"));
            Assert.That(!result.IsSuccess);
        }

        [Test]
        public void Send_WithMalformedSenderAddress_ReturnsMessage()
        {
            var from = new MailAddress("Test", "Test");
            var to = new MailAddress("Test", "dev@adapting.com");

            var message = new MailMessageData("Prueba", "Este es un correo de prueba.");

            var result = transport.Send(from, to, message);

            Assert.That(result.Error.Contains("sender"));
            Assert.That(!result.IsSuccess);
        }

        [Test]
        public void Send_WithMalformedRecipientAddress_ReturnsMessage()
        {
            var from = new MailAddress("Test", "dev@adapting.com");
            var to = new MailAddress("Test", "Test");

            var message = new MailMessageData("Prueba", "Este es un correo de prueba.");

            var result = transport.Send(from, to, message);

            Assert.That(result.Error.Contains("recipient"));
            Assert.That(!result.IsSuccess);
        }

        [Test]
        [Ignore("Envia un correo.")]
        public void Send_MailWithAttachments_SendsMail()
        {
            var attachments = new List<Attachment>() { new Attachment() { Name = "AttachFile1.TXT", Path = "AttachFile1.TXT" }, new Attachment() { Name = "AttachFile2.docx", Path = "AttachFile2.docx" } };            
                      
            var from = new MailAddress("Test", "dev@adapting.com");
            var to = new MailAddress("Test", "devXXX@adapting.com");

            var message = new MailMessageWithAttachments("Prueba", "Correo con fichero adjunto", attachments);

            var result = transport.Send(from, to, message);

            Assert.That(result.Error, Is.Empty);
            Assert.That(result.IsSuccess);
        }

        [Test]
        public void Send_BadAttachFilePath_ReturnsMessage()
        {
            var attachments = new List<Attachment>() {new Attachment() { Name = "xxx.TXT", Path = "xxx.TXT" }};
            
            var from = new MailAddress("Test", "dev@adapting.com");
            var to = new MailAddress("Test", "devXXX@adapting.com");

            var message = new MailMessageWithAttachments("Prueba", "Correo con fichero adjunto", attachments);

            var result = transport.Send(from, to, message);

            Assert.That(result.Error.Contains("attach"));
            Assert.That(!result.IsSuccess);
        }
    }
}
