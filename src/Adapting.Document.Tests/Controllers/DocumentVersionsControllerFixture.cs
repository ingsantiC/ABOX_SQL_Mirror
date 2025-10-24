namespace Adapting.Document.Tests.Controllers
{
    using System;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Core.Web.Extensions;
    using Document.Controllers;
    using Document.Domain;
    using Models;
    using NUnit.Framework;

    public class DocumentVersionsControllerFixture : DocumentBaseControllerFixture
    {
        private DocumentVersionsController controller;

        [SetUp]
        public void DocumentVersionsControllerFixtureSetup()
        {
            Container.Register(Component.For<DocumentVersionsController>());

            controller = Container.Resolve<DocumentVersionsController>();
        }

        [Test]
        public void SaveDocumentVersionActionTest()
        {            
            var versionSerieId = Guid.NewGuid();

            var latestVersion = new Document()
            {
                VersionSerieId = versionSerieId,
                VersionLabel = "1.0",
                Folder = new Folder() { Code = "01", IsProtected = false}
            };

            var model = new VersionFormViewModel()
            {
                LatestVersion = latestVersion,
                VersionSerieId = versionSerieId,
                MajorVersion = true                
            };

            using (Mocks.Record())
            {                
                
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, NewOK"), "Mensaje esperado");
            }

            Mocks.VerifyAll();
        }
    }
}
