namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Linq;
    using System.Security.Principal;
    using Common.Data;
    using Common.NH;
    using Common.Culture;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class ApplicationRepositoriesFixture : CoreRepositoryFixtureBase
    {
        private IRepository<StaticContentLog> StaticContentLogRepository;
        private IRepository<EventLog> LogEntryRepository;
        private IRepository<AccessLog> AccessLogEntryRepository;
        private IRepository<File> FileRepository;
        private IRepository<WorkflowLog> WorkflowLogRepository;
        
        private IRepository<ConfigurationEntry> ConfigutarionEntryRepository { get; set; }


        private int eventLogEntryId;
        private int accessLogEntryId;

        private void SetupRepositories()
        {
            this.FileRepository = ServiceLocator.Current.GetInstance<IRepository<File>>();
            this.LogEntryRepository = ServiceLocator.Current.GetInstance<IRepository<EventLog>>();
            this.StaticContentLogRepository = ServiceLocator.Current.GetInstance<IRepository<StaticContentLog>>();
            this.AccessLogEntryRepository = ServiceLocator.Current.GetInstance<IRepository<AccessLog>>();
            this.WorkflowLogRepository = ServiceLocator.Current.GetInstance<IRepository<WorkflowLog>>();
            this.ConfigutarionEntryRepository = ServiceLocator.Current.GetInstance<IRepository<ConfigurationEntry>>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

        }


        [Test]
        public void CanSaveConfigurationEntry()
        {
            var configurationEntry = new ConfigurationEntry
                                         {                                                             
                                             Admin = false,
                                             Partner = false,
                                             Format = "String",
                                             Keyword = "test",
                                             Section = "network",
                                             Value = "test01"
                                         };

            this.ConfigutarionEntryRepository.SaveOrUpdate(configurationEntry);

            FlushAndEvict(configurationEntry);            

            Assert.IsNotNull(ConfigutarionEntryRepository.Get(configurationEntry.Id));
        }

        [Test]
        public void CanSaveAndGetStaticContentLogs()
        {
            Assert.Greater(this.StaticContentLogRepository.FindAll().Count(), 0);
        }

        [Test]
        public void CanReadLogEntry()
        {
            var logEntry = this.LogEntryRepository.Get(this.eventLogEntryId);

            Assert.That(logEntry.Date, Is.LessThan(DateTime.Now));
        }

        [Test]
        public void CanReadAccessLogEntry()
        {
            var entry = this.AccessLogEntryRepository.Get(this.accessLogEntryId);
        }

        [Test]
        public void CanSaveAndGetWorkflowLogs()
        {
            var workflowLog = new WorkflowLog
                                  {
                                      DateState = DateTime.Now,
                                      TargetId = Guid.NewGuid(),
                                      UserName = "Pepe",
                                      PreviousState = "Pending",
                                      CurrentState = "Approved",
                                      TransitionName = "Approve",
                                      Comments = new CultureString("<string default=\"es\"><value lang=\"es\">Texto en español</value></string>")
                                  };

            WorkflowLogRepository.SaveOrUpdate(workflowLog);

            FlushAndEvict(workflowLog);

            Assert.IsNotNull(WorkflowLogRepository.Get(workflowLog.Id));            
        }

        protected override void CreateTestData()
        {
            SetupRepositories();

            
            var userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();

            var user = new User
                           {
                               FirstName = "test",
                               UserName = "User1",
                               Password = "User1",
                               Salt = string.Empty,
                               Email = "mail@server.com",
                               Content = new UserContent {Code = "test"}
                           };

            userRepository.SaveOrUpdate(user);

            user.UserName = "pepito";
            userRepository.SaveOrUpdate(user);

            var eventParams = new object[] { }; // {25, "Data1", DateTime.Now};

            var entry = new EventLog
                            {
                                UserName = user.UserName,
                                Action = EventAction.Update,
                                Date = DateTime.Now,
                                Target = user.GetType().FullName,
                                TargetName = user.ToString(),
                                Description = "Description",
                                Parameters = new XmlData(eventParams),
                                Module = "Core"
                            };

            //var parameters = new object[] {new InternalUser()};
            //var doc = new XDocument(new XElement("params"), from el in parameters select new XElement(XName.Get("param"), el.ToString()));

            //entry.Parameters = new XmlData(doc);

            this.LogEntryRepository.SaveOrUpdate(entry);

            this.eventLogEntryId = entry.Id; // Para usarla como referencia

            // Access Log            

            var accessLogEntry = new AccessLog
                                     {
                                         User = user,
                                         Action = AccessAction.LogOn,
                                         Date = DateTime.Now.ToUniversalTime(),
                                         IsSuccess = false,
                                         IP = "127.0.0.1",
                                         Reason = "Invalid credentials."
                                     };

            this.AccessLogEntryRepository.SaveOrUpdate(accessLogEntry);

            this.accessLogEntryId = accessLogEntry.Id;

            FlushAndEvict(user);
            FlushAndEvict(entry);
            FlushAndEvict(accessLogEntry);


            // Estadísticas de acceso a contenidos estáticos
            
            // primero creamos un contenido estático
            
            var file = new File { Code = "file1", Name = "file 1", MimeType = "type", RepositoryName = "Temp"};
            this.FileRepository.SaveOrUpdate(file);
            FlushAndEvict(file);                       

            var staticContentStatistic = new StaticContentLog
                                             {
                                                 Date = DateTime.Now,                                                 
                                                 User = user,
                                                 StaticContent = file,
                                                 Target = file.GetType(),
                                                 Module = "Core"
                                             };

            this.StaticContentLogRepository.SaveOrUpdate(staticContentStatistic);
            FlushAndEvict(staticContentStatistic);
        }
    }
}