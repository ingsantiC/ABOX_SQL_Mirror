namespace Adapting.Mailing.Tests.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Common.Messaging;
    using Core.Contents;
    using Core.Template;
    using Core.TestHelpers;
    using Core.Web.Settings;
    using Mailing.Messaging;
    using Network;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Domain;
    using Component = Castle.MicroKernel.Registration.Component;
    using File = Core.Contents.File;

    public class MailMessageFixture : ComplexTestBase
    {
        private ITemplateEngine templateEngine;
        private IRepositoryService repositoryService;
        private FileRepository mailingTemplateRepository, mailingRepository;
        private MockRepository mocks;
        private Stream file;
        private IGlobalSettings globalSettings;
        private IMailSettings mailSettings;
        

        [SetUp]
        public void Setup()
        {
            this.mocks = new MockRepository();
            this.globalSettings = mocks.DynamicMock<IGlobalSettings>();
            this.templateEngine = mocks.DynamicMock<ITemplateEngine>();
            this.repositoryService = mocks.DynamicMock<IRepositoryService>();
            this.mailSettings = mocks.DynamicMock<IMailSettings>();

            this.mailingTemplateRepository = mocks.Stub<FileRepository>(string.Empty, Environment.CurrentDirectory);
            this.mailingRepository = mocks.Stub<FileRepository>(string.Empty, Environment.CurrentDirectory);

            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(repositoryService));
            Container.Kernel.Register(Component.For<ITemplateEngine>().Instance(this.templateEngine));
            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.globalSettings));
            Container.Kernel.Register(Component.For<IMailSettings>().Instance(this.mailSettings));
            this.file = CreateFile("Test Content");

        }


        [Test]
        public void CreateMessageFixture()
        {
            const string expectedBody = "Test Content";
            
            var template = new Template { TemplateFiles = new List<File> { new File { Path = "MailingTemplate.html" } } };
            
            var mailing = new Mailing { Name = "Mailing1", Subject = "Mailing Subject", Body = "Maling Body", Code = "Mailing1", Template = template };
            
            mailing.GetType().GetProperty("Id").SetValue(mailing, Guid.NewGuid(), null);

            using (mocks.Record())
            {
                Expect.Call(repositoryService.GetRepository(MailingModule.MailingRepository)).Return(mailingRepository);
                Expect.Call(repositoryService.GetRepository(NetworkModule.TemplateRepository)).Return(mailingTemplateRepository);
                Expect.Call(() => templateEngine.ApplyTemplate(string.Format("{0}{1}", mailingTemplateRepository.RootPath, "MailingTemplate.html"), string.Format("{0}{1}", mailingRepository.RootPath, string.Format("Mailing{0}.html", mailing.Id)),new List<TemplateFieldValue>())).IgnoreArguments();
                Expect.Call(mailingRepository.GetContent(string.Empty)).IgnoreArguments().Return(file);
                Expect.Call(globalSettings.AvailableCultures).Return(new [] {"es-ES"});
            }

            using (mocks.Playback())
            {

                MailingMessage.SetTemplateEngine(templateEngine);
                var result = new MailingMessage(mailing, string.Empty, string.Empty, string.Empty, null);

                Assert.AreEqual(expectedBody, result.Body);
                Assert.AreEqual(mailing.Subject, result.Subject);
            }
        }

        public static MemoryStream CreateFile(string content)
        {
            if (string.IsNullOrEmpty(content))
                return null;

            var m = new MemoryStream();
            var sw = new StreamWriter(m);
            sw.Write(content);
            sw.Flush();
            m.Flush();
            m.Position = 0;

            return m;
        }
    }
}
