namespace Adapting.Network.Tests.Scheduler
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Portal;
    using Adapting.Core.Tasks;
    using Adapting.Core.Template;
    using Adapting.Core.Web.Settings;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Interfaces;
    using Common.Messaging;
    using Common.Windsor;
    using Domain.Messaging;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Network.Scheduler;
    using Rhino.Mocks;
    using GlobalSettings = NUnit.Framework.GlobalSettings;

    [TestFixture]
    public class SendAlarmTaskJobFixture
    {
        private IWindsorContainer Container { get; set; }

        protected MockRepository Mock { get; set; }

        private ITaskService TaskService { get; set; }

        private IConfigurationService ConfigurationService { get; set; }

        private IMessagingService MessagingService { get; set; }

        private ITemplateService TemplateService { get; set; }

        private IGlobalSettings GlobalSettings { get; set; }

        private IRepositoryService RepositoryService { get; set; }

        private IDbSession burrowDbSession;

        [SetUp]
        public void SetUp()
        {
            Container = new WindsorContainer(new XmlInterpreter());

            Mock = new MockRepository();

            burrowDbSession = Mock.DynamicMock<IDbSession>();

            GlobalSettings = Mock.StrictMock<IGlobalSettings>();
            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));

            TaskService = Mock.StrictMock<ITaskService>();
            Container.Kernel.Register(Component.For<ITaskService>().Instance(TaskService));

            ConfigurationService = Mock.StrictMock<IConfigurationService>();
            Container.Kernel.Register(Component.For<IConfigurationService>().Instance(ConfigurationService));

            MessagingService = Mock.StrictMock<IMessagingService>();
            Container.Kernel.Register(Component.For<IMessagingService>().Instance(MessagingService));

            TemplateService = Mock.DynamicMock<ITemplateService>();
            Container.Kernel.Register(Component.For<ITemplateService>().Instance(TemplateService));

            RepositoryService = Mock.DynamicMock<IRepositoryService>();
            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(RepositoryService));

            var locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => locator);
        }

        [Test]
        public void Execute_ValidContext_Works()
        {
            var sendTaskNotificationJob = new SendAlarmTaskJob();

            var user = new User { Email = "c.millan@adapting.com", DefaultLanguage = "es_ES", AllowMailing = true};
            
            var role = new Role {Code = "role1", Users = new List<User>{user}};            

            var task1 = new Task {AlarmDate = DateTime.Now, SourceName = "Factura F5421", Roles = new List<Role>{role}};

            var tasks = new List<Task> { task1 };

            var message = new MailMessageData("subject", "body");

            using(Mock.Record())
            {
                Expect.Call(ConfigurationService.GetConfigurationEntry("Network", "SendAlarmTaskNotification")).Return(new ConfigurationEntry() { Value = "1" });
                Expect.Call(TaskService.GetTasksWithAlarmForToday()).Return(tasks.AsQueryable());
                Expect.Call(TaskService.SendTaskNotifications(message.ToString(), tasks.AsQueryable())).IgnoreArguments().Return(new TaskNotificationsResult());               
            }

            using (Mock.Playback())
            {
                sendTaskNotificationJob.Execute(null);
            }
        }
    }
}
