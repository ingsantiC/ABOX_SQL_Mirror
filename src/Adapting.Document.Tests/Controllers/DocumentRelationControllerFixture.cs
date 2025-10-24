namespace Adapting.Document.Tests.Controllers
{
    using System.Collections.Generic;
    using System.Security.Principal;
    using Castle.MicroKernel.Registration;
    using Common.Util;
    using Core.Application;
    using Core.Membership;
    using Core.Metadata;
    using Core.Portal;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Document.Domain;
    using Models;
    using NUnit.Framework;
    using Document.Controllers;
    using System.Web.Mvc;
    using Core.Contents;
    using Network.Services;
    using Rhino.Mocks;
    using System.Web.Routing;

    public class DocumentRelationControllerFixture : DocumentBaseControllerFixture
    {
        private DocumentRelationsController controller;
        private IContentService ContentsServiceMock;
        private IWorkflowService workflowService;
        private IDocumentSettings DocumentSettings { get; set; }
        private IAuthenticationService AuthenticationService { get; set; }
        private ISiteService SiteService { get; set; }
        private IUserService UserService { get; set; }

        [SetUp]
        public void DocumentRelationFixtureSetup()
        {
            DocumentSettings = Mocks.DynamicMock<IDocumentSettings>();
            workflowService = Mocks.DynamicMock<IWorkflowService>();
            AuthenticationService = Mocks.DynamicMock<IAuthenticationService>();
            SiteService = Mocks.DynamicMock<ISiteService>();
            UserService = Mocks.DynamicMock<IUserService>();

            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(workflowService));
            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(DocumentSettings));
            Container.Kernel.Register(Component.For<IAuthenticationService>().Instance(AuthenticationService));

            Container.Kernel.Register(Component.For<IUserService>().Instance(UserService));
            Container.Kernel.Register(Component.For<ISiteService>().Instance(SiteService));

            CustomFieldService = Mocks.DynamicMock<ICustomFieldService>();
            Container.Kernel.Register(Component.For<ICustomFieldService>().Instance(CustomFieldService));
            
            ContentsServiceMock = Mocks.StrictMock<IContentService>();
            Container.Kernel.Register(Component.For<IContentService>().Instance(ContentsServiceMock));

            Container.Register(Component.For<DocumentRelationsController>());

            controller = Container.Resolve<DocumentRelationsController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), null);

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, new RouteData()), new RouteCollection());

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void Can_Create_Unidirectional_DocumentRelation()
        {
            var source = DocumentService.GetDocument("01.02.23432");
            var target1 = DocumentService.GetDocument("01.02.22548");
            var target2 = DocumentService.GetDocument("01.02.22549");

            var model = new DocumentRelationFormViewModel
                            {
                                Item = new ContentRelation
                                           {                                               
                                               Source = source
                                           },
                                Targets = new List<Document> { target1, target2 }
                            };

            var expectedRelation1 = new ContentRelation {Source = source, Target = target1};
            var expectedRelation2 = new ContentRelation {Source = source, Target = target2};

            using (Mocks.Record())
            {
                Expect.Call(ContentsServiceMock.FindAllContentRelations(source)).Return(new List<ContentRelation>()).Repeat.Twice();
                Expect.Call(ContentsServiceMock.SaveContentRelation(model.Item)).IgnoreArguments().Return(expectedRelation1);
                Expect.Call(ContentsServiceMock.SaveContentRelation(model.Item)).IgnoreArguments().Return(expectedRelation2);
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;
                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData[MessageType.Success], controller.Resource("Document, NewRelationMessage"), "Mensaje esperado");                
            }
        }

        [Test]
        public void Can_Create_Bidirectional_DocumentRelation()
        {
            var source = DocumentService.GetDocument("01.02.23432");
            var target1 = DocumentService.GetDocument("01.02.22548");
            var target2 = DocumentService.GetDocument("01.02.22549");

            var model = new DocumentRelationFormViewModel
            {
                Item = new ContentRelation
                {
                    Source = source
                },
                Targets = new List<Document> { target1, target2 },
                Bidirectional = true
            };

            var expectedRelation1 = new ContentRelation { Source = source, Target = target1 };
            var expectedRelation2 = new ContentRelation { Source = source, Target = target2 };
            var expectedRelation3 = new ContentRelation { Source = target1, Target = source };
            var expectedRelation4 = new ContentRelation { Source = target2, Target = source };

            using (Mocks.Record())
            {
                Expect.Call(ContentsServiceMock.FindAllContentRelations(source)).Return(new List<ContentRelation>()).Repeat.Twice();
                Expect.Call(ContentsServiceMock.SaveContentRelation(model.Item)).IgnoreArguments().Return(expectedRelation1);                
                Expect.Call(ContentsServiceMock.SaveContentRelation(model.Item)).IgnoreArguments().Return(expectedRelation2);
                Expect.Call(ContentsServiceMock.FindAllContentRelations(target1)).Return(new List<ContentRelation>());
                Expect.Call(ContentsServiceMock.FindAllContentRelations(target2)).Return(new List<ContentRelation>());
                Expect.Call(ContentsServiceMock.SaveContentRelation(model.Item)).IgnoreArguments().Return(expectedRelation3);
                Expect.Call(ContentsServiceMock.SaveContentRelation(model.Item)).IgnoreArguments().Return(expectedRelation4);
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;
                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Document, NewRelationMessage"), "Mensaje esperado");
            }
        }

        [Test]
        public void ListDocumentRelationActionTest()
        {
            var source = DocumentService.GetDocument("01.02.23432");
            var target1 = DocumentService.GetDocument("01.02.22548");
            var target2 = DocumentService.GetDocument("01.02.22549");

            var contentRelation1 = new ContentRelation {Source = source, Target = target1};
            var contentRelation2 = new ContentRelation {Source = source, Target = target2};

            var contentRelations = new List<ContentRelation> {contentRelation1, contentRelation2};

            using (Mocks.Record())
            {
                Expect.Call(() => ContentsServiceMock.BeforeShowFormRelatedActionsEvent(typeof(Document), null)).IgnoreArguments();
                Expect.Call(ContentsServiceMock.HasBidirectionalRelation(source, target1)).IgnoreArguments().Return(false).Repeat.Times(3);
                Expect.Call(ContentsServiceMock.FindAllContentRelations(source)).IgnoreArguments().Return(contentRelations);
                Expect.Call(DocumentSettings.HasDocumentWorkflow).IgnoreArguments().Return(false);
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo {Page = 1, PageSize = 10}) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(DocumentRelationListViewModel)));
                //Assert.That((result.ViewData.Model as DocumentRelationListViewModel).Items.ToList(), Is.EqualTo(ContentsService.FindAllContentRelations(null)));
            }
        }
    }
}
