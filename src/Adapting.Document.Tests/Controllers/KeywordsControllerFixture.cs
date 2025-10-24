namespace Adapting.Document.Tests.Controllers
{
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Core.Web.Extensions;
    using Document.Controllers;
    using Document.Domain;
    using Models;
    using NUnit.Framework;
    using System;
    using System.Web.Routing;

    [TestFixture]
    public class KeywordsControllerFixture : DocumentBaseControllerFixture
    {
        private KeywordsController controller;

        [SetUp]
        public void KeywordsFixtureSetup()
        {
            Container.Register(Component.For<KeywordsController>());
            controller = Container.Resolve<KeywordsController>();
            Builder.InitializeController(controller);
            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, new RouteData()), new RouteCollection());
        }

        [Test]
        public void CreateKeywordsFixture()
        {
            var keyword1 = DocumentService.GetKeyword(new Guid());
            
            var model = new KeywordFormViewModel
                            {                                
                                Item = keyword1
                            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model);
                Assert.IsNotNull(result, "Resultado no esperado");
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, NewOK"), "Mensaje no esperado");
            }
        }

        [Test]
        public void EditKeywordsFixture()
        {
            Keyword keyword1 = DocumentService.GetKeyword(new Guid());

            var model = new KeywordFormViewModel
            {
                Item = keyword1
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;
                Assert.AreEqual(result.ViewName, "Edit");
                Assert.That(controller.ViewData.Model, Is.TypeOf(typeof(KeywordFormViewModel)));
            }
        }
    }
}
