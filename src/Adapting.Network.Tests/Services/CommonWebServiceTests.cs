namespace Adapting.Network.Tests.Services
{
    using System.Collections.Generic;
    using System.Security.Authentication;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Metadata;
    using Adapting.Core.Web.Settings;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Messaging;
    using Common.Windsor;
    using Common.XmlRpc.Tools;
    using Domain.Messaging;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Network.Services;
    using Rhino.Mocks;

    [TestFixture]
    public class CommonWebServiceTests
    {
        private ICommonWebServices commonWebServices;
        private MockRepository mocks;
        private WindsorContainer container;
        private IUserService userService;
        private IContentService contentService;
        private IRepositoryService repositoryService;
        private ICustomFieldService customFieldService;
        private IMessagingService messagingService;
        private IConfigurationService configurationService;
        private IAuthorizationService authorizationService;

        private IGlobalSettings GlobalSettings { get; set; }
        private IMailSettings MailSettings { get; set; }


        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            container = new WindsorContainer();

            var locator = new WindsorServiceLocator(container);

            ServiceLocator.SetLocatorProvider(() => locator);

            GlobalSettings = mocks.StrictMock<IGlobalSettings>();

            container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));

            MailSettings = mocks.StrictMock<IMailSettings>();
            
            container.Kernel.Register(Component.For<IMailSettings>().Instance(this.MailSettings));

            userService = mocks.DynamicMock<IUserService>();
            contentService = mocks.DynamicMock<IContentService>();
            repositoryService = mocks.DynamicMock<IRepositoryService>();
            customFieldService = mocks.StrictMock<ICustomFieldService>();
            messagingService = mocks.StrictMock<IMessagingService>();
            configurationService = mocks.StrictMock<IConfigurationService>();
            authorizationService = mocks.StrictMock<IAuthorizationService>();
            
            container.Kernel.Register(Component.For<IUserService>().Instance(this.userService));
            container.Kernel.Register(Component.For<IContentService>().Instance(this.contentService));
            container.Kernel.Register(Component.For<IRepositoryService>().Instance(this.repositoryService));
            container.Kernel.Register(Component.For<ICustomFieldService>().Instance(this.customFieldService));
            container.Kernel.Register(Component.For<IMessagingService>().Instance(this.messagingService));

            container.Kernel.Register(Component.For<IConfigurationService>().Instance(this.configurationService));

            container.Kernel.Register(Component.For<IAuthorizationService>().Instance(this.authorizationService));

            commonWebServices = new CommonWebServices();
        }

        [Test]
        public void IniciaSesion_WithValidCredentials_GetsTokenInCreateMode()
        {
            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);
            }

            using (mocks.Playback())
            {
                var token = commonWebServices.IniciaSesion("admin", "admin", "{Create}", false);

                Assert.That(token, Is.Not.Null);
                Assert.IsNotNullOrEmpty(token.exitvalue);
                Assert.That(ClientCache.Instance.GetSessionLevel(token.exitvalue), Is.EqualTo(ClientCache.AccessLevel.Create));
            }
        }

        [Test]
        public void IniciaSesion_WithValidCredentials_GetsTokenInUpdateMode()
        {
            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);
                contentService.Expect(x => x.GetContentByCode("TEST_CODE")).Return(new TestContent());
            }

            using (mocks.Playback())
            {
                var token = commonWebServices.IniciaSesion("admin", "admin", "TEST_CODE", false);

                Assert.That(token, Is.Not.Null);
                Assert.IsNotNullOrEmpty(token.exitvalue);
                Assert.That(ClientCache.Instance.GetSessionLevel(token.exitvalue), Is.EqualTo(ClientCache.AccessLevel.Update));
            }
        }

        [Test]
        public void SendMail_NoAdminUserAutenticated_Error()
        {
            var userRole = new Role { Code = "role1", Name = "role1" };

            var user = new User { Roles = new List<Role> { userRole } };

            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("lopez", "lopez")).Return(true);
                
                userService.Expect(x => x.GetUser("lopez")).Return(user);
            }

            using (mocks.Playback())
            {
                var token = commonWebServices.IniciaSesion("lopez", "lopez", "{Query}", false);

                Assert.That(ClientCache.Instance.GetSessionLevel(token.exitvalue), Is.EqualTo(ClientCache.AccessLevel.Query));

                var result = commonWebServices.SendMail(token.exitvalue, "c.millan@adapting.com", "subject message", "body message");

                Assert.That(result, Is.Not.Null);
                Assert.IsNotNull(result.exitvalue);
            }
        }

        [Test]
        public void SendMail_ValidData_Ok()
        {
            var userRole = new Role { Code = Role.Admin, Name = "admin" };
            var user = new User { Roles = new List<Role> { userRole } };

            var senderAddress = new MailAddress(string.Empty, "c.millan@adapting.com");
            var message = new MailMessageData("subject", "body");
            var recipientAddress = new MailAddress(user.FullName, user.Email);

            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);
                userService.Expect(x => x.GetUser("admin")).Return(user);

                MailSettings.Expect(x => x.MailingMail).Return("dev@adapting.com").Repeat.Twice();
                GlobalSettings.Expect(x => x.Client).Return("adapting");

                messagingService.Expect(x => x.Send(senderAddress, recipientAddress, message)).IgnoreArguments().Return(true);
            }

            using (mocks.Playback())
            {
                var token = commonWebServices.IniciaSesion("admin", "admin", "{ConsultasDocument}", false);

                Assert.That(token, Is.Not.Null);
                Assert.That(ClientCache.Instance.GetSessionLevel(token.exitvalue), Is.EqualTo(ClientCache.AccessLevel.Query));

                var result = commonWebServices.SendMail(token.exitvalue, "c.millan@adapting.com", "subject message", "body message");

                Assert.That(result, Is.Not.Null);
                Assert.IsNotNull(result.exitvalue);
            }
        }

        [Test]
        public void ChangeSessionMode_WithValidToken_ChangeSession()
        {
            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);

                contentService.Expect(x => x.GetContentByCode("document_code")).Return(new TestContent());
            }

            using (mocks.Playback())
            {
                var token = commonWebServices.IniciaSesion("admin", "admin", "{AltasDocument}", false);

                Assert.AreEqual(ClientCache.Instance.GetSessionLevel(token.exitvalue), ClientCache.AccessLevel.Create);

                var newToken = commonWebServices.ChangeSessionMode(token.exitvalue, "document_code");

                Assert.AreEqual(ClientCache.Instance.GetSessionLevel(newToken.exitvalue), ClientCache.AccessLevel.Update);
            }
        }

        [Test]
        public void UpdateField_ValidField_NoError()
        {
            var role = new Role {Code = "BEC"};

            var field = new StringField {Code = "f01"};
            
            field.EditRoles.Add(role);

            var user = new User();
            user.Roles.Add(role);

            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);
                userService.Expect(x => x.GetUser("admin")).Return(user);
                contentService.Expect(x => x.GetContentByCode("TEST_CODE")).Return(new TestContent());
                customFieldService.Expect(x => x.GetField("c.01")).Return(field);
            }
            using (mocks.Playback())
            {
                var token = commonWebServices.IniciaSesion("admin", "admin", "TEST_CODE", false);

                Assert.That(ClientCache.Instance.GetSessionLevel(token.exitvalue), Is.EqualTo(ClientCache.AccessLevel.Update));

                var fieldValues = ClientCache.Instance.GetFieldValues(token.exitvalue);

                Assert.IsNotNull(fieldValues);
                Assert.AreEqual(fieldValues.Count, 0);

                commonWebServices.UpdateField(token.exitvalue, "c.01", "\"Dis01\"");

                fieldValues = ClientCache.Instance.GetFieldValues(token.exitvalue);

                Assert.Greater(fieldValues.Count, 0);
            }
        }

        [Test]
        public void UpdateField_CurrentUserHasNoEditPermissionsInField_Error()
        {
            var role1 = new Role { Code = "BEC" };
            var role2 = new Role { Code = "ADV" };

            var field = new StringField { Code = "f01" };

            field.EditRoles.Add(role1);

            var user = new User();
            user.Roles.Add(role2);

            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);
                userService.Expect(x => x.GetUser("admin")).Return(user);
                contentService.Expect(x => x.GetContentByCode("TEST_CODE")).Return(new TestContent());
                customFieldService.Expect(x => x.GetField("c.01")).Return(field);
            }
            using (mocks.Playback())
            {
                var token = commonWebServices.IniciaSesion("admin", "admin", "TEST_CODE", false);

                Assert.That(ClientCache.Instance.GetSessionLevel(token.exitvalue), Is.EqualTo(ClientCache.AccessLevel.Update));

                var fieldValues = ClientCache.Instance.GetFieldValues(token.exitvalue);

                Assert.IsNotNull(fieldValues);
                Assert.AreEqual(fieldValues.Count, 0);

                var result = commonWebServices.UpdateField(token.exitvalue, "c.01", "\"Dis01\"");

                fieldValues = ClientCache.Instance.GetFieldValues(token.exitvalue);

                Assert.IsTrue(fieldValues.Count == 0);

                Assert.IsNotNullOrEmpty(result.errormsg);
            }
        }

        [Test]
        public void UpdateField_WithUnexistingField_Error()
        {
            var role = new Role { Code = "BEC" };

            var field = new StringField { Code = "f01" };

            field.EditRoles.Add(role);

            var user = new User();
            user.Roles.Add(role);

            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);                
                contentService.Expect(x => x.GetContentByCode("TEST_CODE")).Return(new TestContent());
                customFieldService.Expect(x => x.GetField("c.01")).Return(null);
            }

            using (mocks.Playback())
            {
                var token = commonWebServices.IniciaSesion("admin", "admin", "TEST_CODE", false);

                Assert.That(ClientCache.Instance.GetSessionLevel(token.exitvalue), Is.EqualTo(ClientCache.AccessLevel.Update));

                var result = commonWebServices.UpdateField(token.exitvalue, "c.01", "Dis01");

                Assert.IsNotNull(result);

                Assert.AreEqual(-19, result.exitvalue);
            }
        }

        [Test]
        public void StartSesionByEmail_WithInvalidEmail_NoValidSession()
        {
            var partnerRole = new Role { Code = Role.Partner, Name = "Partner" };
            var superRole = new Role { Code = Role.SuperUser, Name = "Superuser" };
            var adminRole = new Role { Code = Role.Admin, Name = "Admin" };

            var adminUser = new User { Roles = new List<Role> { partnerRole, superRole, adminRole } };

            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);
                userService.Expect(x => x.GetUser("admin")).Return(adminUser);
                contentService.Expect(x => x.GetContentByCode("TEST_CODE")).Return(new TestContent());
            }

            using (mocks.Playback())
            {
                var result = commonWebServices.StartSesionByMail("admin", "admin", "TEST_CODE", "invalidEmail");

                Assert.That(result, Is.Not.Null);
                Assert.IsNotNullOrEmpty(result.exitvalue);
                Assert.Throws<InvalidCredentialException>(() => ClientCache.Instance.GetSessionUser(result.exitvalue));
            }
        }

        [Test]
        public void StartSesionByEmail_WithNoAdminUser_NoValidSession()
        {
            var adminUser = new User { Roles = new List<Role>() };

            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);
                userService.Expect(x => x.GetUser("admin")).Return(adminUser);
            }

            using (mocks.Playback())
            {
                var result = commonWebServices.StartSesionByMail("admin", "admin", "TEST_CODE", "c.millan@adaping.com");

                Assert.That(result, Is.Not.Null);
                Assert.IsNotNullOrEmpty(result.exitvalue);
                Assert.Throws<InvalidCredentialException>(() => ClientCache.Instance.GetSessionUser(result.exitvalue));
            }
        }

        [Test]
        public void StartSesionByEmail_WithAdminUser_ValidSession()
        {
            var adminRole = new Role { Code = Role.Admin, Name = "Admin" };

            var adminUser = new User { Roles = new List<Role> { adminRole } };

            var user = new User { UserName = "user1", Password = "user2" };

            using (mocks.Record())
            {
                userService.Expect(x => x.ValidateCredentials("admin", "admin")).Return(true);
                userService.Expect(x => x.GetUser("admin")).Return(adminUser);
                contentService.Expect(x => x.GetContentByCode("TEST_CODE")).Return(new TestContent());
                userService.Expect(x => x.GetUserByMail("c.millan@adapting.com")).Return(user);
            }

            using (mocks.Playback())
            {
                var result = commonWebServices.StartSesionByMail("admin", "admin", "TEST_CODE", "c.millan@adapting.com");

                Assert.That(result, Is.Not.Null);
                Assert.IsNotNullOrEmpty(result.exitvalue);
                Assert.That(ClientCache.Instance.GetSessionUser(result.exitvalue), Is.EqualTo("user1"));
            }
        }
    }
}
