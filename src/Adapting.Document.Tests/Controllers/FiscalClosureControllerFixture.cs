namespace Adapting.Document.Tests.Controllers
{
    using System;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Extensions;
    using Document.Controllers;
    using Document.Domain;
    using Document.Services;
    using Models.FiscalClosure;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Common.Util;

    [TestFixture]
    public class FiscalClosureControllerFixture : DocumentBaseControllerFixture
    {
        private FiscalClosureModel fiscalClosureFormModel;
        private FiscalClosureController controller;

        private IClosureService ClosureService;
        private IFolderService FolderService;
        private IUserService UserService;

        protected FileRepository CertRepository;
      
        
        [SetUp]
        public void FiscalClosureControllerFixtureSetup()
        {
            Container.Register(Component.For<FiscalClosureController>());

            ClosureService = Mocks.DynamicMock<IClosureService>();
            Container.Kernel.Register(Component.For<IClosureService>().Instance(ClosureService));

            FolderService = Mocks.DynamicMock<IFolderService>();
            Container.Kernel.Register(Component.For<IFolderService>().Instance(FolderService));

            UserService = Mocks.DynamicMock<IUserService>();
            Container.Kernel.Register(Component.For<IUserService>().Instance(UserService));

            RepositoryService = Mocks.DynamicMock<IRepositoryService>();
            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(RepositoryService));

            CertRepository = Mocks.Stub<FileRepository>(string.Empty, Environment.CurrentDirectory);
            
            SetupResult.For(RepositoryService.GetRepository(DocumentModule.CertRepository)).Return(CertRepository);

            SetupResult
                .For(ConfigurationServiceMock.GetConfigurationEntry(string.Empty, string.Empty))
                .IgnoreArguments()
                .Return(new ConfigurationEntry { Value = "1" });

            Mocks.Replay(ConfigurationServiceMock);

            controller = Container.Resolve<FiscalClosureController>();

            fiscalClosureFormModel = Mocks.DynamicMock<FiscalClosureModel>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

        }

        [Test]
        public void FiscalClosure_ReturnsSelectFoldersView()
        {

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var model = new FiscalClosureModel();
                var result = controller.FiscalClosure(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(result.ViewName, "SelectFolders");
                var resultmodel = result.ViewData.Model as FiscalClosureModel;
                Assert.IsNotNull(resultmodel);
                Assert.AreEqual(resultmodel.PageInfo.Title, string.Format("{0}, {1}", controller.Resource("Document, FiscalClosure"), controller.Resource("Document, SelectFolders")));
            }
        }

        [Test]
        public void SelectFolders_ValidModel_ReturnsConfirmationView()
        {

            using (Mocks.Record())
            {
                Expect.Call(() => fiscalClosureFormModel.ValidateSelecFolders(controller));
            }

            using (Mocks.Playback())
            {
                var result = controller.SelectFolders(fiscalClosureFormModel) as ViewResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(result.ViewName, "SelectCertificate");
                var model = result.ViewData.Model as FiscalClosureModel;
                Assert.IsNotNull(model);
                Assert.AreEqual(model.PageInfo.Title, string.Format("{0}, {1}", controller.Resource("Document, FiscalClosure"), controller.Resource("Document, SelectCertificate")));
            }
        }

        [Test]
        public void SelectFolders_InValidModel_ReturnsSelectFoldersView()
        {

            using (Mocks.Record())
            {
                Expect.Call(() => fiscalClosureFormModel.ValidateSelecFolders(controller)).WhenCalled(delegate { controller.ViewData.ModelState.AddModelError("error", "error"); });
            }

            using (Mocks.Playback())
            {
                var result = controller.SelectFolders(fiscalClosureFormModel) as ViewResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(result.ViewName, "SelectFolders");
                Assert.AreEqual(controller.TempData[MessageType.Error],controller.Resource("Messages, WrongDatas"));
                
                var model = result.ViewData.Model as FiscalClosureModel;
                Assert.IsNotNull(model);
                Assert.AreEqual(model.PageInfo.Title, string.Format("{0}, {1}", controller.Resource("Document, FiscalClosure"), controller.Resource("Document, SelectFolders")));
            }
        }

        [Test]
        public void SelectCertificate_ValidModel_ReturnsConfirmView()
        {

            using (Mocks.Record())
            {
                Expect.Call(() => fiscalClosureFormModel.ValidateSelectCertificate(controller));
            }

            using (Mocks.Playback())
            {
                var result = controller.SelectCertificate(fiscalClosureFormModel) as ViewResult;
                
                Assert.IsNotNull(result);
                Assert.AreEqual(result.ViewName, "Confirmation");
                var model = result.ViewData.Model as FiscalClosureModel;
                Assert.IsNotNull(model);
                Assert.AreEqual(model.PageInfo.Title, string.Format("{0}, {1}", controller.Resource("Document, FiscalClosure"), controller.Resource("Document, Confirmation")));
            }

        }

        [Test]
        public void SelectCertificate_InValidModel_ReturnsSelectCertificateView()
        {
            using (Mocks.Record())
            {
                Expect.Call(() => fiscalClosureFormModel.ValidateSelectCertificate(controller)).WhenCalled(delegate { controller.ViewData.ModelState.AddModelError("error","error");});
            }

            using (Mocks.Playback())
            {
                var result = controller.SelectCertificate(fiscalClosureFormModel) as ViewResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(result.ViewName, "SelectCertificate");
                var model = result.ViewData.Model as FiscalClosureModel;
                Assert.IsNotNull(model);
                Assert.AreEqual(model.PageInfo.Title, string.Format("{0}, {1}", controller.Resource("Document, FiscalClosure"), controller.Resource("Document, SelectCertificate")));
            }
        }

        [Test]
        public void Confirm_ValidModel_ReturnsRedirecToBrowser()
        {
            using (Mocks.Record())
            {
                string message;

                var fiscalClosureXml = new Document { Folder = new Folder { Code = "Folder1" } };

                Expect.Call(() => fiscalClosureFormModel.Validate(controller));
                Expect.Call(UserService.GetUser("user")).IgnoreArguments().Return(new User());
                Expect.Call(ClosureService.FiscalClosure(fiscalClosureFormModel.SelectedFolders, new User(),
                                                         string.Empty,
                                                         string.Empty, string.Empty, out message, out fiscalClosureXml))
                    .OutRef("", fiscalClosureXml)
                    .IgnoreArguments().Return(true);
            }

            using (Mocks.Playback())
            {
                var result = controller.Confirm(fiscalClosureFormModel) as RedirectToRouteResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(result.RouteValues["controller"],"Browser");
                Assert.AreEqual(result.RouteValues["action"], "Explore");
            }

        }
    }
}
