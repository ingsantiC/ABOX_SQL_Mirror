using Adapting.Network.Services;
using MvcContrib.Pagination;

namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Search;
    using Adapting.Core.TestHelpers.Web;
    using Castle.MicroKernel.Registration;
    using Common.Providers;
    using Models;
    using Network.Web.Controllers;
    using Network.Web.Models;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class SearchControllerFixture : NetworkBaseControllerFixture
    {
        private SearchController controller;
        private IPrincipal _principal;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<SearchController>());

            controller = Container.Resolve<SearchController>();

            _principal = new GenericPrincipal(new GenericIdentity("test1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = _principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();

            EntityRegistry.AddDictionary(KnowTypes.KnownTypes.ToString());

            EntityRegistry.AddType("user", NetworkModule.ModuleName, typeof(User));
        }

        [Test]
        public void CanSearchUsersWithQuery()
        {
            using (Mocks.Record())
            {
                var a = 
                //SearchServiceMock.Expect(x => x.Search<User>("(*test*)", true)).Return(new List<User> { new User() });
                SearchServiceMock.Expect(x => x.SearchPaginated<User>("(*test*)", true, _principal, 1, 10)).Return(new CustomPagination<User>(new List<User>() { new User() }, 1, 10, 1));
                Expect.Call(SearchServiceMock.FindAllViewSavedSearches(null)).IgnoreArguments().Return(new List<SavedSearch>());
            }

            using (Mocks.Playback())
            {
                var res = controller.Search("user", "test", true, 1, 10, "Core", null);
                var resultView = res as ViewResult;
                if (resultView != null)
                {
                    var model = resultView.ViewData.Model as GlobalSearchResultsModel;

                    Assert.IsNotNull(model);

                    var userResult = model.SearchResultModels[0] as SearchResultsModel<User, Guid>;

                    Assert.IsNotNull(userResult);

                    Assert.AreEqual(userResult.PagedItems.TotalItems, 1);
                }
                else
                {
                    var result = res as RedirectToRouteResult;
                    Assert.IsNotNull(result);
                }
            }
        }

        [Test]
        public void EmptyAdvancedSearchFixture()
        {
            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var model = new SearchFormViewModel();
                var result = controller.AdvancedSearch(model) as ViewResult;

                Assert.That(result.ViewName == "Edit");
                Assert.That(result.ViewData.Model.GetType() == typeof(SearchFormViewModel));
                Assert.That(((SearchFormViewModel)result.ViewData.Model).Operators.ContainsKey("And"));
                Assert.That(((SearchFormViewModel)result.ViewData.Model).Operators.ContainsKey("Or"));
            }
        }

        [Test]
        public void GetsExceptionWithUnknownType()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => controller.Search("xxx", "test", true, 1, 10,"Core", null));
            }
        }
    }
}
