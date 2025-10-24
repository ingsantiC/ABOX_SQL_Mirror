namespace Adapting.Network.Tests.Controllers
{
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Network.Controllers;
    using Network.Web.Models.Membership;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Adapting.Core.Web.Extensions;

    /// <summary>
    /// TODO :: Estos tests son bastante simplones y no prueban todo a fondo, habría que darles otra vuelta.
    /// </summary>
    [TestFixture]
    public class PermissionsControllerFixture : NetworkBaseControllerFixture
    {        
        private PermissionsController controller;
        private string titleStep1, titleStep2;
        [SetUp]
        public void PermissionsControllerFixtureSetup()
        {
            Container.Register(Component.For<PermissionsController>());

            UserService.SaveRole(new Role { Name = "All", Code = Role.All });
            UserService.SaveRole(new Role { Name = "Registered", Code = Role.Registered });

            controller = Container.Resolve<PermissionsController>();
            
            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();

            titleStep1 = string.Format("{0},{1}", controller.Resource("Core, AssignPermissions"),controller.Resource("Core, Step", 1, 3));
            titleStep2 = string.Format("{0},{1}", controller.Resource("Core, AssignPermissions"), controller.Resource("Core, Step", 2, 3));
        }

        [Test]
        public void SetPermissionsProcessFixture()
        {

            using (Mocks.Record())
            {
                SetupResult.For(this.CoreSettings.AllowedModules).Return("Network,News,Document,");
            }

            using (Mocks.Playback())
            {
                var result = controller.Step1(new ListInfo()) as ViewResult;

                Assert.That(result.ViewName == "Step1");
                Assert.That(result.ViewData.Model !=null);
                var resultModel = result.ViewData.Model as PermissionViewModel;

                Assert.That(resultModel!=null);
                Assert.That(resultModel.PageInfo.Title== titleStep1);

                this.Form["ids_check"] = "Organization,User";
                result = controller.Step2(this.Form) as ViewResult;

                Assert.That(result!=null);
                Assert.That(result.ViewName=="Step2");

                resultModel = result.ViewData.Model as PermissionViewModel;
                Assert.That(resultModel.PageInfo.Title == titleStep2);
                Assert.That(resultModel.SelectedEntities.Count==2);

                result = controller.Step3(this.Form) as ViewResult;

                Assert.That(result!=null);
                Assert.That(result.ViewName=="Step2");
                Assert.That(result.ViewData.ModelState.IsValid==false);
                Assert.That(result.ViewData.ModelState.ContainsKey("picker-target-holder"));
                resultModel = result.ViewData.Model as PermissionViewModel;
                Assert.That(resultModel.PageInfo.Title == titleStep2);
                Assert.That(resultModel.SelectedEntities.Count == 2);
            }
        }

        [Test]
        public void UpdatePermissionsWithBadParameters()
        {
            using (Mocks.Record())
            {
                SetupResult.For(this.CoreSettings.AllowedModules).Return("Network,News,Document,");

            }

            using (Mocks.Playback())
            {
                this.Form["selectedEntitiesNames"] = "Organization,User";
                this.Form["hRoles"] = "role1"; // Role consultor
                this.Form["hUsers"] = "user1";
                this.Form["hOrganizations"] = "org1";

                var result = controller.Set(this.Form) as RedirectToRouteResult;

                Assert.That(result!=null);
                Assert.That((string) result.RouteValues["action"] == "Step1");
            }
        }

        [Test]
        public void CanUpdatePermissionsWithOutLostOtherPermissions()
        {
            var role7 = this.UserService.GetRole("role7");
            var user2Role = this.UserService.GetRole("u2");
            var organization1Role = this.UserService.GetRole("o1");

            using (Mocks.Record())
            {
                SetupResult.For(this.CoreSettings.AllowedModules).Return("Network,News,Document,");
                Expect.Call(() => this.AuthorizationServiceMock.DeleteAllPermissions(role7, "Organization"));
                Expect.Call(() => this.AuthorizationServiceMock.DeleteAllPermissions(role7, "User"));
                //Expect.Call(() => this.AuthorizationServiceMock.DeleteAllPermissions(user2Role, "Organization"));
                //Expect.Call(() => this.AuthorizationServiceMock.DeleteAllPermissions(user2Role, "User"));
                //Expect.Call(() => this.AuthorizationServiceMock.DeleteAllPermissions(organization1Role, "Organization"));
                //Expect.Call(() => this.AuthorizationServiceMock.DeleteAllPermissions(organization1Role, "User"));
            }

            using (Mocks.Playback())
            {
                this.Form["selectedEntitiesNames"] = "Organization,User";
                this.Form["hRoles"] = "B36E8C8B-CFB4-4A41-891C-033A66B403B1"; // Role consultor
                this.Form["hUsers"] = "CDB02AFF-93B4-47DE-A25B-57A95F1DE071";
                this.Form["hOrganizations"] = "9D04E9E8-8596-4296-962C-F1B161741986";

                this.Form["Organization_View_r_B36E8C8B-CFB4-4A41-891C-033A66B403B1"] = "true";
                this.Form["Organization_New_r_B36E8C8B-CFB4-4A41-891C-033A66B403B1"] = "true";
                this.Form["Organization_Edit_r_B36E8C8B-CFB4-4A41-891C-033A66B403B1"] = "false";
                this.Form["User_View_r_B36E8C8B-CFB4-4A41-891C-033A66B403B1"] = "true";
                this.Form["User_New_r_B36E8C8B-CFB4-4A41-891C-033A66B403B1"] = "true";
                this.Form["User_Edit_r_B36E8C8B-CFB4-4A41-891C-033A66B403B1"] = "false";

                this.Form["Organization_View_u_CDB02AFF-93B4-47DE-A25B-57A95F1DE071"] = "true";
                this.Form["Organization_New_u_CDB02AFF-93B4-47DE-A25B-57A95F1DE071"] = "true";
                this.Form["Organization_Edit_u_CDB02AFF-93B4-47DE-A25B-57A95F1DE071"] = "false";
                this.Form["User_View_u_CDB02AFF-93B4-47DE-A25B-57A95F1DE071"] = "true";
                this.Form["User_New_u_CDB02AFF-93B4-47DE-A25B-57A95F1DE071"] = "true";
                this.Form["User_Edit_u_CDB02AFF-93B4-47DE-A25B-57A95F1DE071"] = "false";

                this.Form["Organization_View_o_0703C7E6-EF20-4F47-B1B5-58638EA667CC"] = "true";
                this.Form["Organization_New_o_0703C7E6-EF20-4F47-B1B5-58638EA667CC"] = "true";
                this.Form["Organization_Edit_o_0703C7E6-EF20-4F47-B1B5-58638EA667CC"] = "false";
                this.Form["User_View_o_0703C7E6-EF20-4F47-B1B5-58638EA667CC"] = "true";
                this.Form["User_New_o_0703C7E6-EF20-4F47-B1B5-58638EA667CC"] = "true";
                this.Form["User_Edit_o_0703C7E6-EF20-4F47-B1B5-58638EA667CC"] = "false";

                this.Form["Organization_View_o_9D04E9E8-8596-4296-962C-F1B161741986"] = "true";
                this.Form["Organization_New_o_9D04E9E8-8596-4296-962C-F1B161741986"] = "true";
                this.Form["Organization_Edit_o_9D04E9E8-8596-4296-962C-F1B161741986"] = "false";
                this.Form["User_View_o_9D04E9E8-8596-4296-962C-F1B161741986"] = "true";
                this.Form["User_New_o_9D04E9E8-8596-4296-962C-F1B161741986"] = "true";
                this.Form["User_Edit_o_9D04E9E8-8596-4296-962C-F1B161741986"] = "false";

                var result = controller.Set(this.Form) as ViewResult;

                Assert.That(this.UserService.GetRole("o9d04e9e8-8596-4296-962c-f1b161741986") != null, "No se ha creado el role oculto para la Organización 2");
            }
        }

        [Test]
        public void RoleConsultorCanViewAndCreateOrganizations()
        {
            using (Mocks.Record())
            {                
                SetupResult.For(this.CoreSettings.AllowedModules).Return("Network,News,Document,");                
            }

            using (Mocks.Playback())
            {
                this.Form["selectedEntitiesNames"] = "Organization,";
                this.Form["hRoles"] = "7"; // Role consultor
                this.Form["Organization_View_r_7"] = "true";
                this.Form["Organization_New_r_7"] = "true";
                this.Form["Organization_Edit_r_7"] = "false";

            }

            Mocks.VerifyAll();
        }        
    }
}
