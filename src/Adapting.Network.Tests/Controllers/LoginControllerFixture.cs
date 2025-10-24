namespace Adapting.Network.Tests.Controllers
{
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Threading;
    using System.Web.Mvc;
    using Adapting.Core.Contents;
    using Castle.MicroKernel.Registration;
    using Common.NH;
    using Common.Util;
    using Adapting.Core.Application;
    using Adapting.Core.Membership;
    using Adapting.Core.Template;
    using Adapting.Core.TestHelpers;
    using Adapting.Core.Web.Providers;
    using Adapting.Core.Web.Settings;
    using Common.Messaging;
    using Models.Membership;
    using Network.Controllers;
    using Network.Services;
    using NUnit.Framework;
    using Providers;
    using Rhino.Mocks;
    using Tests;

    [TestFixture]
    public class LoginControllerFixture : BaseFixture
    {
        private MockRepository mocks;

        private IUserService userService;
        private IAuditService auditService;
        private IAuthenticationService authService;
        private ISessionContainer sessionContainer;
        private IModuleProvider ModuleProvider { get; set; }
        private IMessagingService MessagingService { get; set; }
        private ITemplateService TemplateService { get; set; }
        private IRepositoryService RepositoryService { get; set; }

        private IGlobalSettings GlobalSettings { get; set; }
        private IMailSettings MailSettings { get; set; }
        public IConfigurationService ConfigurationService { get; set; }

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            userService = mocks.DynamicMock<IUserService>();
            auditService = mocks.DynamicMock<IAuditService>();
            authService = mocks.DynamicMock<IAuthenticationService>();
            sessionContainer = mocks.DynamicMock<ISessionContainer>();
            ModuleProvider = mocks.DynamicMock<IModuleProvider>();
            MessagingService = mocks.DynamicMock<IMessagingService>();
            TemplateService = mocks.DynamicMock<ITemplateService>();
            RepositoryService = mocks.DynamicMock<IRepositoryService>();
            ConfigurationService = mocks.DynamicMock<IConfigurationService>();

            // Como el Membership no me deja inyectar parámetros... pues se los pongo a lo bruto
            TestHelper.SetPrivateField(System.Web.Security.Membership.Provider, "userService", userService);

            GlobalSettings = mocks.StrictMock<IGlobalSettings>();
            MailSettings = mocks.StrictMock<IMailSettings>();
            
            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));
            Container.Kernel.Register(Component.For<IMailSettings>().Instance(this.MailSettings));
            Container.Kernel.Register(Component.For<ITemplateService>().Instance(this.TemplateService));
            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(this.RepositoryService));
            Container.Kernel.Register(Component.For<IConfigurationService>().Instance(this.ConfigurationService));
        }

        [Test]
        public void IndexActionWithValidUserTest()
        {
            var salt = PasswordHelper.CreateSalt(8);

            var user = new User
                            {
                                UserName = "x",
                                Password = PasswordHelper.CreatePasswordHash("x", salt),
                                Salt = salt,
                                Enabled = true
                            };

            var response = new AuthenticationResponse
                               {
                                   User = user,
                                   IsValid = true,
                                   ErrorCode = AuthenticationResponse.AuthErrorCode.Ok
                               };

            using (mocks.Record())
            {
                SetupResult.For(userService.GetUser("x")).Return(user);
                SetupResult.For(authService.AuthenticateUser("x", "x")).Return(response);
            }

            using (mocks.Playback())
            {
                var controller = new LoginController(userService, auditService, sessionContainer, authService, MessagingService,ConfigurationService);

                var model = new LoginViewModel
                {
                    UserName = "x",
                    Password = "x",
                    RememberMe = false
                };

                var result = controller.LogIn(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Login"));
                Assert.That(result.ViewData, Is.Not.Null);
                Assert.That(result.ViewData.Model, Is.Not.Null);
                Assert.That(((LoginViewModel)result.ViewData.Model).IsValid, Is.True);
            }

            mocks.VerifyAll();
        }

        [Test]
        public void IndexActionWithInvalidUserTest()
        {
            var salt = PasswordHelper.CreateSalt(8);

            var user = new User
                            {
                                UserName = "zzz",
                                Password = PasswordHelper.CreatePasswordHash("zzz", salt),
                                Salt = salt
                            };

            var response = new AuthenticationResponse
            {
                User = user,
                IsValid = false,
                ErrorCode = AuthenticationResponse.AuthErrorCode.UserNotFound
            };

            using (mocks.Record())
            {
                SetupResult.For(userService.GetUser("x")).Return(user);
                SetupResult.For(authService.AuthenticateUser("x", "x")).Return(response);
            }

            using (mocks.Playback())
            {
                var controller = new LoginController(userService, auditService, sessionContainer, authService, MessagingService, ConfigurationService);

                var model = new LoginViewModel
                                {
                                    UserName = "x",
                                    Password = "x",
                                    RememberMe = false
                                };

                var result = controller.LogIn(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Login"));
                Assert.That(result.ViewData, Is.Not.Null);
                Assert.That(result.ViewData.Model, Is.Not.Null);
                Assert.That(((LoginViewModel)result.ViewData.Model).IsValid, Is.False);
            }

            mocks.VerifyAll();
        }

        [Test]
        public void IndexActionWithEmptyUserTest()
        {
            using (mocks.Record())
            {
            }

            using (mocks.Playback())
            {
                var controller = new LoginController(userService, auditService, sessionContainer, authService, MessagingService, ConfigurationService);

                var model = new LoginViewModel
                                {
                                    UserName = string.Empty,
                                    Password = string.Empty
                                };

                var result = controller.LogIn(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Login"));
                Assert.That(result.ViewData, Is.Not.Null);
                Assert.That(result.ViewData.Model, Is.Not.Null);
                Assert.That(((LoginViewModel)result.ViewData.Model).IsValid, Is.False);
            }

            mocks.VerifyAll();
        }

        [Test]
        public void LogOutRegistersExit()
        {
            var oldPrincipal = Thread.CurrentPrincipal;

            Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("x"), new string[] {});

            var salt = PasswordHelper.CreateSalt(8);

            var user = new User
                            {
                                UserName = "zzz",
                                Password = PasswordHelper.CreatePasswordHash("zzz", salt),
                                Salt = salt
                            };

            using (mocks.Record())
            {
                SetupResult.For(userService.GetUser("x")).Return(user);
                Expect.Call(() => this.auditService.RegisterAccess(null, AccessAction.LogOff, true, "127.0.0.1", string.Empty));
            }

            using (mocks.Playback())
            {
                var controller = new LoginController(userService, auditService, sessionContainer, authService, MessagingService, ConfigurationService);

                controller.Logout();
            }

            Thread.CurrentPrincipal = oldPrincipal;

            mocks.VerifyAll();
        }

        [Test]
        public void SendPassword_EmptyUser_Error()
        {
            using (mocks.Record())
            {
                
            }

            using (mocks.Playback())
            {
                var controller = new LoginController(userService, auditService, sessionContainer, authService, MessagingService, ConfigurationService);

                var result = controller.SendPassword(string.Empty) as ViewResult;

                Assert.IsNotNull(result);

                Assert.IsTrue(result.TempData.ContainsKey(MessageType.Error));

                Assert.That(result.ViewName, Is.EqualTo("RequestPassword"));
            }            
        }

        [Test]
        public void SendPassword_WrongUserName_Error()
        {
            using (mocks.Record())
            {
                Expect.Call(userService.GetUser("wrongUsername")).Return(null);
            }

            using (mocks.Playback())
            {
                var controller = new LoginController(userService, auditService, sessionContainer, authService, MessagingService, ConfigurationService);

                var result = controller.SendPassword("wrongUsername") as ViewResult;

                Assert.IsNull(result);
            }
        }

        [Test]
        public void SendPassword_ValidUserName_Success()
        {
            var user = new User { UserName = "admin", FirstName = "Carlos", Email = "c.millan@adapting.com", DefaultLanguage = "es_ES"};

            using (mocks.Record())
            {
                Expect.Call(userService.GetUser(user.UserName)).Return(user);
                Expect.Call(MailSettings.SupportMail).Return("dev@adapting.com");
                Expect.Call(GlobalSettings.Client).Return("Adapting S.L.");
                Expect.Call(MailSettings.ContactMail).Return("mail@adapting.com");
                Expect.Call(TemplateService.GetDefaultTemplateByEntity(TemplateEntity.Notify)).Return(new Template{TemplateFiles = new List<File>()});
                SetupResult.For(GlobalSettings.AvailableCultures).IgnoreArguments().Return(new[] { "es-ES" });
            }

            using (mocks.Playback())
            {
                var controller = new LoginController(userService, auditService, sessionContainer, authService, MessagingService, ConfigurationService);

                var result = controller.SendPassword(user.UserName) as ViewResult;
                
            }
        }
    }
}
