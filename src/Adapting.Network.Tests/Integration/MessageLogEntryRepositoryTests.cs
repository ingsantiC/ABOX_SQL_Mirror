namespace Adapting.Network.Tests.Integration
{
    using System;
    using Adapting.Core.TestHelpers;
    using Common.Data;
    using Common.Messaging;
    using Domain.Messaging;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class MessageLogEntryRepositoryTests : RepositoryFixtureBase
    {
        private IRepository<MessageLogEntry> messageEventLogRepository;

        private Guid logId;

        protected override void Setup()
        {
            this.messageEventLogRepository = ServiceLocator.Current.GetInstance<IRepository<MessageLogEntry>>();
        }

        protected override void CreateTestData()
        {
            var s = new MailAddress("Test", "test@adapting.com");
            var m = new MailMessageData("Prueba", "Esto es una prueba.");
            var r = new TransportSendResult(s.Address, s.Address, "Hubo un error.");

            var entry = new MessageLogEntry(s, s, m, r);

            logId = messageEventLogRepository.SaveOrUpdate(entry).Id;
        }

        [Test]
        public void CanGetSingleEntry()
        {
            var entry = messageEventLogRepository.Get(logId);

            Assert.That(entry, Is.Not.Null);
            Assert.That(entry.Subject, Is.EqualTo("Prueba"));
        }
    }
}
