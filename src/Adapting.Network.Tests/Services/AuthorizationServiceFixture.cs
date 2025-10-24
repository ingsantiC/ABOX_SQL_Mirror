namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Adapting.Core.Portal;
    using Adapting.Core.Data;
    using Castle.MicroKernel.Registration;
    using Common.Data;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Common.Interfaces;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class AuthorizationServiceFixture : BaseTest
    {
        private MockRepository mocks;
        private IRepository<ContentPermission> staticPermissionRepository;
        private IRepository<Permission> permissionRepository;
        private IRepository<Role> roleRepository;
        private IRepository<User> userRepository;
        private IRepository<AclCacheHierarchy> aclCacheHierarchyRepository;
        private IContentRepository<StaticContent> staticContentRepository;
        private IContentService contentService;

        [SetUp]
        public override void Init()
        {
            base.Init();

            mocks = new MockRepository();

            staticPermissionRepository = mocks.DynamicMock<IRepository<ContentPermission>>();
            permissionRepository = mocks.DynamicMock<IRepository<Permission>>();
            roleRepository = mocks.DynamicMock<IRepository<Role>>();
            userRepository = mocks.DynamicMock<IRepository<User>>();
            aclCacheHierarchyRepository = mocks.DynamicMock<IRepository<AclCacheHierarchy>>();
            staticContentRepository = mocks.DynamicMock<IContentRepository<StaticContent>>();
            contentService = mocks.DynamicMock<IContentService>();

            Container.Kernel.Register(Component.For<IContentService>().Instance(contentService));
        }

        [Test]
        public void CheckAccess_WithPrincipals_ReturnsExpected()
        {
            var u1 = new User { UserName = "Test" };
            var u2 = new User { UserName = "Test2" };

            var r1 = new Role { Code = "R1" };
            var r2 = new Role { Code = "R2" };

            u1.Roles.Add(r1);
            u2.Roles.Add(r2);

            var p1 = new TestPrincipal(u1);
            var p2 = new TestPrincipal(u2);

            var perm1 = new Permission { Allow = true, Entity = "C1", Action = "View", Role = r1 };
            var perm2 = new Permission { Allow = true, Entity = "C1", Action = "Edit", Role = r1 };

            var authorizationService = new AuthorizationService(permissionRepository, null, null, userRepository, null, null, null,null);

            using (mocks.Record())
            {
                Expect.Call(userRepository.FindOne(null)).IgnoreArguments().Return(u1);

                Expect.Call(permissionRepository.FindAll()).Return(new List<Permission> { perm1, perm2 }.AsQueryable()).
                    Repeat.Twice();
            }

            using (mocks.Playback())
            {
                Assert.That(authorizationService.CheckAccess(p1, new[] { "C1_Edit", "C1_View" }));
                Assert.That(!authorizationService.CheckAccess(p2, new[] { "C2_Edit", "C2_View" }));
            }
        }

       
        [Test]
        public void GetAllowedModulesByUser_WithPrincipal_ReturnsExpected()
        {
            var role1 = new Role { Name = "role1", Code = "role1" };
            var role2 = new Role { Name = "role2", Code = "role2" };
            var role3 = new Role { Name = "role3", Code = "role3" };
            var roles = new List<Role> { role1, role2, role3 };

            var permissions = new List<Permission>();

            var p1 = new Permission { Allow = true, Module = "Core", Role = role1, Action = "Users_View" };
            var p2 = new Permission { Allow = true, Module = "Core", Role = role2, Action = "Users_View" };
            var p3 = new Permission { Allow = true, Module = "News", Role = role2, Action = "Users_View" };
            var p4 = new Permission { Allow = true, Module = "Document", Role = role3, Action = "Users_View" };

            permissions.Add(p1);
            permissions.Add(p2);
            permissions.Add(p3);
            permissions.Add(p4);

            var user = new User { Roles = roles };

            var principal = new TestPrincipal(user);

            var authorizationService = new AuthorizationService(permissionRepository, null, roleRepository, userRepository, null, null, null,null);

            var expected = new List<string> { "Core", "News", "Document" };

            using (mocks.Record())
            {
                Expect.Call(permissionRepository.FindAll()).IgnoreArguments().Return(permissions.AsQueryable());
                Expect.Call(userRepository.FindOne(null)).IgnoreArguments().Return(user);
            }

            using (mocks.Playback())
            {
                Assert.AreEqual(expected, authorizationService.GetAllowedModulesByUser(principal));
            }
        }

        [Test]
        public void GetAllowedModulesByUser_ForSuperuser_IsAllModules()
        {
            var role1 = new Role { Name = "super", Code = Role.SuperUser };
            var role2 = new Role { Name = "partner", Code = Role.Partner };
            var roles = new List<Role> { role1, role2 };

            var user = new User { Roles = roles };

            var principal = new TestPrincipal(user);

            var moduleRepository = mocks.DynamicMock<IRepository<IModule>>();

            var authorizationService = new AuthorizationService(permissionRepository, null, roleRepository, userRepository, moduleRepository, null, null,null);

            var expected = new List<string> { "Core", "News", "Document" };

            using (mocks.Record())
            {
                moduleRepository.Expect(m => m.FindAll()).Return(new List<IModule>
                                                                     {
                                                                         new TestModule("Core"),
                                                                         new TestModule("News"),
                                                                         new TestModule("Document")
                                                                     }.AsQueryable());
            }

            using (mocks.Playback())
            {
                Assert.AreEqual(expected, authorizationService.GetAllowedModulesByUser(principal));
            }
        }


        [Test]
        public void GetOwnStaticPermissions()
        {
            var role1 = new Role { Code = "COM", Name = "Comercial" };

            var actionNames = new List<string> { "View", "Edit", "Delete" };
            var sc1 = new TestContent { ActionNames = actionNames };

            var staticPermission1 = new ContentPermission { ViewPermission = true, EditPermission = false, DeletePermission = true, StaticContent = sc1, Role = role1 };

            IList<ContentPermission> staticPermissions = new List<ContentPermission> { staticPermission1 };

            var authorizationService = new AuthorizationService(null, staticPermissionRepository, roleRepository, null, null, null, null, null);

            using (mocks.Record())
            {
                Expect.Call(staticPermissionRepository.FindAll()).Return(staticPermissions.AsQueryable());
            }

            using (mocks.Playback())
            {
                var result = authorizationService.GetLocalStaticPermission(sc1, role1);


                Assert.IsTrue(result[0].View);
                Assert.IsTrue(result[0].Delete);
            }
        }

        [Test]
        [Ignore("No sigue la lógica actual de los permisos")]
        public void GetAllStaticPermissions_ByUserWithHierarchy_InheritsPermissions()
        {
            var role2 = new Role { Code = "role2", Name = "R2" };
            var roleUser = new Role { Code = "userRole1", Name = "UR1" };

            var user = new User { Roles = new List<Role> { role2, roleUser } };
            user.GetType().GetProperty("Id").SetValue(user, new Guid("50CD2EAD-4330-4AC6-9468-B220E65832CD"), null);

            var actionNames = new List<string> { "View", "Edit", "Delete" };
            var sc1 = new TestContent { Name = "Content1", ActionNames = actionNames };
            var sc2 = new TestContent { Name = "Content2", ActionNames = actionNames };

            sc1.AddChildren(sc2);

            // Permisos role2
            var sc1_r2_view_deny = new ContentPermission { ViewPermission = false, EditPermission = false, DeletePermission = false, StaticContent = sc1, Role = role2 };

            var sc2_ruser_edit_deny = new ContentPermission { ViewPermission = true, EditPermission = false, StaticContent = sc2, Role = roleUser };


            var permSc1R2 = new List<ContentPermission> { sc1_r2_view_deny };
            var permSc2Ruser = new List<ContentPermission> { sc2_ruser_edit_deny };

            var authorizationService = new AuthorizationService(null, staticPermissionRepository, roleRepository, null,
                                                                null, aclCacheHierarchyRepository,
                                                                null, null) { ContentService = contentService };

            var allPermissions = permSc1R2.Concat(permSc2Ruser);

            using (mocks.Record())
            {
                Expect.Call(this.staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(
                    allPermissions.Where(x => x.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(this.staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(
                    allPermissions.Where(x => x.StaticContent == sc1).ToList()).Repeat.Once();



                Expect.Call(roleRepository.GetBySpec(new { Code = "role2" })).IgnoreArguments().Return(role2).Repeat.Once();
                Expect.Call(roleRepository.GetBySpec(new { Code = "userRole1" })).IgnoreArguments().Return(roleUser).Repeat.Once();

                Expect.Call(roleRepository.GetBySpec(new { Code = "role2" })).IgnoreArguments().Return(role2).Repeat.Once();
                Expect.Call(roleRepository.GetBySpec(new { Code = "userRole1" })).IgnoreArguments().Return(roleUser).Repeat.Once();


            }

            using (mocks.Playback())
            {
                authorizationService.RebuildPermissionCache(sc2);
                var result = authorizationService.GetAllStaticPermissions(sc2, user);

                //Assert.That(!result.ContainsKey("Delete"));
                //Assert.That(result.ContainsKey("View"));
                //Assert.That(result.ContainsKey("Edit"));
            }

            mocks.VerifyAll();
        }


        [Test]
        [Ignore("No sigue la lógica actual de los permisos")]
        public void GetStaticAccess_WithRestrictedPermissions_ExpectedPermissions()
        {
            var role1 = new Role { Code = "role1", Name = "R1" };
            var role2 = new Role { Code = "role2", Name = "R2" };

            var user = new User { Roles = new List<Role> { role1, role2 } };
            user.GetType().GetProperty("Id").SetValue(user, new Guid("E223070C-16B4-4A3E-B37E-DB93966D51CE"), null);

            var actionNames = new List<string> { "View", "Edit", "Delete" };
            var sc1 = new TestContent { Name = "Content1", ActionNames = actionNames };

            var sc1_r1_view_allow = new ContentPermission { ViewPermission = true, EditPermission = false, DeletePermission = true, StaticContent = sc1, Role = role1 };
            //var sc1_r1_edit_deny = new ContentPermission { Allow = false, PermissionName = "Edit", StaticContent = sc1, Role = role1 };
            //var sc1_r2_edit_allow = new ContentPermission { Allow = true, PermissionName = "Edit", StaticContent = sc1, Role = role2 };

            var permSc1R1 = new List<ContentPermission> { sc1_r1_view_allow };

            var authorizationService = new AuthorizationService(null, staticPermissionRepository, roleRepository, null,
                                                                null, aclCacheHierarchyRepository,
                                                                null, null) { ContentService = contentService };

            var allPermissions = permSc1R1;

            using (mocks.Record())
            {
                Expect.Call(this.staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(allPermissions.ToList());
                Expect.Call(roleRepository.GetBySpec(new { Code = "role2" })).IgnoreArguments().Return(role2).Repeat.Once();
                Expect.Call(roleRepository.GetBySpec(new { Code = "role1" })).IgnoreArguments().Return(role1).Repeat.Once();

                Expect.Call(roleRepository.GetBySpec(new { Code = "role1" })).IgnoreArguments().Return(role1).Repeat.Once();
                Expect.Call(roleRepository.GetBySpec(new { Code = "role2" })).IgnoreArguments().Return(role2).Repeat.Once();

            }

            using (mocks.Playback())
            {
                authorizationService.RebuildPermissionCache(sc1);
                var result = authorizationService.GetAllStaticPermissions(sc1, user);

                //Assert.That(result.ContainsKey("View"));
                Assert.IsTrue(result[0].View);

                //Assert.That(result.ContainsKey("Edit"));
                Assert.IsTrue(result[0].Edit);
            }

            mocks.VerifyAll();
        }

        [Test]
        public void Allow_IgnoringData_SavesPermission()
        {
            var r1 = new Role { Name = "Role 1", Code = "R1" };

            var authorizationService = new AuthorizationService(permissionRepository, null, null, null, null, null, null,null);

            var value = new PermissionValue("Entity1", "View");

            using (mocks.Record())
            {
                Expect.Call(permissionRepository.SaveOrUpdate(null)).IgnoreArguments().Return(null);
            }

            using (mocks.Playback())
            {
                authorizationService.Allow(r1, value, "Network");
            }
        }

        /// <summary>
        /// SC1 (+V+E+D) -> SC2 (-E-D) -> SC3 (+E) -> SC4 (-E) => SC4 hereda (VE) y tiene (V)
        /// </summary>
        [Test]
        [Ignore("No sigue la lógica actual de los permisos")]
        public void GetInheritedStaticPermissionsCase1()
        {
            var role1 = new Role { Code = "COM", Name = "Comercial" };

            var actionNames = new List<string> { "View", "Edit", "Delete" };
            var sc1 = new TestContent { ActionNames = actionNames, Name = "sc1" };
            var sc2 = new TestContent { ActionNames = actionNames, Name = "sc2", Parent = sc1 };
            var sc3 = new TestContent { ActionNames = actionNames, Name = "sc3", Parent = sc2 };
            var sc4 = new TestContent { ActionNames = actionNames, Name = "sc4", Parent = sc3 };

            var staticPermission1 = new ContentPermission { ViewPermission = true, EditPermission = true, DeletePermission = true, StaticContent = sc1, Role = role1 };

            var staticPermission5 = new ContentPermission { EditPermission = false, DeletePermission = false, StaticContent = sc2, Role = role1 };

            var staticPermission8 = new ContentPermission { EditPermission = true, StaticContent = sc3, Role = role1 };

            var staticPermission11 = new ContentPermission { EditPermission = false, StaticContent = sc4, Role = role1 };

            IList<ContentPermission> staticPermissions = new List<ContentPermission>
                                                             {
                                                                 staticPermission1,
                                                                 staticPermission5,
                                                                 staticPermission8,
                                                                 staticPermission11
                                                             };

            var authorizationService = new AuthorizationService(null, staticPermissionRepository, roleRepository, null,
                                                                null, aclCacheHierarchyRepository,
                                                                null, null) { ContentService = this.contentService };
            using (mocks.Record())
            {
                // Hay que ponerlos uno por uno y por orden... limitaciones de los Mocks
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc3).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc4).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc3).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();


                Expect.Call(roleRepository.GetBySpec(new { Code = "COM" })).IgnoreArguments().Return(role1);

            }

            using (mocks.Playback())
            {
                //Esto se hace ya que estamos presuponiendo que la cache ya esta regenerada.
                authorizationService.RebuildPermissionCache(sc3);
                authorizationService.RebuildPermissionCache(sc4);

                var result = authorizationService.GetInheritedStaticPermissions(sc4, role1.Code);

                Assert.AreEqual(3, result.Count);
                Assert.IsTrue(result[0].View);
                Assert.IsTrue(result[0].Edit);
                Assert.IsFalse(result[0].Delete);


                //authorizationService.RebuildPermissionCache(sc4, null, false);

                var result2 = authorizationService.GetAllStaticPermissions(sc4, role1.Code);

                Assert.AreEqual(3, result2.Count);
                Assert.IsTrue(result2[0].View);
                Assert.IsFalse(result2[0].Edit);
                Assert.IsFalse(result2[0].Delete);
            }
        }

        /// <summary>
        /// SC1 (+V+E+D) -> SC2 (-E-D) -> SC3 (+E) -> SC4 (-E) => SC4 hereda (VE) y tiene (V)
        /// </summary>
        [Test]
        [Ignore("No sigue la lógica actual de los permisos")]
        public void GetInheritedStaticPermissionsCase1Recursive()
        {
            var role1 = new Role { Code = "COM", Name = "Comercial" };

            var actionNames = new List<string> { "View", "Edit", "Delete" };
            var sc1 = new TestContent { ActionNames = actionNames, Name = "sc1" };
            var sc2 = new TestContent { ActionNames = actionNames, Name = "sc2", Parent = sc1 };
            var sc3 = new TestContent { ActionNames = actionNames, Name = "sc3", Parent = sc2 };
            var sc4 = new TestContent { ActionNames = actionNames, Name = "sc4", Parent = sc3 };

            var staticPermission1 = new ContentPermission { ViewPermission = true, EditPermission = true, DeletePermission = true, StaticContent = sc1, Role = role1 };

            var staticPermission5 = new ContentPermission { EditPermission = false, DeletePermission = false, StaticContent = sc2, Role = role1 };

            var staticPermission8 = new ContentPermission { EditPermission = true, StaticContent = sc3, Role = role1 };

            var staticPermission11 = new ContentPermission { EditPermission = false, StaticContent = sc4, Role = role1 };

            IList<ContentPermission> staticPermissions = new List<ContentPermission>
                                                             {
                                                                 staticPermission1,
                                                                 staticPermission5,
                                                                 staticPermission8,
                                                                 staticPermission11
                                                             };

            var authorizationService = new AuthorizationService(null, staticPermissionRepository, roleRepository, null,
                                                                null, aclCacheHierarchyRepository,
                                                                null, null) { ContentService = this.contentService };
            using (mocks.Record())
            {
                // Hay que ponerlos uno por uno y por orden... limitaciones de los Mocks
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc3).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc4).ToList()).Repeat.Once();

                SetupResult.For(this.contentService.FindAllContents()).IgnoreArguments().Return(
                    new List<StaticContent> { sc1, sc2, sc3, sc4 }.AsQueryable());

                Expect.Call(roleRepository.GetBySpec(new { Code = "COM" })).IgnoreArguments().Return(role1);

            }

            using (mocks.Playback())
            {
                authorizationService.RebuildPermissionCache(sc1);

                var result = authorizationService.GetInheritedStaticPermissions(sc4, role1.Code);

                Assert.AreEqual(3, result.Count);
                Assert.IsTrue(result[0].View);
                Assert.IsTrue(result[0].Edit);
                Assert.IsFalse(result[0].Delete);


                //authorizationService.RebuildPermissionCache(sc4, null, false);

                var result2 = authorizationService.GetAllStaticPermissions(sc4, role1.Code);

                Assert.AreEqual(3, result2.Count);
                Assert.IsTrue(result2[0].View);
                Assert.IsFalse(result2[0].Edit);
                Assert.IsFalse(result2[0].Delete);
            }
        }

        /// <summary>
        /// SC1 (-) -> SC2 (+V+E+D) -> SC3 (-V-E) -> SC4 (-D) ==> SC4 hereda (D) y tiene (-)
        /// </summary>
        [Test]
        [Ignore("No sigue la lógica actual de los permisos")]
        public void GetInheritedStaticPermissionsCase2()
        {
            var role1 = new Role { Code = "role1", Name = "Comercial" };

            var actionNames = new List<string> { "View", "Edit", "Delete" };
            var sc1 = new TestContent { ActionNames = actionNames, Name = "sc1" };
            var sc2 = new TestContent { ActionNames = actionNames, Name = "sc2", Parent = sc1 };
            var sc3 = new TestContent { ActionNames = actionNames, Name = "sc3", Parent = sc2 };
            var sc4 = new TestContent { ActionNames = actionNames, Name = "sc4", Parent = sc3 };

            sc1.AddChildren(sc2);
            sc2.AddChildren(sc3);
            sc3.AddChildren(sc4);

            var staticPermission4 = new ContentPermission { ViewPermission = true, EditPermission = true, DeletePermission = true, StaticContent = sc2, Role = role1 };

            var staticPermission7 = new ContentPermission { ViewPermission = false, EditPermission = false, StaticContent = sc3, Role = role1 };
            //var staticPermission8 = new ContentPermission { Allow = false, PermissionName = "Edit", StaticContent = sc3, Role = role1 };

            //var staticPermission12 = new ContentPermission { Allow = false, PermissionName = "Delete", StaticContent = sc4, Role = role1 };

            IList<ContentPermission> staticPermissions = new List<ContentPermission>
                                                             {
                                                                 staticPermission4,
                                                                 staticPermission7
                                                             };

            var authorizationService = new AuthorizationService(null, staticPermissionRepository, roleRepository, null,
                                                                null, aclCacheHierarchyRepository,
                                                                null, null) { ContentService = contentService };

            using (mocks.Record())
            {
                // Hay que ponerlos uno por uno y por orden... limitaciones de los Mocks
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc3).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();

                // Estas llamadas no son necesarias por el cambio del mapping en staticContent ya que la ACL ya esta creada y relacionada, asi q no se tiene q reconstruir.
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc3).ToList()).Repeat.Once();
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc4).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc3).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();

                Expect.Call(roleRepository.GetBySpec(new { Code = "role1" })).IgnoreArguments().Return(role1);

            }

            using (mocks.Playback())
            {
                authorizationService.RebuildPermissionCache(sc1);
                authorizationService.RebuildPermissionCache(sc2);
                authorizationService.RebuildPermissionCache(sc3);
                authorizationService.RebuildPermissionCache(sc4);
                // INHERITED
                var result1 = authorizationService.GetInheritedStaticPermissions(sc2, role1.Code);
                var result2 = authorizationService.GetInheritedStaticPermissions(sc3, role1.Code);
                var result3 = authorizationService.GetInheritedStaticPermissions(sc4, role1.Code);

                Assert.IsEmpty(result1);

                Assert.AreEqual(3, result2.Count);
                Assert.IsTrue(result2[0].View);
                Assert.IsTrue(result2[0].Edit);
                Assert.IsTrue(result2[0].Delete);

                Assert.AreEqual(3, result3.Count);
                Assert.IsFalse(result3[0].View);
                Assert.IsFalse(result3[0].Edit);
                Assert.IsTrue(result3[0].Delete);

                // ALL
                var resultB1 = authorizationService.GetAllStaticPermissions(sc2, role1.Code);
                var resultB2 = authorizationService.GetAllStaticPermissions(sc3, role1.Code);
                var resultB3 = authorizationService.GetAllStaticPermissions(sc4, role1.Code);

                Assert.AreEqual(3, resultB1.Count);
                Assert.IsTrue(resultB1[0].View);
                Assert.IsTrue(resultB1[0].Edit);
                Assert.IsTrue(resultB1[0].Delete);

                Assert.AreEqual(3, resultB2.Count);
                Assert.IsFalse(resultB2[0].View);
                Assert.IsFalse(resultB2[0].Edit);
                Assert.IsTrue(resultB2[0].Delete);

                Assert.AreEqual(3, resultB3.Count);
                Assert.IsFalse(resultB3[0].View);
                Assert.IsFalse(resultB3[0].Edit);
                Assert.IsFalse(resultB3[0].Delete);
            }
        }

        /// <summary>
        /// SC1: - -> SC2: +V+E -> SC3: -E+D -> SC4: -V+E-D ==> SC4 hereda (VD) y tiene (-)
        /// </summary>
        [Test]
        [Ignore("No sigue la lógica actual de los permisos")]
        public void GetInheritedStaticPermissionsCase3()
        {
            var role1 = new Role { Code = "role1", Name = "Comercial" };

            var actionNames = new List<string> { "View", "Edit", "Delete" };
            var sc1 = new TestContent { ActionNames = actionNames, Name = "sc1" };
            var sc2 = new TestContent { ActionNames = actionNames, Name = "sc2", Parent = sc1 };
            var sc3 = new TestContent { ActionNames = actionNames, Name = "sc3", Parent = sc2 };
            var sc4 = new TestContent { ActionNames = actionNames, Name = "sc4", Parent = sc3 };

            var staticPermission4 = new ContentPermission { ViewPermission = true, EditPermission = true, StaticContent = sc2, Role = role1 };
            //var staticPermission5 = new ContentPermission { Allow = true, PermissionName = "Edit", StaticContent = sc2, Role = role1 };

            var staticPermission8 = new ContentPermission { EditPermission = true, DeletePermission = true, StaticContent = sc3, Role = role1 };
            //var staticPermission9 = new ContentPermission { Allow = true, PermissionName = "Delete", StaticContent = sc3, Role = role1 };

            var staticPermission10 = new ContentPermission { ViewPermission = false, EditPermission = true, DeletePermission = false, StaticContent = sc4, Role = role1 };
            //var staticPermission11 = new ContentPermission { Allow = true, PermissionName = "Edit", StaticContent = sc4, Role = role1 };
            //var staticPermission12 = new ContentPermission { Allow = false, PermissionName = "Delete", StaticContent = sc4, Role = role1 };

            var authorizationService = new AuthorizationService(null, staticPermissionRepository, roleRepository, null,
                                                                null, aclCacheHierarchyRepository,
                                                                null, null) { ContentService = this.contentService };

            var staticPermissions = new List<ContentPermission>
                                        {
                                            staticPermission4,
                                            //staticPermission5,
                                            staticPermission8,
                                            //staticPermission9,
                                            staticPermission10,
                                            //staticPermission11,
                                            //staticPermission12
                                        };

            using (mocks.Record())
            {
                // Hay que ponerlos uno por uno y por orden... limitaciones de los Mocks
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc3).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();

                // Estas llamadas no son necesarias por el cambio del mapping en staticContent ya que la ACL ya esta creada y relacionada, asi q no se tiene q reconstruir.
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc3).ToList()).Repeat.Once();
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                //Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc4).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc3).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc2).ToList()).Repeat.Once();
                Expect.Call(staticPermissionRepository.FindBySpec(null)).IgnoreArguments().Return(staticPermissions.Where(s => s.StaticContent == sc1).ToList()).Repeat.Once();

                Expect.Call(roleRepository.GetBySpec(new { Code = "role1" })).IgnoreArguments().Return(role1);

            }

            using (mocks.Playback())
            {
                authorizationService.RebuildPermissionCache(sc1);
                authorizationService.RebuildPermissionCache(sc2);
                authorizationService.RebuildPermissionCache(sc3);
                authorizationService.RebuildPermissionCache(sc4);

                // Inherited
                var result1 = authorizationService.GetInheritedStaticPermissions(sc2, role1.Code);
                var result2 = authorizationService.GetInheritedStaticPermissions(sc3, role1.Code);
                var result3 = authorizationService.GetInheritedStaticPermissions(sc4, role1.Code);

                Assert.IsEmpty(result1);

                Assert.AreEqual(2, result2.Count);
                Assert.IsTrue(result2[0].View);
                Assert.IsTrue(result2[0].Edit);

                Assert.AreEqual(3, result3.Count);
                Assert.IsTrue(result3[0].View);
                Assert.IsFalse(result3[0].Edit);
                Assert.IsTrue(result3[0].Delete);

                // All
                var resultB1 = authorizationService.GetAllStaticPermissions(sc2, role1.Code);
                var resultB2 = authorizationService.GetAllStaticPermissions(sc3, role1.Code);
                var resultB3 = authorizationService.GetAllStaticPermissions(sc4, role1.Code);

                Assert.AreEqual(2, resultB1.Count);
                Assert.IsTrue(resultB1[0].View);
                Assert.IsTrue(resultB1[0].Edit);

                Assert.AreEqual(3, resultB2.Count);
                Assert.IsTrue(resultB2[0].View);
                Assert.IsFalse(resultB2[0].Edit);
                Assert.IsTrue(resultB2[0].Delete);

                Assert.AreEqual(3, result3.Count);
                Assert.IsFalse(resultB3[0].View);
                Assert.IsTrue(resultB3[0].Edit);
                Assert.IsFalse(resultB3[0].Delete);
            }
        }
        
        [Test]
        public void GetPermissions_ForRoleAndEntity_GetsAllPermissions()
        {
            var r1 = new Role { Name = "Role1", Code = "R1" };

            var p1 = new Permission { Allow = true, Entity = "entity1", Role = r1 };

            var testPermissionRepository = new TestPermissionRepository(new List<IPrincipal>(),
                                                                        new List<Role> { r1 },
                                                                        new List<Permission> { p1 });

            var authorizationService = new AuthorizationService(testPermissionRepository, null, null, null, null, null, null,null);

            var result = authorizationService.GetPermissions(r1);
            var result2 = authorizationService.GetPermissions(r1, "entity1");

            Assert.That(result.Count == 1);
            Assert.That(result2.Count == 1);
        }

        [Test]
        public void GetPermissions_ForPassiveUser_OnlyGetsPassivePermissions()
        {
            var passiveRole = new Role { Name = "Passive", Code = Role.Passive };
            var allRole = new Role { Name = "All", Code = Role.All };

            var user = new User { Roles = new List<Role> { passiveRole }, UserName = "userTest" };
            var principal = new TestPrincipal(user);

            var p1Passive = new Permission { Allow = true, Entity = "entity1", Role = passiveRole };
            var p2Passive = new Permission { Allow = true, Entity = "entity2", Role = passiveRole };
            var p3All = new Permission { Allow = true, Entity = "entity3", Role = allRole };

            var testPermissionRepository = new TestPermissionRepository(new List<IPrincipal> { principal },
                                                                        new List<Role> { passiveRole },
                                                                        new List<Permission> { p1Passive, p2Passive, p3All });

            var authorizationService = new AuthorizationService(testPermissionRepository, null, null, userRepository, null, null, null, null);

            using (mocks.Record())
            {
                Expect.Call(userRepository.FindOne(x => x.UserName == user.UserName)).IgnoreArguments().Return(user);
            }

            using (mocks.Playback())
            {
                var result = authorizationService.GetPermissions(principal);

                Assert.AreEqual(2, result.Count());
            }
        }

        [Test]
        public void DeletePermissionCache_ContentWithTwoChildren_DeleteAllHierarchyCachePermissions()
        {
            var content1 = new TestContent();
            var content2 = new TestContent();
            var content3 = new TestContent();            

            var aclCacheHierarchy = new AclCacheHierarchy { Parent = content1 , Child = content2};
            var aclCacheHierarchy2 = new AclCacheHierarchy { Parent = content1 , Child = content3};
            var aclCacheHierarchy3 = new AclCacheHierarchy { Parent = content2 , Child = content2};

            var aclCacheHierarchies = new List<AclCacheHierarchy> {aclCacheHierarchy, aclCacheHierarchy2, aclCacheHierarchy3};

            using (mocks.Record())
            {
                //Expect.Call(contentService.SaveContent(content1)).IgnoreArguments().Return(content1);
                Expect.Call(aclCacheHierarchyRepository.FindAll()).IgnoreArguments().Return(aclCacheHierarchies.AsQueryable());
            }

            var authorizationService = new AuthorizationService(null, null, null, null, null, this.aclCacheHierarchyRepository, null, null);

            using (mocks.Playback())
            {
                authorizationService.DeletePermissionCache(content1);                
            }
        }

        [Test]
        public void HasSiteViewPermission_NullSiteView_False()
        {
            var authorizationService = new AuthorizationService(null, null, null, null, null, null, null, null);

            Assert.IsFalse(authorizationService.HasSiteViewPermission(new UserPrincipal(new User()), null));
        }

        [Test]
        public void HasSiteViewPermission_SiteViewAllAndUserAuthenticated_True()
        {
            var authorizationService = new AuthorizationService(null, null, null, null, null, null, null, null);

            var siteView = new SiteView() { Roles = new List<Role>() { new Role() { Code = Role.All } } };

            var user = new User() { Roles = new List<Role>() };

            Assert.IsTrue(authorizationService.HasSiteViewPermission(new UserPrincipal(user), siteView));
        }

        [Test]
        public void HasSiteViewPermission_SiteViewRegisteredAndUserAuthenticated_False()
        {
            var authorizationService = new AuthorizationService(null, null, null, null, null, null, null, null);

            var siteView = new SiteView() { Roles = new List<Role>() { new Role() { Code = Role.Registered } } };

            var user = new User() { Roles = new List<Role>() };

            Assert.IsTrue(authorizationService.HasSiteViewPermission(new UserPrincipal(user), siteView));
        }

        [Test]
        public void HasSiteViewPermission_SiteViewAdminAndUserNotAdmin_False()
        {
            var authorizationService = new AuthorizationService(null, null, null, null, null, null, null, null);

            var siteView = new SiteView() { Roles = new List<Role>() { new Role() { Code = Role.Admin } } };

            var user = new User() { Roles = new List<Role>() };

            Assert.IsFalse(authorizationService.HasSiteViewPermission(new UserPrincipal(user), siteView));
        }

        [Test]
        public void HasSiteViewPermission_SiteViewAdminAndUserAdmin_True()
        {
            var authorizationService = new AuthorizationService(null, null, null, null, null, null, null, null);

            var siteView = new SiteView() { Roles = new List<Role>() { new Role() { Code = Role.Admin } } };

            var user = new User() { Roles = new List<Role>() { new Role() { Code = Role.Admin } } };

            Assert.IsTrue(authorizationService.HasSiteViewPermission(new UserPrincipal(user), siteView));
        }
    }

    internal class TestContent : StaticContent
    {
        public override string Reference
        {
            get { return this.Name; }
        }
    }

    internal class TestPrincipal : IPrincipal
    {
        private readonly User internalUser;
        private readonly IList<string> roles;

        public TestPrincipal(User user)
        {
            internalUser = user;
            roles = (from r in internalUser.Roles select r.Code).ToList();
        }

        public IIdentity Identity
        {
            get { return new GenericIdentity("Test"); }
        }

        public bool IsInRole(string role)
        {
            return roles.Contains(role);
        }
    }
}
