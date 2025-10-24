namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Adapting.Common.Culture;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Tasks;
    using Adapting.Core.Template;
    using Adapting.Core.TestHelpers;
    using Adapting.Core.Web.Settings;
    using Castle.MicroKernel.Registration;
    using Common.Data;
    using Common.Messaging;
    using Domain.Messaging;
    using NUnit.Framework;
    using Network.Services;
    using Rhino.Mocks;

    [TestFixture]
    public class TaskServiceFixture : ComplexTestBase
    {
        private MockRepository mock;

        private IRepository<Task> taskRepository;

        private TaskService taskService;

        private IConfigurationService ConfigurationService { get; set; }

        private ITemplateService TemplateService { get; set; }

        private IMessagingService MessagingService { get; set; }

        private IRepositoryService RepositoryService { get; set; }

        private IGlobalSettings GlobalSettings { get; set; }

        [SetUp]
        public void Setup()
        {
            mock = new MockRepository();

            GlobalSettings = mock.StrictMock<IGlobalSettings>();
            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));

            ConfigurationService = mock.StrictMock<IConfigurationService>();
            Container.Kernel.Register(Component.For<IConfigurationService>().Instance(ConfigurationService));

            TemplateService = mock.DynamicMock<ITemplateService>();
            Container.Kernel.Register(Component.For<ITemplateService>().Instance(TemplateService));

            MessagingService = mock.StrictMock<IMessagingService>();
            Container.Kernel.Register(Component.For<IMessagingService>().Instance(MessagingService));

            RepositoryService = mock.DynamicMock<IRepositoryService>();
            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(RepositoryService));

            taskRepository = mock.StrictMock<IRepository<Task>>();

            taskService = new TaskService(taskRepository, null, null);

            taskService.ConfigurationService = ConfigurationService;
            taskService.TemplateService = TemplateService;
            taskService.MessagingService = MessagingService;
            taskService.RepositoryService = RepositoryService;
        }

        [Test]
        public void GetTasksWithAlarmForToday_WithOneAlarmForToday_ReturnOne()
        {
            var taskWithAlarm = new Task() {AlarmDate = DateTime.Now};
            var taskWithoutAlarm = new Task() { AlarmDate = DateTime.Now.AddDays(2) };

            var tasks = new List<Task>() { taskWithAlarm, taskWithoutAlarm };

            using(mock.Record())
            {
                Expect.Call(taskRepository.FindAll()).Return(tasks.AsQueryable());
            }
            using (mock.Playback())
            {
                tasks = taskService.GetTasksWithAlarmForToday().ToList();
            }

            Assert.IsTrue(tasks.Count() == 1);
        }

        [Test]
        public void SendTaskNotifications_WithValidRecipients_IsSuccess()
        {
            var message = new MailMessageData("subject", "body");
            var mailRecipient = new MailAddress(string.Empty, "c.millan@adapting.com");
            var mailSender = new MailAddress(string.Empty, "c.millan@adapting.com");

            var user = new User { Email = "c.millan@adapting.com", DefaultLanguage = "es_ES", AllowMailing = true };

            var role = new Role { Code = "role1", Users = new List<User> { user } };

            var task1 = new Task { Name = new CultureString("es-ES", "Tarea 1"), AlarmDate = DateTime.Now, SourceName = "Factura F5421", Roles = new List<Role> { role } };

            var tasks = new List<Task> { task1 };

            bool isSuccess;

            using (mock.Record())
            {
                Expect.Call(ConfigurationService.GetConfigurationEntry("MailService", "MailMailing")).Return(new ConfigurationEntry { Value = "c.millan@adapting.com" });
                Expect.Call(ConfigurationService.GetConfigurationEntry("MailService", "MailContact")).Return(new ConfigurationEntry { Value = "c.millan@adapting.com" });
                Expect.Call(ConfigurationService.GetConfigurationEntry("Network", "Client")).Return(new ConfigurationEntry { Value = "adapting" });
                Expect.Call(ConfigurationService.GetConfigurationEntry("Network", "SiteUrlForJobs")).Return(new ConfigurationEntry { Value = "http://localhost" });
                SetupResult.For(TemplateService.GetDefaultTemplateByEntity(TemplateEntity.Notify)).IgnoreArguments().Return(new Template { TemplateFiles = new List<File>() });
                SetupResult.For(GlobalSettings.AvailableCultures).IgnoreArguments().Return(new[] { "es-ES" });
                Expect.Call(MessagingService.Send(mailSender, mailRecipient, message, out isSuccess)).IgnoreArguments().Return(new TransportSendResult("testNotify", "c.millan@adapting.com", "c.millan@adapting.com"));
            }
            using (mock.Playback())
            {
                var result = taskService.SendTaskNotifications(message.ToString(), tasks.AsQueryable());

                Assert.IsTrue(result.NotificationResults[0].IsSuccess);
            }
        }
    }
}
