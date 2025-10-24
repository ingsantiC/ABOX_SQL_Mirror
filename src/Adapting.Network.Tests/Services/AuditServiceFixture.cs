namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using Common.Data;
    using Common.NH;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class AuditServiceFixture
    {
        private MockRepository Mocks;
        private IAuditService AuditService;
        private IRepository<User> UserRepository;
        private IRepository<EventLog> EventLogRepository;
        private IRepository<MessageLog> MessageLogRepository;
        private IRepository<AccessLog> AccessLogRepository;
        private IRepository<StaticContentLog> StaticContentLogRepository;
        private IPrincipal originalPrincipal;

        [SetUp]
        public void Setup()
        {
            this.Mocks = new MockRepository();
            this.EventLogRepository = this.Mocks.DynamicMock<IRepository<EventLog>>();
            this.AccessLogRepository = this.Mocks.DynamicMock<IRepository<AccessLog>>();
            this.UserRepository = this.Mocks.DynamicMock<IRepository<User>>();
            this.StaticContentLogRepository = this.Mocks.DynamicMock<IRepository<StaticContentLog>>();

            this.AuditService = new AuditService(this.EventLogRepository, this.MessageLogRepository, this.AccessLogRepository, this.UserRepository, this.StaticContentLogRepository);

            // Establece el usuario ficticio
            var u1 = new User { UserName = "User1", Enabled = true };

            u1.GetType().GetProperty("Id").SetValue(u1, new Guid("DE6171DA-3BCB-4D45-A503-B3894FD4F613"), null);

            var principal = Mocks.DynamicMock<IPrincipal>();
            var identity = Mocks.DynamicMock<IIdentity>();

            originalPrincipal = Thread.CurrentPrincipal;

            Thread.CurrentPrincipal = principal;

            SetupResult.For(principal.Identity).Return(identity);
            SetupResult.For(identity.Name).Return("test");
            SetupResult.For(UserRepository.FindOne(null)).IgnoreArguments().Return(u1);
        }

        [TearDown]
        public void TearDown()
        {
            Thread.CurrentPrincipal = originalPrincipal;

            Mocks.VerifyAll();
        }
        
        [Test]
        public void RegisterSingleEvent()
        {            
            using (Mocks.Record())
            {
                Expect.Call(EventLogRepository.SaveOrUpdate(new EventLog())).IgnoreArguments().Return(new EventLog());
            }

            using (Mocks.Playback())
            {
                AuditService.RegisterAction(Thread.CurrentPrincipal, EventAction.Create, typeof(AccessLog), "Network", "Description");
            }
        }

        [Test]
        public void GetUserAccesNumberByDayInLastWeek()
        {
            var date = DateTime.Now.ToUniversalTime();

            IList<AccessLog> data = new List<AccessLog>();
            var a1 = new AccessLog { Action = AccessAction.LogOn, Date = date};
            var a2 = new AccessLog { Action = AccessAction.LogOn, Date = date.AddDays(-1) };
            var a3 = new AccessLog { Action = AccessAction.LogOn, Date = date.AddDays(-2) };
            var a4 = new AccessLog { Action = AccessAction.LogOn, Date = date.AddDays(-2).AddSeconds(1) };
            var a5 = new AccessLog { Action = AccessAction.LogOn, Date = date.AddDays(-2).AddSeconds(2) };
            var a6 = new AccessLog { Action = AccessAction.LogOn, Date = date.AddDays(-4) };
            var a7 = new AccessLog { Action = AccessAction.LogOn, Date = date.AddDays(-4).AddSeconds(1) };
            var a8 = new AccessLog { Action = AccessAction.LogOn, Date = date.AddDays(-5) };
            var a9 = new AccessLog { Action = AccessAction.LogOn, Date = date.AddDays(-6) };
            var a10 = new AccessLog { Action = AccessAction.LogOn, Date = date.AddDays(-6).AddSeconds(1) };
            data.Add(a1);
            data.Add(a2);
            data.Add(a3);
            data.Add(a4);
            data.Add(a5);
            data.Add(a6);
            data.Add(a7);
            data.Add(a8);
            data.Add(a9);
            data.Add(a10);            

            using (Mocks.Record())
            {
                Expect.Call(AccessLogRepository.FindAll()).Return(data.AsQueryable());
            }

            using (Mocks.Playback())
            {
                IDictionary<DateTime, int> dict = AuditService.GetUserAccessNumberByDayInLastWeek();

                Assert.AreEqual(6, dict.Count);
            }
        }

        [Test]
        public void TestGetUsersHaveVisitStaticContent()
        {
            var file = new File();

            var user1 = new User {UserName = "user1"};
            var user2 = new User {UserName = "user2"};

            var log1 = new StaticContentLog {User = user1, StaticContent = file};
            var log2 = new StaticContentLog {User = user2, StaticContent = file};
            var log3 = new StaticContentLog {User = user1, StaticContent = file};

            var logs = new List<StaticContentLog> {log1, log2, log3};

            using (Mocks.Record())
            {
                Expect.Call(StaticContentLogRepository.FindAll()).Return(logs.AsQueryable());
            }

            using (Mocks.Playback())
            {
                Assert.AreEqual(2, AuditService.GetUsersHaveVisitStaticContent(file).Count());                
            }
        }
    }
}

