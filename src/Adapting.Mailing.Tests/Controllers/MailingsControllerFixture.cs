namespace Adapting.Mailing.Tests.Controllers
{
    using System;
    using System.Security.Principal;
    using System.Web.Mvc;

    using Adapting.Core.Portal;
    using Adapting.Core.Web.Helpers;

    using Castle.MicroKernel.Registration;
    using Common.Messaging;
    using Core.TestHelpers.Web;
    using Core.Web.Settings;
    using Mailing.Controllers;
    using Mailing.Messaging;
    using Mailing.Services;
    using Models;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Domain;
    using System.Collections.Generic;

    public class MailingsControllerFixture : BaseControllerFixture
    {
        
        private MailingsController controller;

        private IMessagingService messagingService;

        private IMailingService mailingService;        

        private MailingFormViewModel model;

        private IMultipleAddress addresses;

        private IList<ISingleAddress> sentAddresses;

        private ISingleAddress address1, address2;

        private IMessageData message;

        private IMailSettings MailSettings { get; set; }

        private ISiteService SiteService { get; set; }

        protected override void AddLocalServices(Castle.Windsor.IWindsorContainer container)
        {
            
            base.AddLocalServices(container);

            this.messagingService = Mocks.DynamicMock<IMessagingService>();
            this.mailingService = Mocks.DynamicMock<IMailingService>();
            this.MailSettings = Mocks.DynamicMock<IMailSettings>();
            this.SiteService = Mocks.DynamicMock<ISiteService>();

            container.Kernel.Register(Component.For<IMailingService>().Instance(this.mailingService));
            container.Kernel.Register(Component.For<IMessagingService>().Instance(this.messagingService));
            container.Kernel.Register(Component.For<IMailSettings>().Instance(this.MailSettings));
            container.Kernel.Register(Component.For<ISiteService>().Instance(this.SiteService));
        }

        [SetUp]
        public void MailingsControllerFixtureSetup()
        {
            this.addresses = Mocks.DynamicMock<IMultipleAddress>();
            this.address1 = Mocks.DynamicMock<ISingleAddress>();
            this.address2 = Mocks.DynamicMock<ISingleAddress>();
            this.message = Mocks.DynamicMock<IMessageData>();

            Container.Register(Component.For<MailingsController>());

            Mocks.Replay(ConfigurationServiceMock);

            var urlHelper = WebTestHelpers.CreateUrlHelper(new ViewDataDictionary());
            controller = Container.Resolve<MailingsController>();
            controller.Url = urlHelper;

            var principal = new GenericPrincipal(new GenericIdentity("user1"), null);

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void Send_ValidModel_ReturnsRedirecToList()
        {
            model = new MailingFormViewModel();
            var mailingId = Guid.NewGuid();
            model.Id = mailingId;
            var mailing = new Mailing { Name = "Mailing", Code = "12334", Subject = "subject", Body = "body" };
            var mailList = new MailList { NotRegisteredMails = new List<string> { "d.hernandez@adapting.com","g.correo@dominio.com" } };
            mailing.SetMailList(mailList);
            this.addresses = new MailingAddress(mailList);

            var defaultSiteView = new SiteView() { Domain = "admin" };
            bool isSuccess;
            using (Mocks.Record())
            {
                //Expect.Call(this.sentAddresses).Return(new List<ISingleAddress>() { this.address1, this.address2 });
                Expect.Call(this.mailingService.GetMailing(mailingId)).Return(mailing);

                Expect.Call(this.mailingService.GetAddresses(mailing.MailList)).Return(addresses);

                //verificar esta linea Expect.Call(SiteService.GetDefaultSiteView()).Return(defaultSiteView);

                Expect.Call(this.mailingService.CreateMessage(this.controller,mailing, string.Empty, string.Empty,string.Empty,controller.User)).IgnoreArguments().Return(this.message).Repeat.Twice();

                Expect.Call(this.messagingService.Send(this.address1, this.address2, this.message, out isSuccess)).IgnoreArguments().Return(new TransportSendResult("default"){IsSuccess = true}).OutRef(true).Repeat.Twice();

                Expect.Call(this.mailingService.SetMailingAsSent(mailing, this.sentAddresses, new List<ISingleAddress>(),string.Empty)).IgnoreArguments().Return(mailing);
            }

            using (Mocks.Playback())
            {
                var result = controller.Send(model) as RedirectToRouteResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(result.RouteValues["action"].ToString(), "List");
            }
        }
    }
}
