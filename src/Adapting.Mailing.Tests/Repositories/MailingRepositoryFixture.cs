namespace Adapting.Mailing.Tests.Repositories
{
    using System;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.Membership;
    using Core.TestHelpers;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using System.Collections.Generic;

    [TestFixture]
    [Category("NHibernate")]
    public class MailingRepositoryFixture : RepositoryFixtureBase
    {
        private IRepository<User> userRepository;
        private IRepository<Organization> organizationRepository;
        private IRepository<UserType> userTypeRepository;
        private IRepository<Role> rolesRepository;
        private IRepository<Mailing> mailingRepository;
        private IRepository<MailList> mailListRepository;
        private IRepository<MailingContentRelation> mailingContentRelationRepository;

        private Mailing mailing1;
        private MailList mailList1;
        private User user, user1;
        private UserType usertype1, userType2;
        private Role role1, role2;
        private Organization organization1, organization2;


        protected override void Setup()
        {
            this.userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();
            this.rolesRepository = ServiceLocator.Current.GetInstance<IRepository<Role>>();
            this.userTypeRepository = ServiceLocator.Current.GetInstance<IRepository<UserType>>();
            this.organizationRepository = ServiceLocator.Current.GetInstance<IRepository<Organization>>();
            this.mailingRepository = ServiceLocator.Current.GetInstance<IRepository<Mailing>>();
            this.mailListRepository = ServiceLocator.Current.GetInstance<IRepository<MailList>>();
            this.mailingContentRelationRepository =ServiceLocator.Current.GetInstance<IRepository<MailingContentRelation>>();

        }

        [Test]
        public void CreateMailingFixture()
        {
            var allMailings = this.mailingRepository.FindAll().Count();

            var mailing = new Mailing { Code = "12345", Name = "Mailing2", Body = "Mailing Body 2", Subject = "Mailing Subject 2" };

            this.mailingRepository.SaveOrUpdate(mailing);
            this.FlushAndEvict(mailing);

            Assert.AreEqual(this.mailingRepository.FindAll().Count(), allMailings + 1);

        }

        [Test]
        public void CanGetUpdateAndDeleteMailing()
        {
            var allMailings = this.mailingRepository.FindAll().Count();

            var mailing = this.mailingRepository.Get(mailing1.Id);
            Assert.AreNotEqual(mailing, null);

            mailing.Subject = "Subject Modified";
            this.mailingRepository.SaveOrUpdate(mailing);

            var mailingModified = this.mailingRepository.Get(mailing1.Id);
            Assert.AreEqual(mailingModified.Subject, "Subject Modified");

            this.mailingRepository.Delete(mailingModified);
            Assert.AreEqual(this.mailingRepository.FindAll().Count(), allMailings - 1);

        }

        [Test]
        public void CanCreateMailListFixture()
        {
            var allMailList = this.mailListRepository.FindAll().Count();

            var mailList = new MailList();
            this.mailListRepository.SaveOrUpdate(mailList);

            Assert.AreEqual(this.mailListRepository.FindAll().ToList().Count, allMailList + 1);
            
        }

        [Test]
        public void CanGetUpdateAndDeleteMailListFixture()
        {
            var allMailList = this.mailListRepository.FindAll().Count();

            var mailList = this.mailListRepository.Get(mailList1.Id);
            Assert.AreNotEqual(mailList, null);

            mailList.Users = new List<User> { user, user1 };
            mailList.Roles = new List<Role> { role1, role2 };
            mailList.UserTypes = new List<UserType> { usertype1, userType2 };
            mailList.Organizations = new List<Organization> { organization1, organization2 };

            var mailListModified = this.mailListRepository.SaveOrUpdate(mailList);

            Assert.Contains(user1, mailListModified.Users.ToList());
            Assert.Contains(role1, mailListModified.Roles.ToList());
            Assert.Contains(userType2, mailListModified.UserTypes.ToList());
            Assert.Contains(organization1, mailListModified.Organizations.ToList());

        }

        [Test]
        public void CanAddAndRemoveRelatedContentFixture()
        {
            var mailing = this.mailingRepository.Get(mailing1.Id);

            var mailing2 = new Mailing { Code = "12345", Name = "Mailing3", Body = "Mailing Body 3", Subject = "Mailing Subject 3" };

            this.mailingRepository.SaveOrUpdate(mailing2);
            this.FlushAndEvict(mailing2);

            var mailing3 = new Mailing { Code = "12345", Name = "Mailing3", Body = "Mailing Body 3", Subject = "Mailing Subject 3" };

            this.mailingRepository.SaveOrUpdate(mailing3);
            this.FlushAndEvict(mailing3);

            var mailingRelation = new MailingContentRelation
                                      {Area = MailingArea.Highlights, Target = mailing2, Position = 1};

            
            var mailingRelation1 = new MailingContentRelation
                                       {Area = MailingArea.Contents1, Target = mailing3, Position = 2};

            mailing.AddRelatedContent(mailingRelation);

            this.mailingContentRelationRepository.SaveOrUpdate(mailingRelation);

            mailing.AddRelatedContent(mailingRelation1);
            this.mailingContentRelationRepository.SaveOrUpdate(mailingRelation1);

            this.mailingRepository.SaveOrUpdate(mailing);

            var resultMailing = this.mailingRepository.Get(mailing1.Id);

            Assert.AreEqual(2,resultMailing.RelatedContents.Count);

            Assert.Contains(mailing2,resultMailing.RelatedContents.ToList());
            Assert.Contains(mailing3, resultMailing.RelatedContents.ToList());
        }


        protected override void CreateTestData()
        {
            usertype1 = new UserType { Name = new CultureString("es", "Internos"), Code = "Int" };
            this.userTypeRepository.SaveOrUpdate(usertype1);
            this.FlushAndEvict(usertype1);

            userType2 = new UserType { Name = new CultureString("es", "Externos"), Code = "Ext" };
            this.userTypeRepository.SaveOrUpdate(userType2);
            this.FlushAndEvict(userType2);


            user = new User
                       {
                           FirstName = "test",
                           UserName = "test",
                           Password = "test",
                           Salt = string.Empty,
                           Email = "test@test.com",
                           DateCreated = DateTime.Now,
                           DateModified = DateTime.Now,
                           UserType = usertype1,
                           Content = new UserContent {Code = "test"}
                       };

            this.userRepository.SaveOrUpdate(user);
            this.FlushAndEvict(user);

            user1 = new User
                        {
                            FirstName = "test1",
                            UserName = "test1",
                            Password = "test1",
                            Salt = string.Empty,
                            Email = "test@test.com",
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.Now,
                            UserType = userType2,
                            Content = new UserContent {Code = "test1"}
                        };

            this.userRepository.SaveOrUpdate(user1);
            this.FlushAndEvict(user1);

            role1 = new Role { Code = "emp", Name = "Empleado" };
            this.rolesRepository.SaveOrUpdate(role1);
            this.FlushAndEvict(role1);

            role2 = new Role { Code = "cli", Name = "Cliente" };
            this.rolesRepository.SaveOrUpdate(role2);
            this.FlushAndEvict(role2);

            organization1 = new Organization
                                {Name = "Organization1", Content = new OrganizationContent {Code = "org1"}};
            this.organizationRepository.SaveOrUpdate(organization1);
            this.FlushAndEvict(organization1);

            organization2 = new Organization
                                {Name = "Organization2", Content = new OrganizationContent {Code = "org2"}};
            this.organizationRepository.SaveOrUpdate(organization2);
            this.FlushAndEvict(organization2);

            mailing1 = new Mailing { Code = "1234", Name = "Mailing1", Body = "Mailing Body", Subject = "Mailing Subject" };

            this.mailingRepository.SaveOrUpdate(mailing1);
            this.FlushAndEvict(mailing1);

            mailList1 = new MailList();
            this.mailListRepository.SaveOrUpdate(mailList1);
            this.FlushAndEvict(mailList1);
        }
    }
}
