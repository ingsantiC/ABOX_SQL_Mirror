namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using Adapting.Core.Data;
    using Adapting.Core.TestHelpers.Helpers;
    using Common.Data;
    using Common.Util;
    using Adapting.Core.Application;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Metadata;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Culture;
    using Common.Interfaces;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class UserServiceFixture
    {
        private MockRepository mocks;

        private IRepository<User> userRepository;
        private IRepository<UserType> userTypeRepository;
        private IRepository<Organization> organizationRepository;
        private IRepository<Role> roleRepository;
        private IRepository<UserGroup> userGroupRepository;
        private IRepository<OrganizationGroup> organizationGroupRepository;
        private IRepository<OrganizationType> organizationTypeRepository;
        private IRepository<Permission> permissionRepository;
        private IContentRepository<UserContent> userContentRepository;
        private IRepository<Field> fieldRepository;
        private IRepository<FieldValue> fieldValueRepository;
        private IRepository<AccessLog> accessLogRepository;
        private IContentRepository<Contact> contactRepository;
        private IPersistentUtil PersistentUtil;

        private IUserService userService;

        private IWindsorContainer container;

        [SetUp]
        public void Init()
        {
            mocks = new MockRepository();

            container = new WindsorContainer(new XmlInterpreter());

            userRepository = mocks.DynamicMock<IRepository<User>>();
            userTypeRepository = mocks.DynamicMock<IRepository<UserType>>();
            userContentRepository = mocks.DynamicMock<IContentRepository<UserContent>>();
            organizationRepository = mocks.DynamicMock<IRepository<Organization>>();
            roleRepository = mocks.DynamicMock<IRepository<Role>>();
            userGroupRepository = mocks.DynamicMock<IRepository<UserGroup>>();
            organizationGroupRepository = mocks.DynamicMock<IRepository<OrganizationGroup>>();
            organizationTypeRepository = mocks.DynamicMock<IRepository<OrganizationType>>();
            permissionRepository = mocks.DynamicMock<IRepository<Permission>>();
            fieldRepository = mocks.DynamicMock<IRepository<Field>>();
            fieldValueRepository = mocks.DynamicMock<IRepository<FieldValue>>();
            contactRepository = mocks.DynamicMock<IContentRepository<Contact>>();
            PersistentUtil = mocks.DynamicMock<IPersistentUtil>();
            
            var eventLogRepository = mocks.DynamicMock<IRepository<EventLog>>();
            accessLogRepository = mocks.DynamicMock<IRepository<AccessLog>>();

            var moduleRepository = mocks.DynamicMock<IRepository<IModule>>();

            moduleRepository.Expect(x => x.FindAll()).Return(new List<IModule>().AsQueryable()).Repeat.Any();

            
            container.Kernel.Register(Component.For<IRepository<IModule>>().Instance(moduleRepository));
            container.Kernel.Register(Component.For<IRepository<User>>().Instance(userRepository));
            container.Kernel.Register(Component.For<IContentRepository<UserContent>>().Instance(userContentRepository));
            container.Kernel.Register(Component.For<IRepository<UserType>>().Instance(userTypeRepository));
            container.Kernel.Register(Component.For<IRepository<Organization>>().Instance(organizationRepository));
            container.Kernel.Register(Component.For<IRepository<Role>>().Instance(roleRepository));
            container.Kernel.Register(Component.For<IRepository<UserGroup>>().Instance(userGroupRepository));
            container.Kernel.Register(Component.For<IRepository<OrganizationGroup>>().Instance(organizationGroupRepository));
            container.Kernel.Register(Component.For<IRepository<OrganizationType>>().Instance(organizationTypeRepository));
            container.Kernel.Register(Component.For<IRepository<Permission>>().Instance(permissionRepository));
            container.Kernel.Register(Component.For<IRepository<Field>>().Instance(fieldRepository));
            container.Kernel.Register(Component.For<IRepository<FieldValue>>().Instance(fieldValueRepository));
            container.Kernel.Register(Component.For<IRepository<EventLog>>().Instance(eventLogRepository));
            container.Kernel.Register(Component.For<IRepository<AccessLog>>().Instance(accessLogRepository));
            container.Kernel.Register(Component.For<IContentRepository<Contact>>().Instance(contactRepository));
            container.Kernel.Register(Component.For<IPersistentUtil>().Instance(PersistentUtil));
            
            container.Register(Component.For<IAuditService>().ImplementedBy<AuditService>());
            container.Register(Component.For<IUserService>().ImplementedBy<UserService>());
            
            userService = container.Resolve<IUserService>();

            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm");
        }

        [TearDown]
        public void End()
        {
            mocks.VerifyAll();

            FakeHttpRequest.RestoreHttpContext();
        }

        /// <summary>
        /// Actualiza las organizaciones a un usuario nuevo
        ///  -> tiene q añadir las organizaciones al usuario
        /// </summary>
        [Test]
        public void UpdateUserOrganizations_NewUser_AddOrganizationsToUser()
        {
            var user = new User { UserName = "test", Email = "test@test.com", Hidden = false, Enabled = true };
            var org = new Organization(){Name = "orgtest"};

            var organizations = new List<Organization>();
            organizations.Add(org);

            using (mocks.Record())
            {
                Expect.Call(this.roleRepository.FindAll()).Return(new List<Role>().AsQueryable());
                
            }

            using (mocks.Playback())
            {
                userService.UpdateUserOrganizations(user,organizations,true);

                Assert.Contains(user, org.Users.ToList());
                Assert.AreEqual(0,user.Roles.Count);
            }
        }

        /// <summary>
        /// Actualiza la organizaciones de un nuevo usuarios pero la organización tiene un rol oculto
        ///  -> Añade el usuario a la organización y le añade el rol de la organización al usuario.
        /// </summary>
        [Test]
        public void UpdateUserOrganizations_NewUser_OrganizationHasHiddenRole_AddOrganizationsAndRoleToUser()
        {
            var id = new Guid("6A899DA5-0655-4984-A4A8-57C882338C0B");

            var user = new User { UserName = "test", Email = "test@test.com", Hidden = false, Enabled = true };
            var org = new Organization() { Name = "orgtest" };
            org.GetType().GetProperty("Id").SetValue(org,id,null);

            var hiddenrole = new Role() {Code = string.Format("o{0}", id), Name = "rol oculto de la organización"};

            var organizations = new List<Organization>();
            organizations.Add(org);

            using (mocks.Record())
            {
                Expect.Call(this.roleRepository.FindAll()).Return(new List<Role>() { hiddenrole }.AsQueryable());
            }

            using (mocks.Playback())
            {
                userService.UpdateUserOrganizations(user, organizations, true);

                Assert.Contains(user, org.Users.ToList());
                Assert.AreEqual(1, user.Roles.Count);
            }
        }

        /// <summary>
        /// Actualiza las organizaciones de un usuario existente añadiendo una organización sin roles ocultos.
        /// -> Añade el usuario a la organización.
        /// </summary>
        [Test]
        public void UpdateUserOrganizations_UserWithoutOrganizations_OrganizationHasHiddenRole_AddOrganizationsAndRoleToUser()
        {
            var id = new Guid("6A899DA5-0655-4984-A4A8-57C882338C0B");
            var uid = new Guid("17301821-0FE2-44E1-B4A3-F2A821DB2D86");

            var user = new User { UserName = "test", Email = "test@test.com", Hidden = false, Enabled = true };
            user.GetType().GetProperty("Id").SetValue(user,uid,null);
            
            var org = new Organization() { Name = "orgtest" };
            org.GetType().GetProperty("Id").SetValue(org, id, null);

           var organizations = new List<Organization>();
            organizations.Add(org);

            using (mocks.Record())
            {
                Expect.Call(this.roleRepository.FindAll()).Return(new List<Role>().AsQueryable());
                Expect.Call(this.userRepository.Get(uid)).Return(user);
            }

            using (mocks.Playback())
            {
                userService.UpdateUserOrganizations(user, organizations, false);

                Assert.Contains(user, org.Users.ToList());
                Assert.AreEqual(0, user.Roles.Count);
            }
        }

        [Test]
        public void UpdateUserOrganizations_RemoveOrganization1AndAddOrganization2_ReturnsUser()
        {
            var uid = new Guid("17301821-0FE2-44E1-B4A3-F2A821DB2D86");
            var id = new Guid("6A899DA5-0655-4984-A4A8-57C882338C0B");

            var user = new User { UserName = "test", Email = "test@test.com", Hidden = false, Enabled = true };
            user.GetType().GetProperty("Id").SetValue(user, uid, null);

            //Organización 1
            var org1 = new Organization() { Name = "organization 1", Code = "org1" };
            org1.GetType().GetProperty("Id").SetValue(org1, id, null);
            var hiddenrole = new Role() { Code = string.Format("o{0}", id), Name = "rol oculto de la organización 1" };

            //Organización 2
            var oid2 = new Guid("19DF2D4F-98A0-445C-85D3-AF8C0D9EC53F");

            var org2 = new Organization() {Name = "Organization 2",Code = "org2"};
            org2.GetType().GetProperty("Id").SetValue(org2,oid2,null);
            var hiddenrole2 = new Role() { Code = string.Format("o{0}", oid2), Name = "rol oculto de la organización 2" };

            var roles = new List<Role>(){hiddenrole,hiddenrole2};

            var organizations = new List<Organization>();
            organizations.Add(org2);

            user.Roles.Add(hiddenrole);
            user.Organizations.Add(org1);

            using (mocks.Record())
            {
                Expect.Call(this.roleRepository.FindAll()).Return(roles.AsQueryable());
                Expect.Call(this.userRepository.Get(uid)).Return(user);
            }

            using (mocks.Playback())
            {
                userService.UpdateUserOrganizations(user, organizations, false);

                Assert.IsFalse(user.Organizations.Contains(org1));
                Assert.IsFalse(user.Roles.Contains(hiddenrole));
                Assert.Contains( org2,user.Organizations.ToList());
                Assert.AreEqual(1, user.Roles.Count);
            }
        }

        [Test]
        public void CanFindUsersTests()
        {
            IList<User> expectedUsers = new List<User>();

            var org = new Organization();
            var role = new Role();
            var user = new User { UserName = "test", Email = "test@test.com", Hidden = false, Enabled = true };
            var user2 = new User { UserName = "test2", Email = "test2@test.com", Hidden = false, Enabled = true };

            user.Organizations.Add(org);
            user.Roles.Add(role);

            expectedUsers.Add(user);
            expectedUsers.Add(user2);

            using (mocks.Record())
            {
                SetupResult.For(this.userRepository.FindAll()).Return(expectedUsers.AsQueryable()).Repeat.Twice();
            }

            using (mocks.Playback())
            {
                var allUsers = userService.FindAllUsers();
                IList<User> usersByName = userService.FindUsersByUserName("test");
                IList<User> usersByEmail = userService.FindUsersByEmail("test@test.com");
                IList<User> usersByOrganization = userService.FindUsersByOrganization(org);
                IList<User> usersByRole = userService.FindUsersByRole(role);                

                Assert.AreEqual(allUsers, expectedUsers);
                Assert.AreEqual(usersByName[0], expectedUsers[0]);
                Assert.AreEqual(usersByEmail[0], expectedUsers[0]);
                Assert.AreEqual(usersByOrganization[0], expectedUsers[0]);
                Assert.AreEqual(usersByRole[0], expectedUsers[0]);

                IEnumerable<User> users = userService.GetUsers(null, "test", org);
                Assert.AreEqual(1, users.Count());

                users = userService.GetUsers(false, "test");
                Assert.AreEqual(2, users.Count());

                users = userService.GetUsers(false, string.Empty, org);
                Assert.AreEqual(1, users.Count());
            }
        }

        [Test]
        public void CanGetUsersFiltered()
        {
            IList<User> expectedUsers = new List<User>();

            var org = new Organization();
            var role = new Role();
            var user = new User { UserName = "test", Email = "test@test.com", Hidden = false, Enabled = true };
            var user2 = new User { UserName = "test2", Email = "test2@test.com", Hidden = false, Enabled = true };

            user.Organizations.Add(org);
            user.Roles.Add(role);

            expectedUsers.Add(user);
            expectedUsers.Add(user2);

            using (mocks.Record())
            {
                // SetupResult.For(userRepository.FindAll()).Return(expectedUsers.AsQueryable());
                SetupResult.For(userRepository.FindAll()).Return(expectedUsers.AsQueryable());
            }

            using (mocks.Playback())
            {
                IEnumerable<User> forName = userService.GetUsers().WithUserName(user.UserName).WithEmail(user.Email);

                Assert.That(forName.Count(), Is.EqualTo(1));
                Assert.That(forName.First(), Is.EqualTo(user));
            }
        }

        [Test]
        public void CanGetUsersOrdered()
        {
            IList<User> expectedUsers = new List<User>();

            var user = new User { UserName = "A1", Email = "B@test.com", Hidden = false, Enabled = true };
            var user2 = new User { UserName = "B", Email = "B@test.com", Hidden = false, Enabled = true };
            var user3 = new User { UserName = "A2", Email = "A@test.com", Hidden = false, Enabled = true };

            expectedUsers.Add(user);
            expectedUsers.Add(user2);
            expectedUsers.Add(user3);

            using (mocks.Record())
            {
                // SetupResult.For(userRepository.FindAll()).Return(expectedUsers.AsQueryable());
                SetupResult.For(userRepository.FindAll()).IgnoreArguments().Return(expectedUsers.AsQueryable());
            }

            using (mocks.Playback())
            {
                // El orden se ejecuta tal cual, ordenando primero por un criterio y luego por el otro
                // Si coinciden no cambia el orden
                IEnumerable<User> orderBy = userService.GetUsers().OrderBy("UserName", true).OrderBy("Email", true);

                Assert.That(orderBy.Count(), Is.EqualTo(3));
                Assert.That(orderBy.ElementAt(0), Is.EqualTo(user2));
                Assert.That(orderBy.ElementAt(1), Is.EqualTo(user));
                Assert.That(orderBy.ElementAt(2), Is.EqualTo(user3));
            }
        }

        [Test]
        public void CanFindEnabledUsers()
        {
            IList<User> expectedUsers = new List<User>();

            var user = new User { UserName = "A", Enabled = true, Hidden = true };
            var user2 = new User { UserName = "B", Enabled = true, Hidden = false };
            var user3 = new User { UserName = "C", Enabled = false, Hidden = true };
            var user4 = new User { UserName = "D", Enabled = false, Hidden = false };

            expectedUsers.Add(user);
            expectedUsers.Add(user2);
            expectedUsers.Add(user3);
            expectedUsers.Add(user4);

            using (mocks.Record())
            {
                SetupResult.For(userRepository.FindAll()).Return(expectedUsers.AsQueryable());
            }

            using (mocks.Playback())
            {
                IEnumerable<User> users = userService.GetUsers();

                Assert.AreEqual(2, users.Count());

                users = userService.GetUsers(true);

                Assert.AreEqual(1, users.Count());

                users = userService.GetUsers(false);

                Assert.AreEqual(1, users.Count());

                users = userService.GetUsers(null);

                Assert.AreEqual(2, users.Count());                
            }
        }

        [Test]
        public void CanCreateGetAndDeleteUsers()
        {

            var u1 = new User { UserName = "User1", Enabled = true };            

            var principal = mocks.DynamicMock<IPrincipal>();
            var identity = mocks.DynamicMock<IIdentity>();

            Thread.CurrentPrincipal = principal;

            using (mocks.Record())
            {
                Expect.Call(userRepository.SaveOrUpdate(u1)).Return(u1);
                Expect.Call(userRepository.Get(1)).IgnoreArguments().Return(u1).Repeat.Times(2);

                Expect.Call(accessLogRepository.FindAll()).IgnoreArguments().Return(new List<AccessLog>().AsQueryable()).Repeat.Twice();

                Expect.Call(() => userRepository.Delete(u1)).Repeat.Twice();
                Expect.Call(userRepository.FindOne(null)).IgnoreArguments().Return(u1).Repeat.Any();

                Expect.Call(() => PersistentUtil.Inicialize(u1.Roles)).IgnoreArguments();
                SetupResult.For(principal.Identity).Return(identity);
                SetupResult.For(identity.Name).Return("test");
            }

            using (mocks.Playback())
            {
                User user1 = userService.SaveUser(u1);
                
                User user2 = userService.GetUser(user1.Id);
                
                userService.DeleteUser(user1.Id);
                userService.DeleteUser(user1, null);

                Assert.AreEqual(user1, u1);
                Assert.AreEqual(user2, user1);
                Assert.IsTrue(user1.Enabled);
            }
        }

        [Test]
        public void CanFindOrganizationsTests()
        {
            IList<Organization> expectedOrgs = new List<Organization>();

            var org = new Organization { Name = "Org1" };

            expectedOrgs.Add(org);

            using (mocks.Record())
            {
                SetupResult.For(organizationRepository.FindAll()).Return(expectedOrgs.AsQueryable());
            }

            using (mocks.Playback())
            {
                IList<Organization> orgs1 = userService.FindAllOrganizations().ToList();
                IList<Organization> orgs2 = userService.FindOrganizationByName("Org1");

                Assert.AreEqual(expectedOrgs, orgs1);
                Assert.AreEqual(expectedOrgs, orgs2);
            }
        }

        [Test]
        public void CanCreateGetAndDeleteOrganizations()
        {
            var o1 = new Organization { Name = "org1" };

            using (mocks.Record())
            {
                Expect.Call(organizationRepository.SaveOrUpdate(o1)).Return(o1);
                Expect.Call(organizationRepository.Get(1)).IgnoreArguments().Return(o1).Repeat.Twice();
                Expect.Call(() => organizationRepository.Delete(o1)).Repeat.Twice();
            }

            using (mocks.Playback())
            {
                Organization org1 = userService.SaveOrganization(o1);
                Organization org2 = userService.GetOrganization(org1.Id);
                userService.DeleteOrganization(org1.Id);
                userService.DeleteOrganization(org1);

                Assert.AreEqual(org1, o1);
                Assert.AreEqual(org2, org1);
            }
        }

        [Test]
        public void CanFindRolesTests()
        {
            IList<Role> expectedRoles = new List<Role>();

            var role = new Role { Name = "Role1" };

            expectedRoles.Add(role);

            using (mocks.Record())
            {
                SetupResult.For(roleRepository.FindAll()).Return(expectedRoles.AsQueryable());
            }

            using (mocks.Playback())
            {
                IList<Role> roles1 = userService.FindAllRoles().ToList();
                IList<Role> roles2 = userService.FindRolesByName("Role1");

                Assert.AreEqual(expectedRoles, roles1);
                Assert.AreEqual(expectedRoles, roles2);
            }
        }

        [Test]
        public void CanCreateGetAndDeleteRoles()
        {
            var r1 = new Role { Name = "Role1" };
            var r2 = new Role { Name = "Role2" };

            using (mocks.Record())
            {
                Expect.Call(roleRepository.SaveOrUpdate(r1)).Return(r2);
                Expect.Call(roleRepository.Get(1)).IgnoreArguments().Return(r2).Repeat.Twice();
                Expect.Call(() => roleRepository.Delete(r2)).Repeat.Twice();
            }

            using (mocks.Playback())
            {
                Role role1 = userService.SaveRole(r1);
                Role role2 = userService.GetRole(role1.Id);
                userService.DeleteRole(role1.Id);
                userService.DeleteRole(role1);

                Assert.AreNotEqual(role1, r1);
                Assert.AreEqual(role2, role1);
            }
        }

        [Test]
        public void ChangeUserType_InternalUserToExternal_ReturnExternalUser()
        {
            var phoneField = new StringField { Code = "Phone", Name = new CultureString("es-Es", "Phone") };
            var internalUserType = new UserType { Code = "Internal", Name = new CultureString("es-Es", "Internos") };
            var externalUserType = new UserType { Code = "External", Name = new CultureString("es-Es", "Externos") };

            var role1 = new Role { UserTypes = new List<UserType> { internalUserType, externalUserType }, Name = "Role1" };
            var role2 = new Role { UserTypes = new List<UserType> { internalUserType }, Name = "Role2" };
            var role3 = new Role { UserTypes = new List<UserType> { externalUserType }, Name = "Role3" };

            var userContent = new UserContent { Code = "UserContent1" };
            var user = new User
                           {
                               Content = userContent,
                               UserName = "test",
                               Password = "test",
                               UserType = internalUserType,
                               Roles = new List<Role> {role1, role2, role3}
                           };

            userContent.FieldValues.Add(new FieldValue { Field = phoneField, Value = "662392296" });


            using (mocks.Record())
            {
                Expect.Call(userRepository.SaveOrUpdate(user)).Return(user);
            }

            using (mocks.Playback())
            {
                var result = userService.ChangeUserType(user, externalUserType);

                Assert.AreEqual(result.UserType, externalUserType);
                Assert.Contains(role1, result.Roles.ToList());
                Assert.Contains(role3, result.Roles.ToList());
                Assert.AreEqual(result.Metadata.Count, 0);
            }
        }

        [ExpectedException(typeof(ArgumentNullException))]
        [Test]
        public void ChangeUserType_WithNullArguments_ReturnsThrow()
        {
            using (mocks.Record())
            {
            }

            using (mocks.Playback())
            {
                var result = userService.ChangeUserType(null, null);
            }
        }

        [Test]
        public void ChangeUserType_SameType_ReturnsUser()
        {
            var phoneField = new StringField { Code = "Phone", Name = new CultureString("es-Es", "Phone") };
            var internalUserType = new UserType { Code = "Internal", Name = new CultureString("es-Es", "Internos") };
            var externalUserType = new UserType { Code = "External", Name = new CultureString("es-Es", "Externos") };

            var role1 = new Role { UserTypes = new List<UserType> { internalUserType, externalUserType }, Name = "Role1" };
            var role2 = new Role { UserTypes = new List<UserType> { internalUserType }, Name = "Role2" };
            var role3 = new Role { UserTypes = new List<UserType> { externalUserType }, Name = "Role3" };

            var userContent = new UserContent { Code = "UserContent1" };
            var user = new User
                           {
                               Content = userContent,
                               UserName = "test",
                               Password = "test",
                               UserType = internalUserType,
                               Roles = new List<Role> {role1, role2, role3}
                           };

            userContent.FieldValues.Add(new FieldValue { Field = phoneField, Value = "662392296" });

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var result = userService.ChangeUserType(user, internalUserType);

                Assert.AreSame(user, result);
            }
        }
    }
}
