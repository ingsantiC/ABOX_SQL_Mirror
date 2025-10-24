namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Castle.MicroKernel.Registration;
    using Network.Web.Controllers;
    using NUnit.Framework;
    using Services;

    [TestFixture]
    public class StaticPermissionsControllerFixture : NetworkBaseControllerFixture
    {
        private StaticPermissionsController controller;

        private Role role1;
        private Role roleUser2;
        private StaticContent content,content1,content2;
        private PermissionCollection permisionsRole1Content1;
        private PermissionCollection permisionsRole2Conten1;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<StaticPermissionsController>());

            controller = Container.Resolve<StaticPermissionsController>();

            Builder.InitializeController(controller);
            CreateTestData();
        }        

        private void CreateTestData()
        {
            content = new TestContent {Name = "content1"};
            content1 = new TestContent {Name = "content 1.1"};
            content2 = new TestContent {Name = "content 1.1.1"};

            content.AddChildren(content1);
            content1.AddChildren(content2);

            role1 = UserService.GetRole(Role.All);
            roleUser2 = UserService.GetRole("role2");
            
            permisionsRole1Content1 = new PermissionCollection("View, Edit, Delete");
            permisionsRole2Conten1 = new PermissionCollection("");

            Form = new FormCollection();
            Form["staticContentsIds"] = new Guid().ToString();
            Form["hRoles"] = "1658fed5-ef2a-40cc-a322-29e170124793,"; // TODOS
            Form["hUsers"] = "911843f4-c638-4e86-a466-2d7b043afc39,"; // Registrados
        }
        
    }
}