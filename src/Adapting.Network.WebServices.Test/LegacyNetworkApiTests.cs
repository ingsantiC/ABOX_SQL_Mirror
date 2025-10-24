namespace Adapting.Network.WebServices.Test
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Culture;
    using Common.Messaging;
    using Common.Windsor;
    using Common.XmlRpc;
    using Common.XmlRpc.Tools;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Metadata;
    using Core.Web.Settings;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Core.Workflow.Guards;
    using Document.Workflow.Guards;
    using Impl;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Services;

    [TestFixture]
    public class LegacyNetworkApiTests
    {
        private ILegacyNetworkApi api;
        private MockRepository mocks;
        private WindsorContainer container;
        private IUserService userService;
        private IContentService contentService;
        private IRepositoryService repositoryService;
        private ICustomFieldService customFieldService;
        private IMessagingService messagingService;
        private IConfigurationService configurationService;
        private IAuthorizationService authorizationService;
        private IWorkflowService workflowService;

        private IGlobalSettings GlobalSettings { get; set; }
        private IMailSettings MailSettings { get; set; }

        private const string ValidCreateToken = "2242ae1d13484623958066e6f2b014cf";
        private const string ValidUpdateToken = "f08414d71eb04fc7a3387e8f45f7fd7f"; // TEST_CODE
        private const string ValidQueryToken = "4821898ba722494489c1d42fab7f0f82";

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            container = new WindsorContainer();

            GlobalSettings = mocks.StrictMock<IGlobalSettings>();

            container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));

            MailSettings = mocks.StrictMock<IMailSettings>();

            container.Kernel.Register(Component.For<IMailSettings>().Instance(this.MailSettings));

            userService = mocks.DynamicMock<IUserService>();
            contentService = mocks.DynamicMock<IContentService>();
            repositoryService = new TestRepositoryService();
            customFieldService = mocks.StrictMock<ICustomFieldService>();
            messagingService = mocks.StrictMock<IMessagingService>();
            configurationService = mocks.StrictMock<IConfigurationService>();
            authorizationService = mocks.StrictMock<IAuthorizationService>();
            workflowService = mocks.StrictMock<IWorkflowService>();

            container.Kernel.Register(Component.For<IUserService>().Instance(userService));
            container.Kernel.Register(Component.For<IWorkflowService>().Instance(workflowService));
            container.Kernel.Register(Component.For<IContentService>().Instance(contentService));
            container.Kernel.Register(Component.For<IRepositoryService>().Instance(repositoryService));
            container.Kernel.Register(Component.For<ICustomFieldService>().Instance(customFieldService));
            container.Kernel.Register(Component.For<IMessagingService>().Instance(messagingService));
            container.Kernel.Register(Component.For<IConfigurationService>().Instance(configurationService));
            container.Kernel.Register(Component.For<IAuthorizationService>().Instance(authorizationService));

            this.container.Register(Component.For<IWorkflowAction>().ImplementedBy<ShowMessageAction>().Named("ShowMessageAction"));

            // FIXME : esta guarda debería ser del Core y no del Document. Así se podría quitar la referencia al Document en este proyecto de test
            this.container.Register(Component.For<IWorkflowGuard>().ImplementedBy<CompareMetadataValueGuard>().Named("CompareMetadataValueGuard"));

            api = new LegacyNetworkApi();

            var locator = new WindsorServiceLocator(container);

            ServiceLocator.SetLocatorProvider(() => locator);
        }

        [Test]
        public void IdentServidor_ReturnsString()
        {
            var result = api.IdentServidor();

            Assert.That(result.exitvalue, Is.Not.Empty);
        }

        [Test]
        public void FindAllUsers_WithValidCredentials_Users()
        {
            var roles = new List<Role> { new Role { Code = "ADM" } };

            var user = new User { UserName = "cmillan", FirstName = "Carlos", LastName = "Millán", Roles = roles };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "User_View" })).IgnoreArguments().Return(true);
                userService.Expect(x => x.GetUsers(false)).Return(new List<User> { user }.AsQueryable());
            }
            using (mocks.Playback())
            {
                var users = api.FindAllUsers(ValidQueryToken);

                Assert.IsNotNull(users);

                Assert.IsNotNullOrEmpty(users.exitvalue);

                Assert.IsTrue(users.exitvalue.Contains("users"));
                Assert.IsTrue(users.exitvalue.Contains("userType"));
            }
        }

        [Test]
        public void FindAllRoles_WithValidCredentials_Roles()
        {

            var role1 = new Role { Code = "u654164", Name = "role for user 6165", Hidden = true };
            var role2 = new Role { Code = "o654164", Name = "role for organization 6165", Hidden = true };
            var role3 = new Role { Code = "ADM", Name = "Administrator", Hidden = true };
            var role4 = new Role { Code = "COM", Name = "Comercial" };
            var roles = new List<Role> { role1, role2, role3, role4 };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Role_View" })).IgnoreArguments().Return(true);
                userService.Expect(x => x.FindAllRoles()).Return(roles.AsQueryable());
            }
            using (mocks.Playback())
            {
                var xmlRoles = api.FindAllRoles(ValidQueryToken);

                Assert.IsNotNull(xmlRoles);

                Assert.IsNotNullOrEmpty(xmlRoles.exitvalue);
            }
        }

        [Test]
        public void FindAllOrganizations_WithValidCredentials_Organizations()
        {
            var organization1 = new Organization { Name = "organization1", Code = "org1", Parent = null };
            var organization2 = new Organization { Name = "organization2", Code = "org2", Parent = organization1 };
            var organization3 = new Organization { Name = "organization3", Code = "org3", Parent = organization2 };
            var organizations = new List<Organization> { organization1, organization2, organization3 };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Organization_View" })).IgnoreArguments().Return(true);
                userService.Expect(x => x.FindAllOrganizations()).Return(organizations.AsQueryable());
            }
            using (mocks.Playback())
            {
                var xmlOrganizations = api.FindAllOrganizations(ValidQueryToken);

                Assert.IsNotNull(xmlOrganizations);

                Assert.IsNotNullOrEmpty(xmlOrganizations.exitvalue);

                Assert.IsTrue(xmlOrganizations.exitvalue.Contains("organizations"));
                Assert.IsTrue(xmlOrganizations.exitvalue.Contains("organizationType"));
                Assert.IsTrue(xmlOrganizations.exitvalue.Contains("organization2"));
            }
        }

        [Test]
        public void FindAllMetadata_WithValidCredentials_Fields()
        {
            var schema = new Schema { Name = new CultureString("es-ES", "Datos de contacto"), Code = "s01", Entity = "document"};

            var field1 = new StringField { Code = "01.01", Name = new CultureString("es-ES", "Dirección"), Type = FieldType.String, Schema = schema };
            var field2 = new StringField { Code = "01.02", Name = new CultureString("es-ES", "Población"), Type = FieldType.String, Schema = schema };
            var field3 = new IntField { Code = "01.03", Name = new CultureString("es-ES", "Código Postal"), Type = FieldType.Int, Schema = schema };

            var fields = new List<Field> { field1, field2, field3 };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Role_View" })).IgnoreArguments().Return(true);
                customFieldService.Expect(x => x.FindAllFields()).Return(fields.AsQueryable());
            }
            using (mocks.Playback())
            {
                var xmlMetadata = api.FindAllMetadata(ValidQueryToken);

                Assert.IsNotNull(xmlMetadata);

                Assert.IsNotNullOrEmpty(xmlMetadata.exitvalue);

                Assert.IsTrue(xmlMetadata.exitvalue.Contains("<schemaEntity>document</schemaEntity>"));
                Assert.IsTrue(xmlMetadata.exitvalue.Contains("Código Postal"));
            }
        }

        [Test]
        public void FindAllWorkflowActions_WithValidCredentials_AllActions()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Workflow_View" })).IgnoreArguments().Return(true);

            }
            using (mocks.Playback())
            {
                var xmlActions = api.FindAllWorkflowActions(ValidQueryToken);

                Assert.IsNotNull(xmlActions);

                Assert.IsNullOrEmpty(xmlActions.errormsg);

                Assert.IsNotNullOrEmpty(xmlActions.exitvalue);

                Assert.IsTrue(xmlActions.exitvalue.Contains("displayName"));

                Assert.IsTrue(xmlActions.exitvalue.Contains("minOccurs"));

                Assert.IsTrue(xmlActions.exitvalue.Contains("maxOccurs"));

                Assert.IsTrue(xmlActions.exitvalue.Contains("fieldType"));  
            }
        }

        [Test]
        public void FindAllWorkflowGuards_WithValidCredentials_AllGuards()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Workflow_View" })).IgnoreArguments().Return(true);
            }
            using (mocks.Playback())
            {
                var xmlGuards = api.FindAllWorkflowGuards(ValidQueryToken);

                Assert.IsNotNull(xmlGuards);

                Assert.IsNullOrEmpty(xmlGuards.errormsg);

                Assert.IsNotNullOrEmpty(xmlGuards.exitvalue);

                Assert.IsTrue(xmlGuards.exitvalue.Contains("displayName"));

                Assert.IsTrue(xmlGuards.exitvalue.Contains("minOccurs"));

                Assert.IsTrue(xmlGuards.exitvalue.Contains("maxOccurs"));

                Assert.IsTrue(xmlGuards.exitvalue.Contains("fieldType"));                
            }
        }

        [Test]
        public void IsValidWorkflow_AndIsResultValid_True()
        {
            var workflowResult = new WorkflowResult { IsSuccess = true, Message = string.Empty };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                workflowService.Expect(x => x.ValidateXml(string.Empty)).IgnoreArguments().Return(workflowResult);
            }
            using (mocks.Playback())
            {
                var result = api.IsValidWorkflow(ValidQueryToken, string.Empty);

                Assert.IsNotNull(result);

                Assert.IsTrue(result.exitvalue == 0);
            }
        }

        [Test]
        public void IsValidWorkflow_AndIsResultFalse_False()
        {
            var workflowResult = new WorkflowResult { IsSuccess = false, Message = "Ha habido un error" };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                workflowService.Expect(x => x.ValidateXml(string.Empty)).IgnoreArguments().Return(workflowResult);
            }
            using (mocks.Playback())
            {
                var result = api.IsValidWorkflow(ValidQueryToken, string.Empty);

                Assert.IsNotNull(result);

                Assert.IsTrue(result.exitvalue == -1);
            }
        }

        [Test]
        public void IsValidGuard_DontExistField1102_False()
        {
            const string testGuard = "<guard type=\"CompareMetadataValue\"><param name=\"fieldCode\">1102</param><param name=\"fieldValue\">2008</param><param name=\"operator\">Greater</param></guard>";

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                workflowService.Expect(x => x.IsWorkflowKeyword("1102")).Return(false);
                customFieldService.Expect(x => x.ExistsField("1102")).Return(false);
            }
            using (mocks.Playback())
            {
                var result = api.IsValidGuard(ValidQueryToken, testGuard);

                Assert.IsNotNull(result);

                Assert.IsTrue(result.exitvalue == -1);
            }
        }

        [Test]
        public void IsValidAction_ValidParameter_True()
        {
            const string testAction = "<action type=\"ShowMessage\"><param name=\"message\">Texto a mostrar</param></action>";

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
            }
            using (mocks.Playback())
            {
                var result = api.IsValidAction(ValidQueryToken, testAction);

                Assert.IsNotNull(result);

                Assert.IsTrue(result.exitvalue == 0);
            }
        }

        [Test]
        public void IsValidAction_InvalidParameter_False()
        {
            const string testAction = "<action type=\"ShowMessage\"><param name=\"noValidParameter\">Texto a mostrar</param></action>";

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
            }
            using (mocks.Playback())
            {
                var result = api.IsValidAction(ValidQueryToken, testAction);

                Assert.IsNotNull(result);

                Assert.IsTrue(result.exitvalue == -1);
            }
        }

        [Test]
        public void DeleteWorkflow_ExistsWorkflow_Delete()
        {
            var workflow = new Workflow { Code = "workflow01", IsProtected = false };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Workflow_Delete" })).IgnoreArguments().Return(true);
                workflowService.Expect(x => x.GetWorkflow("workflow01")).Return(workflow);
                workflowService.Expect(x => x.DeleteWorkflow("workflow01")).Return(true);
            }
            using (mocks.Playback())
            {

                var result = api.DeleteWorkflow(ValidQueryToken, "workflow01");

                Assert.IsNotNull(result);

                Assert.IsTrue(result.exitvalue == 0);
            }
        }

        [Test]
        public void DeleteWorkflow_ProtectedWorkflow_False()
        {
            var workflow = new Workflow { Code = "workflow01", IsProtected = true };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Workflow_Delete" })).IgnoreArguments().Return(true);
                workflowService.Expect(x => x.GetWorkflow("workflow01")).Return(workflow);

            }
            using (mocks.Playback())
            {
                var result = api.DeleteWorkflow(ValidQueryToken, "workflow01");

                Assert.IsNotNull(result);

                Assert.IsTrue(result.exitvalue == (int)ErrorCodes.WorkflowProtected);
            }
        }
       
        [Test]
        public void GetWorkflowFile_WorkflowFileNotFound_Error()
        {
            var workflow = new Workflow { Code = "workflow01", WorkflowFile = null };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Workflow_View" })).IgnoreArguments().Return(true);
                workflowService.Expect(x => x.GetWorkflow("workflow01")).Return(workflow);

            }
            using (mocks.Playback())
            {
                var result = api.GetWorkflowFile(ValidQueryToken, "workflow01");

                Assert.IsNotNull(result);

                Assert.IsTrue(result.exitvalue == ((int)ErrorCodes.WorkflowFileNotFound).ToString());
            }
        }

        [Test]
        public void GetWorkflowFile_WorkflowNotFound_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Workflow_View" })).IgnoreArguments().Return(true);
                workflowService.Expect(x => x.GetWorkflow("workflow01")).Return(null);
            }
            using (mocks.Playback())
            {
                var result = api.GetWorkflowFile(ValidQueryToken, "workflow01");

                Assert.IsNotNull(result);

                Assert.IsTrue(result.exitvalue == ((int)ErrorCodes.WorkflowNotFound).ToString());
            }
        }

        [Test]
        public void GetWorkflowFile_WorkflowFileExists_Xml()
        {
            var workflow = new Workflow { Code = "workflow01", WorkflowFile = new File { Path = "workflowTest.xml" } };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidQueryToken, "admin", ClientCache.AccessLevel.Query, "{Query}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Workflow_View" })).IgnoreArguments().Return(true);
                workflowService.Expect(x => x.GetWorkflow("workflow01")).Return(workflow);
                //repositoryService.Expect(x => x.ExistFile(null, Guid.Empty)).IgnoreArguments().Return(true);
                //repositoryService.Expect(x => x.GetRepository("workflow")).IgnoreArguments().Return(new FileRepository("workflow", ""));
            }
            using (mocks.Playback())
            {
                var result = api.GetWorkflowFile(ValidQueryToken, "workflow01");

                Assert.IsNotNull(result);

                Assert.IsNotNullOrEmpty(result.exitvalue);

                Assert.IsTrue(result.exitvalue.Contains("workflow"));
            }
        }

        [Test]
        public void SaveOrUpdateOrganization_NewOrganizationWithUsers_CreateOrganization()
        {
            var user1 = new User() {UserName = "user1"};
            var user2 = new User() {UserName = "user2"};

            using (mocks.Record())
            {
                var expectedOrganizationType = new OrganizationType { Code = OrganizationType.RootCode };

                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Organization_Edit" })).IgnoreArguments().Return(true);

                Func<Organization, Organization> returnArg = x => x;

                userService.Expect(x => x.GetOrganizationType(OrganizationType.RootCode)).Return(expectedOrganizationType);
                userService.Expect(x => x.GenerateOrganizationCode()).Return("CODE_TEST");

                userService.Expect(x => x.GetOrganization("TEST_CODE")).IgnoreArguments().Return(new Organization { Name = "org 1" });

                userService.Expect(x => x.GetUser(user1.UserName)).Return(user1);
                userService.Expect(x => x.GetUser(user2.UserName)).Return(user2);

                userService.Expect(x => x.SaveOrganization(null)).IgnoreArguments().Do(returnArg);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var organizationCode = api.SaveOrUpdateOrganization(ValidCreateToken, "Organización 1", string.Empty, "Descripción", true, OrganizationType.RootCode, string.Empty, user1.UserName + "," + user2.UserName, null);

                Assert.That(organizationCode.errormsg, Is.Empty);
            }
        }

        [Test]
        public void SaveOrUpdateOrganization_InvalidOrganizationType_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Organization_Edit" })).IgnoreArguments().Return(true);

                userService.Expect(x => x.GetOrganizationType("xyz")).Return(null);               
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var organizationCode = api.SaveOrUpdateOrganization(ValidCreateToken, "Organización 1", string.Empty, "Descripción", true, string.Empty, "xyz", null, null);

                Assert.That(organizationCode.errormsg, Is.Not.Empty);
            }
        }

        [Test]
        public void SaveOrUpdateOrganization_ModifyNameOfExistingOrganizationAndRemoveUsers_Ok()
        {
            var user1 = new User() { UserName = "user1" };
            var user2 = new User() { UserName = "user2" };

            var organizationToUpdate = new Organization {Name = "org 1", Code = "TEST_CODE", Users = new List<User>(){user1, user2}};

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Organization_Edit" })).IgnoreArguments().Return(true);

                Func<Organization, Organization> returnArg = x => x;

                userService.Expect(x => x.GetOrganization("TEST_CODE")).IgnoreArguments().Return(organizationToUpdate);

                userService.Expect(x => x.GetUser(user1.UserName)).Return(user1);
                userService.Expect(x => x.GetUser(user2.UserName)).Return(user2);

                userService.Expect(x => x.SaveOrganization(null)).IgnoreArguments().Do(returnArg);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidUpdateToken), Is.EqualTo(ClientCache.AccessLevel.Update));

                var organizationCode = api.SaveOrUpdateOrganization(ValidUpdateToken, "Organización 1 modificada", "TEST_CODE", "Descripción modificada", true, string.Empty, OrganizationType.RootCode, null, user1.UserName + "," + user2.UserName);

                Assert.That(organizationCode.errormsg, Is.Empty);
            }
        }
    }

    internal class TestContent : File
    {

    }
}
