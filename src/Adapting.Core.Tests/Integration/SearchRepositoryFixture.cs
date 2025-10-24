namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Adapting.Core.Search;

    [Category("NHibernate")]
    [TestFixture]
    public class SearchRepositoryFixture : CoreRepositoryFixtureBase
    {
        private IRepository<SavedSearch> savedSearchRepository;
        private IRepository<User> userRepository;
        private IRepository<UserType> userTypeRepository;
        private User user1;
        private SavedSearch entry1;

        protected override void Setup()
        {
            this.savedSearchRepository = ServiceLocator.Current.GetInstance<IRepository<SavedSearch>>();
            this.userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();
            this.userTypeRepository = ServiceLocator.Current.GetInstance<IRepository<UserType>>();
        }

        [Test]
        public void CanGetUpdateAndDeleteSearchEntryFixture()
        {

            var savedSearch = this.savedSearchRepository.Get(entry1.Id);

            Assert.IsNotNull(savedSearch);

            savedSearch.Name = "Test Search Modified";

            var savedSearchModified = this.savedSearchRepository.SaveOrUpdate(savedSearch);

            Assert.AreEqual(savedSearch.Name, savedSearchModified.Name);

            this.savedSearchRepository.Delete(savedSearchModified);

            var nullSearchEntry = this.savedSearchRepository.Get(entry1.Id);
            Assert.IsNull(nullSearchEntry);

            Assert.IsNotNull(this.userRepository.Get(user1.Id));
        }

        [Test]
        public void Test()
        {

            var allsavedSearches = this.savedSearchRepository.FindAll();

            var searches = from s in allsavedSearches where s.EntityName == "Test" select s;

            if (searches.Any())
            {
                var search = searches.FirstOrDefault();

                Assert.IsNotNull(search);
            }
        }


        protected override void CreateTestData()
        {
            var userTypeInternal = new UserType { Name = new CultureString("es-ES", "Interno"), Code = "EXT" };
            this.userTypeRepository.SaveOrUpdate(userTypeInternal);
            this.FlushAndEvict(userTypeInternal);

            user1 = new User
                        {
                            FirstName = "test",
                            UserName = "test",
                            Password = "test",
                            Salt = string.Empty,
                            Email = "test@test.com",
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.Now,
                            UserType = userTypeInternal,
                            Content = new UserContent { Code = "test" }
                        };

            this.userRepository.SaveOrUpdate(user1);
            this.FlushAndEvict(user1);

            entry1 = new SavedSearch
                         {
                             Name = "Test Search",
                             EntityName = "Test",
                             ModuleName = "Test",
                             SearchUrl = "?module=Test&update=false&entity=Test&value_DateCreated=18%2F02%2F2010&operator_DateModified=greater&value_DateModified=21%2F02%2F2010",
                             User = user1,
                             DateCreated = DateTime.Now,
                             DateModified = DateTime.Now
                         };

            this.savedSearchRepository.SaveOrUpdate(entry1);
            this.FlushAndEvict(entry1);
        }
    }
}
