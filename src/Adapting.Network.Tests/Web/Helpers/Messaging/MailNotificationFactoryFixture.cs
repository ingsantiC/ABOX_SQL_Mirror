namespace Adapting.Network.Tests.Web.Helpers.Messaging
{
    using System;
    using System.IO;
    using Adapting.Core.Contents;
    using Adapting.Core.TestHelpers;
    using Adapting.Core.Web.Messaging;
    using Castle.MicroKernel.Registration;
    using Common.Messaging;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class MailNotificationFactoryFixture : ComplexTestBase
    {
        private ITemplateEngine engine;
        private IRepositoryService repositoryService;
        private FileRepository tempRepository;
        private FileRepository mailRepository;
        private IContentService contentsService;
        private MockRepository mock;
        private Stream file;

        [SetUp]
        public void Setup()
        {
            // Al ser una clase estatica puede que ya este mockeada en algún otro test, por eso la inicializamos a null
            MailNotificationFactory.TemplateService = null;

            mock = new MockRepository();
            engine = mock.DynamicMock<ITemplateEngine>();
            repositoryService = mock.DynamicMock<IRepositoryService>();
            tempRepository = mock.Stub<FileRepository>(string.Empty, string.Empty);
            mailRepository = mock.Stub<FileRepository>(string.Empty, string.Empty);

            contentsService = mock.DynamicMock<IContentService>();

            file = CreateFile("Test Content");

            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(repositoryService));
            Container.Kernel.Register(Component.For<IContentService>().Instance(contentsService));
            
            MailNotificationFactory.SetTemplateEngine(engine);

            SetupResult.For(tempRepository.GetContent(string.Empty)).IgnoreArguments().Return(file);
            SetupResult.For(repositoryService.GetRepository(FileRepository.TempRepository)).Return(tempRepository);
            SetupResult.For(repositoryService.GetRepository(NetworkModule.TemplateRepository)).Return(mailRepository);
        }   

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void GetMailBody_NullArguments_ReturnsExeption()
        {
            var result = MailNotificationFactory.GetMailBody(null,null,null,null);
        }

        [TearDown]
        public void TearDown()
        {
            this.mock = null;
            this.contentsService = null;
            this.tempRepository = null;
            this.engine = null;
            this.Locator = null;
        }

        private MemoryStream CreateFile(string content)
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
