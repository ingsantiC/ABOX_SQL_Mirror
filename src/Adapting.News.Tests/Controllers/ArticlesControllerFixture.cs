namespace Adapting.News.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;

    using Adapting.Core.Contents;

    using Castle.MicroKernel.Registration;
    using Core.Application;
    using Core.Portal;
    using Core.TestHelpers.Web;
    using Core.Web.Settings;
    using Network.Services;
    using News.Controllers;
    using Domain;
    using Models;
    using Core.Membership;
    using Core.Web.Models;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class ArticlesControllerFixture : NewsBaseControllerFixture
    {
        private ArticlesController Controller;
        private ISessionContainer SessionContainer;

        private INewsSettings NewsSettings { get; set; }

        private IContentService ContentsService { get; set; }

        private IAuthenticationService AuthenticationService { get; set; }
        private ISiteService SiteService { get; set; }
        private new IUserService UserService { get; set; }

        [SetUp]
        public void ArticlesControllerFixtureSetup()
        {
            ContentsService = Mocks.DynamicMock<IContentService>();
            NewsSettings = Mocks.StrictMock<INewsSettings>();
            SessionContainer = Mocks.DynamicMock<ISessionContainer>();
            AuthenticationService = Mocks.DynamicMock<IAuthenticationService>();
            SiteService = Mocks.DynamicMock<ISiteService>();
            UserService = Mocks.DynamicMock<IUserService>();

            Container.Kernel.Register(Component.For<IContentService>().Instance(ContentsService));
            Container.Kernel.Register(Component.For<INewsSettings>().Instance(this.NewsSettings));
            Container.Kernel.Register(Component.For<ISessionContainer>().Instance(this.SessionContainer));

            Container.Kernel.Register(Component.For<IAuthenticationService>().Instance(AuthenticationService));

            Container.Kernel.Register(Component.For<IUserService>().Instance(UserService));
            Container.Kernel.Register(Component.For<ISiteService>().Instance(SiteService));

            Container.Register(Component.For<ArticlesController>());

            Controller = Container.Resolve<ArticlesController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(Controller);

            Controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewArticleActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(CategoryService.FindAllCategories<Category>()).IgnoreArguments().Return(new List<Category>().AsQueryable());
                Expect.Call(NewsSettings.HasArticleTypes).IgnoreArguments().Return(false);
            }

            using (Mocks.Playback())
            {
                var result = Controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(ArticleFormViewModel)));
            }
        }

        [Test]
        public void LastArticlesActionTest()
        {
            IList<Article> expected = NewsService.FindAllArticles();
            
            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = Controller.LastArticles(Guid.Empty, 3) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("LastArticles"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(ArticleListViewModel)));
                Assert.That((result.ViewData.Model as ArticleListViewModel).Items, Is.EqualTo(expected));
            }
        }

        [Test]
        public void ListArticleActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(CategoryService.FindAllCategories<Category>()).IgnoreArguments().Return(new List<Category>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = Controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(ArticleListViewModel)));
            }
        }
    }    
}
