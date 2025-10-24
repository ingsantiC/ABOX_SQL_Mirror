namespace Adapting.Document.Tests.Registrars
{
    using System.IO;
    using System.Security.Principal;
    using System.Web;
    using System.Web.Hosting;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Events;
    using Core.Membership;
    using Core.TestHelpers;
    using Document.Registrars;
    using Document.Domain;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class EventRegistrarsFixture : ComplexTestBase
    {
        private MockRepository Mocks;

        private EventRegistrar eventRegistrar;

        protected IAuthorizationService AuthorizationService { get; set;}
       
        protected GenericPrincipal principal;
        

        protected IDocumentSettings DocumentSettings { get; set; }

        [SetUp]
        public void SetUp()
        {
            this.Mocks = new MockRepository();

            AuthorizationService = Mocks.DynamicMock<IAuthorizationService>();

            Container.Kernel.Register(Component.For<IAuthorizationService>().Instance(AuthorizationService));

            principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

           eventRegistrar = new EventRegistrar();

            DocumentSettings = Mocks.DynamicMock<IDocumentSettings>();
            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(DocumentSettings));
        }

        [Test]
        public void DeletingDocumentValidation_WithDocumentInStateRecord_ReturnsTrue()
        {
            var doc = new Document {Code = "doc01", IsRecord = true};
            var e = new DeleteEventArgs();

            TextWriter tw = new StringWriter();
            HttpWorkerRequest wr = new SimpleWorkerRequest("/", "c:\\Lab\\ecm-web\\trunk\\src\\Adapting.Network.Web\\", "default.aspx", string.Empty, tw);
            HttpContext.Current = new HttpContext(wr) {User = principal};

            using (Mocks.Record())
            {
                Expect.Call(AuthorizationService.CheckStaticAccess("Delete", principal, doc)).IgnoreArguments().Return(
                    true);
				SetupResult.For(DocumentSettings.HasCaseFolders).Return(false);

            }

            using (Mocks.Playback())
            {
                eventRegistrar.DocumentService_DeletingDocumentValidation(doc, e);

                Assert.AreEqual(e.Cancel, false);
            }

            HttpContext.Current = null;
        }

        [Test]
        public void DeletingDocumentValidation_WithNormalDocument_ReturnsTrue()
        {
            var doc = new Document { Code = "doc01", IsRecord = false };
            var e = new DeleteEventArgs();

            TextWriter tw = new StringWriter();
            HttpWorkerRequest wr = new SimpleWorkerRequest("/", "c:\\Lab\\ecm-web\\trunk\\src\\Adapting.Network.Web\\", "default.aspx", string.Empty, tw);
            HttpContext.Current = new HttpContext(wr) {User = principal};

            using (Mocks.Record())
            {
                Expect.Call(AuthorizationService.CheckStaticAccess("Delete", principal, doc)).IgnoreArguments().Return(
                    true);
                SetupResult.For(DocumentSettings.HasCaseFolders).Return(false);
            }
            using (Mocks.Playback())
            {
                eventRegistrar.DocumentService_DeletingDocumentValidation(doc, e);

                Assert.AreEqual(e.Cancel, false);
            }

            HttpContext.Current = null;
        }

        [Test]
        public void DeletingDocumentValidation_WithOutDeletePermissions_ReturnsFalse()
        {
            var doc = new Document { Code = "doc01", IsRecord = false, Title = new CultureString("es_Es","Título")};
            var e = new DeleteEventArgs();

            TextWriter tw = new StringWriter();
            HttpWorkerRequest wr = new SimpleWorkerRequest("/", "c:\\Lab\\ecm-web\\trunk\\src\\Adapting.Network.Web\\", "default.aspx", string.Empty, tw);
            HttpContext.Current = new HttpContext(wr) {User = principal};

            using (Mocks.Record())
            {
                Expect.Call(AuthorizationService.CheckStaticAccess("Delete", principal, doc)).IgnoreArguments().Return(
                    false);
                SetupResult.For(DocumentSettings.HasCaseFolders).Return(false);
            }
            using (Mocks.Playback())
            {
                eventRegistrar.DocumentService_DeletingDocumentValidation(doc, e);

                Assert.AreEqual(e.Cancel, true);
            }

            HttpContext.Current = null;
        }

    }
}
