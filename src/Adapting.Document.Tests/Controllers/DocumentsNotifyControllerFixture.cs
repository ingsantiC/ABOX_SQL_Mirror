namespace Adapting.Document.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Messaging;
    using Core.Contents;
    using Core.Membership;
    using Core.Portal;
    using Core.Template;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Document.Controllers;
    using Document.Domain;
    using Document.Services;
    using Models;
    using Network;
    using Network.Domain.Messaging;
    using NUnit.Framework;
    using Rhino.Mocks;


    [TestFixture]
    public class DocumentsNotifyControllerFixture : BaseControllerFixture
    {
        private IDocumentService DocumentService;
        private IUserService UserService;
        private IMessagingService messagingService { get; set; }
        private DocumentsController DocumentController;
        private IMailSettings MailSettings { get; set; }
        private ITemplateService TemplateService { get; set; }
        private FileRepository mailRepository;
        private ISiteService SiteService { get; set; }


        [SetUp]
        public void SetupFixture()
        {
            DocumentService = Mocks.DynamicMock<IDocumentService>();
            UserService = Mocks.DynamicMock<IUserService>();
            messagingService = Mocks.DynamicMock<IMessagingService>();
            TemplateService = Mocks.DynamicMock<ITemplateService>();
            RepositoryService = Mocks.DynamicMock<IRepositoryService>();
            SiteService = Mocks.DynamicMock<ISiteService>();
            MailSettings = Mocks.DynamicMock<IMailSettings>();
            mailRepository = Mocks.Stub<FileRepository>(string.Empty, string.Empty);

            Container.Kernel.Register(Component.For<IMailSettings>().Instance(MailSettings));
            Container.Kernel.Register(Component.For<IDocumentService>().Instance(DocumentService));
            Container.Kernel.Register(Component.For<IUserService>().Instance(UserService));
            Container.Kernel.Register(Component.For<IMessagingService>().Instance(messagingService));
            Container.Kernel.Register(Component.For<ITemplateService>().Instance(TemplateService));
            Container.Kernel.Register(Component.For<ISiteService>().Instance(SiteService));
            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(RepositoryService));

            SetupResult.For(RepositoryService.GetRepository(NetworkModule.TemplateRepository)).Return(mailRepository);

            Container.Register(Component.For<DocumentsController>());

            DocumentController = Container.Resolve<DocumentsController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });
            
            Builder.HttpContext.User = principal;
            
            Builder.InitializeController(DocumentController);
        }

        [Test]
        public void SendNotification_ValidModel_ReturnsSuccess()
        {
            var model = new DocumentNotifyFormViewModel { Id = Guid.NewGuid() };
            var document = new Document { Title = new CultureString("es-Es", "Titulo") };

            model.Subject = "Envío de notificación";
            model.Recipients = new List<User> { new User { Email = "test@adapting.com" } };
            model.Message = new MailMessageData("Test", "Testing 1, 2, 3");

            model.DocumentsToNotify = new List<Document>() { document };

            bool issuccess;

            using (Mocks.Record())
            {
                SetupResult.For(GlobalSettings.SiteViewMode).Return("domain");
                Expect.Call(UserService.GetUser("sender")).IgnoreArguments().Return(new User {UserName = "sender"});

                Expect.Call(messagingService.Send(new MailAddress("test", "test"), model.RecipientsMails, model.Message, out issuccess)).IgnoreArguments().Return(new TransportSendResult("default"){IsSuccess = true}).OutRef(true);
                
                Expect.Call(TemplateService.GetDefaultTemplateByEntity(TemplateEntity.Notify)).Return(new Template{TemplateFiles = new List<File>()});
                
                DocumentController.HttpContext.Request.BackToRecord(BackToRecordOptions.None);
                Expect.Call(DocumentController.HttpContext.Request.Url).Return(new Uri("http://www.adapting.com")).
                    Repeat.Any();
                
                Expect.Call(SiteViewHelpers.GetDefaultSiteView()).Return(new SiteView {DefaultLanguage = "es-ES"});

                DocumentController.HttpContext.Request.Replay();
            }

            using (Mocks.Playback())
            {
                var result = DocumentController.SendNotification(model,NotificationType.Notify) as RedirectToRouteResult;

                Assert.NotNull(result);
                Assert.AreEqual(DocumentController.TempData["success"],
                                DocumentController.Resource("Document, SuccessNotify"));
            }
        }

    }
}
