namespace Adapting.Network.Tests.Services
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Adapting.Core.Membership;
    using Common.Data;
    using Common.Messaging;
    using Common.Providers;
    using Domain.Messaging;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class MessagingServiceTests
    {
        [ImportMany(typeof(IMessageTransport))]
        public IEnumerable<IMessageTransport> Transports { get; set; }

        private MockRepository mocks;
        private IRepository<MessageLogEntry> messageLogEntryRepository;
        private IMessagingService service;
        private IMessageTransport mockTransport;
        private MessagingTransportProvider provider;

        [SetUp]
        public void Init()
        {
            mocks = new MockRepository();

            messageLogEntryRepository = mocks.DynamicMock<IRepository<MessageLogEntry>>();

            mockTransport = mocks.Stub<IMessageTransport>();
            
            provider = new MessagingTransportProvider();

            provider.AddTransport(mockTransport);

            service = new MessagingService(messageLogEntryRepository) {Provider = provider};
        }

        [Test]
        public void SendSingle_WithData_IsSuccess()
        {
            mockTransport.Expect(m => m.Send(null, null, null)).IgnoreArguments().Return(new TransportSendResult(
                                                                                             "Test", "Test", "Test"));
            mocks.ReplayAll();

            var sender = new MailAddress("Test", "test@adapting.com");
            var recipient = new MailAddress("Test", "test@adapting.com");
            var message = new MailMessageData("Test", "Testing 1, 2, 3");

            var isSuccess = service.Send(sender, recipient, message);

            Assert.That(isSuccess);
        }

        [Test]
        public void SendMultiple_WithData_IsSuccess()
        {
            mockTransport
                .Expect(m => m.Send(null, null, null))
                .IgnoreArguments()
                .Return(new TransportSendResult("Test", "Test", "Test"))
                .Repeat.Twice();

            Role testRole = mocks.DynamicMock<Role>();

            testRole.Expect(r => r.Users)
                .Return(new List<User>()
                            {
                                new User() {FirstName = "Test", LastName = "Test", Email = "test@adapting.com"},
                                new User() {FirstName = "Test", LastName = "Test", Email = "test@adapting.com"}
                            });

            mocks.ReplayAll();

            //service.AddTransport(mockTransport);

            var sender = new MailAddress("Test", "test@adapting.com");
            var recipient = new RoleAddress(testRole);
            var message = new MailMessageData("Test", "Testing 1, 2, 3");

            var isSuccess = service.Send(sender, recipient, message);

            Assert.That(isSuccess);
        }
    }
}
