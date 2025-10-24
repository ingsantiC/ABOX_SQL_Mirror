namespace Adapting.Mailing.Tests.Services
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Common.Data;
    using Common.Messaging;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Providers;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Core.Template;
    using Core.TestHelpers;
    using Core.TestHelpers.Web;
    using Core.Tests.TestHelpers;
    using Core.Web.Presentation;
    using Core.Web.Providers;
    using Core.Web.Settings;
    using Helpers;
    using Mailing.Messaging;
    using Mailing.Services;
    using Messaging;
    using Network.Domain.Messaging;
    using NUnit.Framework;
    using Domain;
    using Rhino.Mocks;
    using System.Collections.Generic;

    [TestFixture]
    public class MailingServiceFixture : ComplexTestBase
    {

        private MailingService mailingService;
        private IContentRepository<Mailing> mailingRepository;
        private IRepository<MailList> mailListRepository;
        private IRepository<MailingContentRelation> mailingContentRelation;


        private FileRepository mailingFileTemplateRepository, mailingFileRepository;
        private MockRepository mocks;
        private IGlobalSettings globalSettings;
        private IMailSettings mailSettings;
        private IRepositoryService repositoryService;
        private ITemplateEngine templateEngine;
        private MemoryStream file;
        private Mailing mailing;
        private ContentPresentationProvider contentPresentationProvider;
        private IContentPresentation testContentPresentation;

        private ITemplateService templateService;

        private Controller controller;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();
            this.templateEngine = mocks.DynamicMock<ITemplateEngine>();
            this.repositoryService = mocks.DynamicMock<IRepositoryService>();
            this.globalSettings = mocks.DynamicMock<IGlobalSettings>();
            this.mailSettings = mocks.DynamicMock<IMailSettings>();
            this.mailListRepository = mocks.DynamicMock<IRepository<MailList>>();
            this.mailingRepository = mocks.DynamicMock<IContentRepository<Mailing>>();

            this.mailingFileTemplateRepository = mocks.Stub<FileRepository>(string.Empty, Environment.CurrentDirectory);
            this.mailingFileRepository = mocks.Stub<FileRepository>(string.Empty, Environment.CurrentDirectory);
            this.mailingContentRelation = mocks.DynamicMock<IRepository<MailingContentRelation>>();

            this.testContentPresentation = mocks.DynamicMock<IContentPresentation>();
            this.templateService = mocks.DynamicMock<ITemplateService>();

            this.mailingService = new MailingService(this.mailingRepository, this.mailListRepository, mailingContentRelation,null, repositoryService,templateService);

            this.contentPresentationProvider = new ContentPresentationProvider();
            this.contentPresentationProvider.RegisterContentPresentation(this.testContentPresentation);
            this.mailingService.PresentationProvider = this.contentPresentationProvider;
            this.mailingService.TemplateService = this.templateService;

            this.file = MailMessageFixture.CreateFile("Test Content");


            SetupResult.For(repositoryService.GetRepository(MailingModule.MailingTemplateRepository)).Return(this.mailingFileTemplateRepository);
            SetupResult.For(repositoryService.GetRepository(MailingModule.MailingRepository)).Return(this.mailingFileRepository);
            SetupResult.For(this.mailingFileRepository.GetContent(string.Empty)).IgnoreArguments().Return(this.file);


            this.Container.Kernel.Register(Component.For<IRepositoryService>().Instance(this.repositoryService));
            this.Container.Kernel.Register(Component.For<ITemplateEngine>().Instance(this.templateEngine));
            this.Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.globalSettings));
            this.Container.Kernel.Register(Component.For<IMailSettings>().Instance(this.mailSettings));
            this.Container.Kernel.Register(Component.For<ContentPresentationProvider>().Instance(this.contentPresentationProvider));

            this.controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();

            var codeGenerator = mocks.DynamicMock<ICodeGenerator>();
            SetupResult.For(codeGenerator.Generate(null)).IgnoreArguments().Return("m-02");

            var generators = new List<Lazy<ICodeGenerator, ICodeGeneratorMetadata>>
                                 {
                                     new Lazy<ICodeGenerator, ICodeGeneratorMetadata>(() => codeGenerator,
                                                                                      new CodeGeneratorAttribute(
                                                                                          typeof (Mailing)))
                                 };

            this.mailingService.CodeGenerationProvider = new CodeGenerationProvider {Generators = generators};

            this.CreateTestData();

        }
        [Test]
        public void CanGetSaveAndDeleteMailingFixture()
        {
            using (mocks.Record())
            {
                Expect.Call(mailingRepository.Get(this.mailing.Id)).Return(mailing);
                Expect.Call(mailingRepository.SaveOrUpdateContent(mailing, true)).Return(mailing);
                Expect.Call(() => mailingRepository.Delete(mailing));
            }

            using (mocks.Playback())
            {
                var mailing1 = mailingService.GetMailing(mailing.Id);
                var mailing2 = mailingService.SaveMailing(mailing);
                mailingService.DeleteMailing(mailing);

                Assert.AreEqual(mailing1, mailing);
                Assert.AreEqual(mailing2, mailing);
            }
        }

        [Test]
        public void RestartMailingFixture()
        {
            const string bodyBackup = "Body Backup";
            var body = mailing.Body;

            this.mailing.BodyBackup = bodyBackup;

            using (mocks.Record())
            {
                Expect.Call(this.mailingRepository.SaveOrUpdate(mailing)).Return(mailing);
            }

            using (mocks.Playback())
            {
                var result = mailingService.RestartMailing(mailing);

                Assert.AreEqual(bodyBackup, result.Body);
                Assert.AreEqual(body, result.BodyBackup);
            }
        }

        [Test]
        public void RestartMailing_WithoutBackUp_ReturnsSameMailing()
        {
            var body = mailing.Body;

            using (mocks.Record())
            {
                Expect.Call(this.mailingRepository.SaveOrUpdate(mailing)).Return(mailing);
            }

            using (mocks.Playback())
            {
                var result = this.mailingService.RestartMailing(mailing);

                Assert.AreEqual(body, result.Body);
            }
        }

        [Test]
        public void SetMailinigAsSendedFixture()
        {
            const string expectedAddresses = "a@abox.com,Not Registered User; b@abox.com,Not Registered User; c@abox.com,Not Registered User; d@abox.com,Not Registered User; e@abox.com,Not Registered User; f@abox.com,Not Registered User; g@abox.com,Not Registered User; h@abox.com,Not Registered User; ";

            var mailing1 = new Mailing { Code = "1235", Name = "Mailing1" };

            var mailsList = new List<string>
                                {
                                    "a@abox.com",
                                    "b@abox.com",
                                    "c@abox.com",
                                    "d@abox.com",
                                    "e@abox.com",
                                    "f@abox.com",
                                    "g@abox.com",
                                    "h@abox.com"
                                };
            var mailist = new MailList { NotRegisteredMails = mailsList };
            mailing1.SetMailList(mailist);
            var sendAddreses = new MailingAddress(mailist);

            using (mocks.Record())
            {
                Expect.Call(this.mailingRepository.SaveOrUpdate(mailing1)).Return(mailing1);
            }

            using (mocks.Playback())
            {

                var result = mailingService.SetMailingAsSent(mailing1, sendAddreses.Addresses as IList<ISingleAddress>, new List<ISingleAddress>(), string.Empty);

                Assert.AreEqual(expectedAddresses, result.SendAddresses);
                Assert.IsTrue(result.IsSended);
                Assert.IsNotNull(result.SendDate);
            }

        }

        [Test]
        public void GetAddressesFromSendedMailingFixture()
        {

            var expectedList = new List<SentMailInfo>
                                   {
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "a@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "b@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "c@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "d@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "e@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "f@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "g@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "h@abox.com"), Sent = true},
                                   };

            mailing.SendAddresses = "a@abox.com,Not Registered User;b@abox.com,Not Registered User;c@abox.com,Not Registered User;d@abox.com,Not Registered User;e@abox.com,Not Registered User;f@abox.com,Not Registered User;g@abox.com,Not Registered User;h@abox.com,Not Registered User";
            mailing.IsSended = true;

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var result = this.mailingService.GetAddressesFromSendedMailing(mailing);

                Assert.AreEqual(8, expectedList.Count);
                Assert.AreEqual(1, result.Where(x => x.Address.Address == "e@abox.com").Count());
            }
        }

        [Test]
        public void GetAddressesFromSentMailing_WithWorngMailAddress_ReturnsList()
        {
            var expectedList = new List<SentMailInfo>
                                   {
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "b@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "e@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "f@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "g@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "h@abox.com"), Sent = true},
                                       new SentMailInfo
                                           {Address = new MailAddress("Not Registered User", "d@abox.com"), Sent = true},
                                   };

            mailing.SendAddresses = "sdfsdf.com,Not Registered User;b@abox.com,Not Registered User;c@asdsda,Not Registered User;d@abox.com,Not Registered User;e@abox.com,Not Registered User;f@abox.com,Not Registered User;g@abox.com,Not Registered User;h@abox.com,Not Registered User";
            mailing.IsSended = true;

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var result = this.mailingService.GetAddressesFromSendedMailing(mailing);

                Assert.AreEqual(6, expectedList.Count);
                Assert.AreEqual(1, result.Where(x => x.Address.Address == "e@abox.com").Count());
            }
        }

        [Test]
        public void CreateAndSaveMailingCopy_WithoutMailList_ReturnsMailingClone()
        {

            using (mocks.Record())
            {
                Expect.Call(mailingRepository.SaveOrUpdateContent(mailing,false)).IgnoreArguments().Return(mailing);
                Expect.Call(mailingRepository.FindAll()).Return(new List<Mailing> { mailing }.AsQueryable());
            }

            using (mocks.Playback())
            {
                var result = mailingService.CreateAndSaveMailingCopy(mailing);

                Assert.AreNotSame(result, mailing);
                Assert.AreEqual("m-02", result.Code);
                Assert.AreSame(mailing.Parent, result.Parent);
            }
        }

        [Test]
        public void CreateAndSaveMailingCopy_WithMailList_ReturnsMailingClone()
        {

            var mailList = new MailList
                               {
                                   Organizations = new List<Organization> { new Organization() },
                                   Users = new List<User> { new User() },
                                   UserTypes = new List<UserType> { new UserType() },
                                   Roles = new List<Role> { new Role() }
                               };

            mailing.SetMailList(mailList);

            using (mocks.Record())
            {
                Expect.Call(mailingRepository.FindAll()).Return(new List<Mailing>{mailing}.AsQueryable());
                Expect.Call(mailingRepository.SaveOrUpdateContent(mailing,false)).IgnoreArguments().Return(mailing);
                Expect.Call(mailListRepository.SaveOrUpdate(mailList)).IgnoreArguments().Return(mailList);
            }

            using (mocks.Playback())
            {
                var result = mailingService.CreateAndSaveMailingCopy(mailing);

                Assert.IsNotNull(result.MailList);
                Assert.IsNotNull(result.MailList.Users);
                Assert.IsNotNull(result.MailList.Roles);
                Assert.IsNotNull(result.MailList.UserTypes);
                Assert.IsNotNull(result.MailList.Organizations);
                Assert.Contains(result.MailList.Roles[0], mailing.MailList.Roles.ToList());
                Assert.Contains(result.MailList.Users[0], mailing.MailList.Users.ToList());
                Assert.Contains(result.MailList.UserTypes[0], mailing.MailList.UserTypes.ToList());
                Assert.Contains(result.MailList.Organizations[0], mailing.MailList.Organizations.ToList());
            }
        }

        [Test]
        public void GetHighlightHtml_TwoContents_ReturnTableWithTwoCotents()
        {
            var user = new GenericPrincipal(new GenericIdentity("user1"), new[] {Role.Partner, Role.Registered});
            const string expectedString = "<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"188\"><tbody><tr><td width=\"190\" height=\"33\" align=\"left\" valign=\"top\"><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td><span class=\"Estilo15\">Destacados</span></td></tr><tr><td><img src=\"/Content/Mailing/ima_menu.jpg\" width=\"185\" height=\"18\" /></td></tr></table></td></tr><tr><td><!-- Contenidos destacados 1 --><table><tr><td>Content1</td></tr></table><table><tr><td>Content2</td></tr></table></td></tr></tbody></table>";

            var content1 = new TestContent();

            var contentRelation = new MailingContentRelation { Target = content1, Area = MailingArea.Highlights, Position = 1 };

            var content2 = new TestContent();

            var contentRelation1 = new MailingContentRelation { Area = MailingArea.Highlights, Target = content2, Position = 2 };

            mailing.AddRelatedContent(contentRelation);
            mailing.AddRelatedContent(contentRelation1);

            using (mocks.Record())
            {
                Expect.Call(this.testContentPresentation.IsMatch(content1)).Return(true);
                Expect.Call(this.testContentPresentation.IsMatch(content2)).Return(true);

                Expect.Call(this.testContentPresentation.GetPresentation(this.controller,content1, string.Empty, new Template(),user)).Return(
                    new MvcHtmlString("<table><tr><td>Content1</td></tr></table>"));

                Expect.Call(this.testContentPresentation.GetPresentation(this.controller,content2, string.Empty,new Template(),user)).Return(
                    new MvcHtmlString("<table><tr><td>Content2</td></tr></table>"));
            }

            using (mocks.Playback())
            {
                var result = mailingService.GetHighlightHtml(this.controller,mailing, string.Empty,user);

                Assert.AreEqual(expectedString, result);

            }

        }


        [Test]
        public void GetContents2Html_TwoContents_ReturnTableWithTwoContents()
        {
            var user = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            const string expectedString = "<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"99%\"><tbody><tr><!-- Contenidos zona contenidos 2 --><td height=\"32\" colspan=\"2\" class=\"zd-email-hr\">&nbsp;</td></tr><tr valign=\"top\"><td style=\"font-family: Arial,Tahoma,Helvetica,sans-serif; font-size: 12px; color: rgb(102, 102, 102);\"><table><tr><td>Content1</td></tr></table></td></tr><tr valign=\"top\"><td style=\"font-family: Arial,Tahoma,Helvetica,sans-serif; font-size: 12px; color: rgb(102, 102, 102);\"><table><tr><td>Content2</td></tr></table></td></tr></tbody></table>";

            var content1 = new TestContent();

            var contentRelation = new MailingContentRelation { Target = content1, Area = MailingArea.Contents2, Position = 1 };

            var content2 = new TestContent();

            var contentRelation1 = new MailingContentRelation { Area = MailingArea.Contents2, Target = content2, Position = 2 };

            mailing.AddRelatedContent(contentRelation);
            mailing.AddRelatedContent(contentRelation1);

            using (mocks.Record())
            {
                Expect.Call(this.testContentPresentation.IsMatch(content1)).Return(true);
                Expect.Call(this.testContentPresentation.IsMatch(content2)).Return(true);

                Expect.Call(this.testContentPresentation.GetPresentation(this.controller,content1, string.Empty,new Template(),user)).Return(
                    new MvcHtmlString("<table><tr><td>Content1</td></tr></table>"));

                Expect.Call(this.testContentPresentation.GetPresentation(this.controller, content2, string.Empty, new Template(),user)).Return(
                    new MvcHtmlString("<table><tr><td>Content2</td></tr></table>"));
            }

            using (mocks.Playback())
            {
                var result = mailingService.GetContents2Html(this.controller,mailing, string.Empty,user);

                Assert.AreEqual(expectedString, result);

            }

        }

        [Test]
        public void GetContens1Html_OneContents_ReturnTableWithOneContents()
        {
            var user = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            const string expectedString = "<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"401\"><tbody><tr><!-- Zona Contenidos 1 --><td align=\"left\" valign=\"top\" width=\"188\"><table><tr><td>Content1</td></tr></table></td></tr></tbody></table>";

            var content1 = new TestContent();

            var contentRelation = new MailingContentRelation { Target = content1, Area = MailingArea.Contents1, Position = 1 };


            mailing.AddRelatedContent(contentRelation);


            using (mocks.Record())
            {
                Expect.Call(this.testContentPresentation.IsMatch(content1)).Return(true);

                Expect.Call(this.testContentPresentation.GetPresentation(this.controller,content1, string.Empty, new Template(),user)).Return(
                    new MvcHtmlString("<table><tr><td>Content1</td></tr></table>"));

            }

            using (mocks.Playback())
            {
                var result = mailingService.GetContents1Html(this.controller,mailing, string.Empty,user);

                Assert.AreEqual(expectedString, result);

            }

        }

        private void CreateTestData()
        {
            var parent = new Mailing { Name = "rootMailing" };

            mailing = new Mailing { Code = "1234", Name = "Mailing", Body = "body", Subject = "subject" };
            this.mailing.GetType().GetProperty("Id").SetValue(this.mailing, Guid.NewGuid(), null);

            parent.AddChildren(mailing);
        }
    }
}
