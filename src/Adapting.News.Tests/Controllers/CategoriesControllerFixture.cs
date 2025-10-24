namespace Adapting.News.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;

    using Adapting.Core.Contents;

    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Core.Membership;
    using Network.Models.Contents;
    using News.Controllers;
    using Domain;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class CategoriesControllerFixture : NewsBaseControllerFixture
    {
        private CategoriesController controller;

        private IContentService ContentsService { get; set; }

        [SetUp]
        public void SetupFixture()
        {
            ContentsService = Mocks.DynamicMock<IContentService>();

            Container.Kernel.Register(Component.For<IContentService>().Instance(ContentsService));

            Container.Register(Component.For<CategoriesController>());

            controller = Container.Resolve<CategoriesController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewCategoryActionTest()
        {
            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(StaticContentCategoryFormViewModel)));
            }
        }

        [Test]
        public void EditCategoryActionTest()
        {
            var model = new StaticContentCategoryFormViewModel
            {
                Id = Guid.NewGuid()
            };

            using (Mocks.Record())
            {
                Expect.Call(CategoryService.GetCategory(new Guid())).IgnoreArguments().Return(category1);
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(StaticContentCategoryFormViewModel)));
                Assert.That((result.ViewData.Model as StaticContentCategoryFormViewModel).Item.Title.SingleString, Is.EqualTo("Categoría 1"));
            }
        }

        [Test]
        public void SaveNewCategoryActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new StaticContentCategoryFormViewModel
            {
                Id = guid,
                Item = new Category { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Cat 1</value></string>"), Code = "Exp-09-00001" }
            };

            using (Mocks.Record())
            {
                Expect.Call(CategoryService.GetCategory(new Guid())).IgnoreArguments().Return(category1);
                Expect.Call(CategoryService.GetRootCategory<Category>()).IgnoreArguments().Return(category2);
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }
        

        [Test]
        public void DeleteCategoryTest()
        {
            var guid = Guid.NewGuid();

            var model = new StaticContentCategoryFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(CategoryService.GetCategory(new Guid())).IgnoreArguments().Return(category1);
            }

            using (Mocks.Playback())
            {
                var result = controller.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowCategoryActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new StaticContentCategoryFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(CategoryService.GetCategory(new Guid())).IgnoreArguments().Return(category1);
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(StaticContentCategoryFormViewModel)));
                Assert.That((result.ViewData.Model as StaticContentCategoryFormViewModel).Item.Title.SingleString, Is.EqualTo("Categoría 1"));
            }
        }

        [Test]
        public void ListCaseFoldersActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(CategoryService.FindAllCategories<Category>()).IgnoreArguments().Return(new List<Category>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(StaticContentCategoryListViewModel)));
                Assert.That((result.ViewData.Model as StaticContentCategoryListViewModel).Items.Count(), Is.EqualTo(CategoryService.FindAllCategories<Category>().Count()));
            }
        }
    }
}

