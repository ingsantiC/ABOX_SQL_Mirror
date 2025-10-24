namespace Adapting.Document.Tests.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Core.Contents;
    using Core.Membership;
    using Core.TestHelpers;
    using Core.TestHelpers.Web;
    using Document.Domain;
    using Document.Helpers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class TreePermissionsReportRendererFixture : ComplexTestBase
    {

        private IAuthorizationService autorizationService;
        private HtmlHelper helper;
        private MockRepository mocks;
        private StaticPermissionCollection totalPermission, ViewAndEditPerimission, viewPermission, nothingPermission;
        private IList<INode> rootFolders;
        private INode rootFolder, sub1Root, sub2Root, sub11Root, sub111Root, sub21Root, sub22Root, sub221Root;
        private Role role1;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();
            autorizationService = mocks.DynamicMock<IAuthorizationService>();

            Container.Register(Component.For<IAuthorizationService>().Instance(autorizationService));

            helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());
            CreateTestData();

            SetupResult.For(autorizationService.GetContentPermissionLevel(totalPermission)).Return(ContentPermissionLevel.Total);
            SetupResult.For(autorizationService.GetContentPermissionLevel(ViewAndEditPerimission)).Return(ContentPermissionLevel.Modify);
            SetupResult.For(autorizationService.GetContentPermissionLevel(viewPermission)).Return(ContentPermissionLevel.Access);
            SetupResult.For(autorizationService.GetContentPermissionLevel(nothingPermission)).Return(ContentPermissionLevel.Inherit);
        }
        /// <summary>
        /// -root(Total)
        ///    |-sub1Root(Modify)
        ///    |     |-sub11Root(None)
        ///    |         |-sub111Root(None)
        ///    |-sub2Root(Access)
        ///         |-sub21Root(Modify)
        ///         |-sub22Root(Total)
        ///             |-sub221Root(Inherit)
        /// </summary>
        [Test]
        public void CreateTreeFixture()
        {
            var renderer = new TreePermissionsReportRenderer<INode, Guid>(this.rootFolders, c => c.Name, role1, 2);

            using (mocks.Record())
            {
            }


            using (mocks.Playback())
            {
                const string expect = "<ul id='browser' class='ul'><li id=\"558df6c9-7304-43d8-a396-18782de544e2\" class=\"open\"><span class='Inherit'>root</span><ul><li id=\"391f11ea-4a62-45fd-ade0-a523f50f1a19\" class=\"hasChildren \"><span class='Inherit'>Sub1</span><ul></ul></li><li id=\"92d49081-8d30-4cf8-856a-fc2f90cfdf16\" class=\"hasChildren \"><span class='Inherit'>Sub2</span><ul></ul></li></ul></li></ul>";

                var result = renderer.Render("browser", "li", "ul", string.Empty, string.Empty, helper, false);

                Assert.AreEqual(expect, result.ToHtmlString());
            }

        }

        private void CreateTestData()
        {
            role1 = new Role { Name = "Test Role" };
            totalPermission = new StaticPermissionCollection(string.Format("{0}, {1}, {2}", ContentPermissionType.View, ContentPermissionType.Edit, ContentPermissionType.Delete));
            ViewAndEditPerimission = new StaticPermissionCollection(string.Format("{0}, {1}", ContentPermissionType.View, ContentPermissionType.Edit));
            viewPermission = new StaticPermissionCollection(string.Format("{0},", ContentPermissionType.View));
            nothingPermission = new StaticPermissionCollection();
           
            rootFolders = new List<INode>();

            rootFolder = new Folder { Title = new CultureString("es", "root"), Code = "1" };
            rootFolder.GetType().GetProperty("Id").SetValue(rootFolder, new Guid("558DF6C9-7304-43D8-A396-18782DE544E2"), null);

            sub1Root = new Folder { Title = new CultureString("es", "Sub1"), Code = "1.1" };
            sub2Root = new Folder { Title = new CultureString("es", "Sub2"), Code = "1.2" };
            sub1Root.GetType().GetProperty("Id").SetValue(sub1Root, new Guid("391F11EA-4A62-45FD-ADE0-A523F50F1A19"), null);
            sub2Root.GetType().GetProperty("Id").SetValue(sub2Root, new Guid("92D49081-8D30-4CF8-856A-FC2F90CFDF16"), null);


            rootFolder.AddChildren(sub1Root);
            rootFolder.AddChildren(sub2Root);

            sub11Root = new Folder { Title = new CultureString("es", "Sub 1.1.1"), Code = "1.1.1" };
            sub111Root = new Folder { Title = new CultureString("es", "Sub 1.1.1.1"), Code = "1.1.1.1" };
            sub11Root.GetType().GetProperty("Id").SetValue(sub11Root, new Guid("67AAC321-1184-4E4C-9E2C-FAC8B225BA3E"), null);
            sub111Root.GetType().GetProperty("Id").SetValue(sub111Root, new Guid("F0DA3C70-D066-4E4E-BA48-4013A45303E8"), null);


            sub1Root.AddChildren(sub11Root);
            sub11Root.AddChildren(sub111Root);

            sub21Root = new Folder { Title = new CultureString("es", "Sub 1.2.1"), Code = "1.2.1" };
            sub22Root = new Folder { Title = new CultureString("es", "Sub 1.2.2"), Code = "1.2.2" };
            sub21Root.GetType().GetProperty("Id").SetValue(sub21Root, new Guid("8CDA3B13-B414-4FE6-8285-7753258A903D"), null);
            sub22Root.GetType().GetProperty("Id").SetValue(sub22Root, new Guid("F12F0C05-92AF-4E29-B472-B4CCB361CDB9"), null);


            sub2Root.AddChildren(sub21Root);
            sub2Root.AddChildren(sub22Root);

            sub221Root = new Folder { Title = new CultureString("es", "Sub 1.2.2.1"), Code = "1.2.2.1" };
            sub221Root.GetType().GetProperty("Id").SetValue(sub221Root, new Guid("8ECDEAE9-41CA-4CBE-BD11-D465257347EB"), null);

            sub22Root.AddChildren(sub221Root);

            rootFolders.Add(rootFolder);

        }

    }
}
