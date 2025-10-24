namespace Adapting.Document.Tests.Controllers
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Template;
    using Network;
    using Network.Controllers;
    using Network.Models.Template;
    using NUnit.Framework;
    using Core.Web.Extensions;
    using Rhino.Mocks;
    using Component = Castle.MicroKernel.Registration.Component;
    using System.Web.Routing;

    [TestFixture]
    public class TemplateControllerFixture : DocumentBaseControllerFixture
    {
        private TemplatesController controller;
        private ITemplateService TemplateService;
        private FileRepository templateRepository;

        [SetUp]
        public void TemplatesFixtureSetup()
        {
            TemplateService = Mocks.DynamicMock<ITemplateService>();
            RepositoryService = Mocks.DynamicMock<IRepositoryService>();

            templateRepository = Mocks.Stub<FileRepository>(string.Empty, string.Empty);

            Container.Kernel.Register(Component.For<ITemplateService>().Instance(TemplateService));
            Container.Register(Component.For<TemplatesController>());
            
            controller = Container.Resolve<TemplatesController>();
            Builder.InitializeController(controller);

            controller.RepositoryService = RepositoryService;

            SetupResult.For(RepositoryService.GetRepository(NetworkModule.TemplateRepository)).Return(templateRepository);

            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, new RouteData()), new RouteCollection());
        }

        [Test]
        public void CreateTemplateFixture()
        {
            var template1 = new Template
                                {
                                    Name = "template 1",
                                    Entity = TemplateEntity.Form,
                                    TemplateType = TemplateType.Content,
                                    TemplateFiles = new List<File>{new File
                                                       {
                                                           Path = "template.docx",
                                                           Language = "es-ES"
                                                       }}
            };


            var model = new TemplateFormViewModel
            {
                Item = template1,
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
        public void EditTemplateFixture()
        {
            var template1 = new Template
            {
                Name = "template 1",
                Entity = TemplateEntity.Form,
                TemplateFiles = new List<File>{new File
                {
                    Path = "template.docx",
                    Language="es_ES"
                }
                }
            };

            var model = new TemplateFormViewModel
            {
                Item = template1
            };

            using (Mocks.Record())
            {
                Expect.Call(TemplateService.GetTemplate(model.Id)).IgnoreArguments().Return(template1);
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;
                Assert.AreEqual(result.ViewName, "Edit");
                Assert.That(controller.ViewData.Model, Is.TypeOf(typeof(TemplateFormViewModel)));
            }
        }

    }
}
