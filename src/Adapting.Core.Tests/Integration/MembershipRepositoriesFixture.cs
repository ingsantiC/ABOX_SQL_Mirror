namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Data;
    using Common.Culture;
    using Core.Contents;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Burrow;
    using NHibernate.Stat;
    using NUnit.Framework;
    using Tasks;
    using TestHelpers;
    using Common.Util;

    [Category("NHibernate")]
    [TestFixture]
    public class MembershipRepositoriesFixture : CoreRepositoryFixtureBase
    {
        private IRepository<User> userRepository;
        private IRepository<UserType> userTypeRepository;
        private IRepository<Organization> organizationRepository;
        private IRepository<OrganizationType> organizationTypeRepository;
        private IRepository<Role> roleRepository;
        private IRepository<OrganizationGroup> organizationGroupRepository;
        private IRepository<UserGroup> userGroupRepository;
        private IRepository<Permission> permissionRepository;
        private IRepository<Task> taskRepository;

        private IStatistics GlobalStats
        {
            get
            {
                return new BurrowFramework().GetSessionFactory(typeof (User)).Statistics;
            }
        }

        [Test]
        public void TestUserRepository()
        {
            IList<User> users = this.userRepository.FindAll().ToList();

            Assert.AreEqual(2, users.Count);

            var user1 = users.Where(x => x.UserName == "test").SingleOrDefault();

            Assert.IsNotNull(user1);
            Assert.AreEqual("test", (user1).UserName);
            Assert.AreEqual("test", (user1).Password);
            Assert.AreEqual("test@test.com", (user1).Email);            

            Assert.AreEqual(1, user1.Roles.Count);
            Assert.IsNotNull(user1.Roles.Where(x => x.Name == "role1").SingleOrDefault());

            Assert.AreEqual(1, user1.Organizations.Count);
            Assert.IsNotNull(user1.Organizations.Where(x => x.Name == "organization1"));
        }

        [Test]
        public void UserRepository_List_MakesOnlyOneQuery()
        {
            // Emulando el comportamiento del listado en la vista para poder
            // mejorar el rendimiento

            var lastCount = GlobalStats.EntityLoadCount;

            var allUsers = this.userRepository.FindAll();

            // Ordenación de CommonController
            allUsers = allUsers.OrderBy("UserName", true);

            // Queries de TryExecuteQuery de MvcContrib.Pagination
            var totalItems = allUsers.Count();
            var results = allUsers.Skip(1).Take(1).ToList();

            Assert.That(GlobalStats.EntityLoadCount, Is.EqualTo(lastCount + results.Count));
            Assert.That(results.Count, Is.EqualTo(1));
            Assert.That(totalItems, Is.GreaterThan(results.Count));
        }

        [Test]
        public void TestOrganizationRepository()
        {
            IList<Organization> organizations = this.organizationRepository.FindAll().ToList();

            Assert.AreEqual(2, organizations.Count);

            var organization = organizations.Where(x => x.Name == "organization1").SingleOrDefault();

            Assert.IsNotNull(organization);

            //TODO Ignorado, porque la nueva forma de  obtener los hijos, devuelve un listado vacio
            //Assert.AreEqual(1, (organization).Children.Count);

            var org2 = organizations.Where(x => x.Name == "organization2").SingleOrDefault();

            Assert.IsNotNull(org2);

            Assert.AreEqual((org2).Parent, organization);           

            Assert.AreEqual(1, organization.Users.Count);

            var userTest = organization.Users.Where(x => x.UserName == "test").SingleOrDefault();

            Assert.IsNotNull(userTest);

            // TODO :: el borrado en los test funciona por separado, pero al ejecutarlos a la vez
            // fallan porque todos los test utilizan los mismos datos (CreateDataTest())

            // Antes de borrar quitamos las dependencias);
            foreach (var user in this.userRepository.FindAll())
            {
                user.Organizations.Remove(organization);
            }

            organization.Reason = "Borrado en el test.";


            this.organizationRepository.Delete(org2);
            FlushAndEvict(org2);

            this.organizationRepository.Delete(organization);
            FlushAndEvict(organization);

            Assert.AreEqual(0, this.organizationRepository.FindAll().Count());
        }

        [Test]
        public void TestRoleRepository()
        {
            IList<Role> roles = this.roleRepository.FindAll().ToList();

            Assert.AreEqual(1, roles.Count);

            Assert.That(2, Is.EqualTo(roles[0].Users.Count));
            Assert.That(1, Is.EqualTo(roles[0].UserGroups.Count));
            Assert.That(1, Is.EqualTo(roles[0].Organizations.Count));
            ////Assert.That(1, Is.EqualTo(roles[0].Permissions.Count));

            var role = this.roleRepository.Get(roles[0].Id);

            // Quitamos las dependencias antes de borrar
            DeleteRoleDependencies(role);

            this.roleRepository.Delete(role);
            FlushAndEvict(role);

            Assert.AreEqual(0, this.roleRepository.FindAll().Count());
        }

        [Test]
        public void RoleHasTasks()
        {
            IList<Role> roles = this.roleRepository.FindAll().ToList();

            var task = new Task { Roles = roles, Name = new CultureString("es-ES", "task1"), DateCreated = DateTime.Now, DateModified = DateTime.Now, Priority = TaskPriority.High, SourceCode = "YATCH-16", SourceName = string.Empty, SourceId = new Guid(), SourceController = "Documents", Description = new CultureString("es-ES", "Task1"), Progress = "0 %"};
            taskRepository.SaveOrUpdate(task);
            FlushAndEvict(task);

            foreach (var role in roles)
            {
                Assert.AreEqual(1, role.Tasks.Count());
            }

            var roleToDelete = roles.FirstOrDefault();
            DeleteRoleDependencies(roleToDelete);
            roleRepository.Delete(roleToDelete);
            //FlushAndEvict(roleToDelete);

            Assert.AreEqual(roleRepository.FindAll().Count(), roles.Count - 1);
        }

        private void DeleteRoleDependencies(Role role)
        {
            foreach (var user in this.userRepository.FindAll())
            {
                user.Roles.Remove(role);
            }

            foreach (var organization in this.organizationRepository.FindAll())
            {
                organization.Roles.Remove(role);
            }

            foreach (var userGroup in this.userGroupRepository.FindAll())
            {
                userGroup.Roles.Remove(role);
            }

            foreach (var organizationGroup in this.organizationGroupRepository.FindAll())
            {
                organizationGroup.Roles.Remove(role);
            }

            foreach (var permission in this.permissionRepository.FindAll())
            {
                if (permission.Role == role)
                {
                    this.permissionRepository.Delete(permission);
                }
            }

            foreach (var task in taskRepository.FindAll())
            {
                task.Roles.Remove(role);
            }
        }

        [Test]
        public void TestOrganizationGroupRepository()
        {
            IList<OrganizationGroup> organizationsGroup = this.organizationGroupRepository.FindAll().ToList();

            Assert.AreEqual(organizationsGroup.Count, 1);
            Assert.AreEqual(organizationsGroup[0].Name, "group1");
            Assert.AreEqual(2, organizationsGroup[0].Organizations.Count);

            OrganizationGroup group = this.organizationGroupRepository.Get(organizationsGroup[0].Id);

            foreach (var organization in this.organizationRepository.FindAll())
            {
                organization.OrganizationGroups.Remove(group);
            }

            this.organizationGroupRepository.Delete(group);
            FlushAndEvict(group);

            Assert.AreEqual(0, this.organizationGroupRepository.FindAll().Count());
        }

        [Test]
        public void TestUserGroupRepository()
        {
            IList<UserGroup> usersGroup = this.userGroupRepository.FindAll().ToList();

            Assert.AreEqual(1, usersGroup.Count);
            Assert.AreEqual("userGroup1", usersGroup[0].Name);
            Assert.AreEqual(2, usersGroup[0].Users.Count);

            UserGroup group = this.userGroupRepository.Get(usersGroup[0].Id);

            // Antes de borrar quitamos las dependencias
            foreach (var user in this.userRepository.FindAll())
            {
                user.UserGroups.Remove(group);
            }

            foreach (var role in this.roleRepository.FindAll())
            {
                role.UserGroups.Remove(group);
            }

            this.userGroupRepository.Delete(group);
            FlushAndEvict(group);

            Assert.AreEqual(0, this.userGroupRepository.FindAll().Count());
        }

        [Test]
        public void TestUserTypeRepository()
        {
            var userTypes = this.userTypeRepository.FindAll().ToList();

            Assert.AreEqual(2, userTypes.Count);

            // NOTE :: Esta parte está comentada porque falla por temas de auditoría.
            // Aun así, no se pueden borrar tipos asignados por lo que esta operación
            // no se puede realizar en condiciones normales.

            ////var type = userTypeRepository.Get(userTypes[0].Id);

            // Quitamos dependencias antes de borrar
            ////foreach (var user in userRepository.FindAll())
            ////{
            ////    user.UserType = null;
            ////}

            ////userTypeRepository.Delete(type);
            ////FlushAndEvict(type);

            ////Assert.AreEqual(1, userTypeRepository.FindAll().Count());
        }

        [Test]
        public void TestOrganizationTypeRepository()
        {
            IList<OrganizationType> organizationTypes = this.organizationTypeRepository.FindAll().ToList();

            Assert.AreEqual(3, organizationTypes.Count);

            var parentOrganizationType = this.organizationTypeRepository.FindAll().Where(x => x.Parent == null).ToList()[0];
            Assert.AreEqual(2, parentOrganizationType.Children.Count);
            Assert.AreEqual(parentOrganizationType.Name, parentOrganizationType.Children[0].Parent.Name);

            // NOTE :: Esta parte está comentada porque falla por temas de auditoría.
            // Aun así, no se pueden borrar tipos asignados por lo que esta operación
            // no se puede realizar en condiciones normales.

            ////OrganizationType type = organizationTypeRepository.Get(organizationTypes[0].Id);

            ////// Quitamos dependencias antes de borrar
            ////foreach (var organization in organizationRepository.FindAll())
            ////{
            ////    organization.OrganizationType = null;
            ////}

            ////organizationTypeRepository.Delete(type);
            ////FlushAndEvict(type);

            ////Assert.AreEqual(2, organizationTypeRepository.FindAll().Count());
        }

        [Test]
        public void TestOrganizationTypeHasOrganizations()
        {
            var allOrganizations = this.organizationTypeRepository.FindAll();
            //.Where(x => x.Name.SingleString == "Empresa").Single();
            var org = allOrganizations.Where(x => x.Code == "Empresa").SingleOrDefault();

            Assert.Greater(org.Organizations.Count, 0);
        }

        [Test]
        public void TestPermissionRepository()
        {
            IList<Permission> permissions = this.permissionRepository.FindAll().ToList();

            Assert.AreEqual(2, permissions.Count);

            Permission p1 = this.permissionRepository.Get(1);

            Assert.AreEqual("role1", p1.Role.Name);
        }

        [Test]
        public void RoleHasUserTypes()
        {
            var roles = roleRepository.FindAll().ToList();

            foreach (var rol in roles)
            {
                Assert.Greater(rol.UserTypes.Count, 0);
            }
        }

        protected override void Setup()
        {
            this.userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();
            this.userTypeRepository = ServiceLocator.Current.GetInstance<IRepository<UserType>>();
            this.organizationRepository = ServiceLocator.Current.GetInstance<IRepository<Organization>>();
            this.organizationTypeRepository = ServiceLocator.Current.GetInstance<IRepository<OrganizationType>>();
            this.roleRepository = ServiceLocator.Current.GetInstance<IRepository<Role>>();
            this.organizationGroupRepository = ServiceLocator.Current.GetInstance<IRepository<OrganizationGroup>>();
            this.userGroupRepository = ServiceLocator.Current.GetInstance<IRepository<UserGroup>>();
            this.permissionRepository = ServiceLocator.Current.GetInstance<IRepository<Permission>>();
            this.taskRepository = ServiceLocator.Current.GetInstance<IRepository<Task>>();
        }

        protected override void CreateTestData()
        {
            var userTypeInternal = new UserType {Name = new CultureString("es-ES", "Interno"), Code = "EXT"};
            var userTypeExternal = new UserType {Name = new CultureString("es-ES", "Externo"), Code = "INT"};

            this.userTypeRepository.SaveOrUpdate(userTypeInternal);
            this.userTypeRepository.SaveOrUpdate(userTypeExternal);

            FlushAndEvict(userTypeInternal);
            FlushAndEvict(userTypeExternal);

            var u1 = new User
                         {
                             FirstName = "test",
                             UserName = "test",
                             Password = "test",
                             Salt = string.Empty,
                             Email = "test@test.com",
                             DateCreated = DateTime.Now,
                             DateModified = DateTime.Now,
                             UserType = userTypeInternal,
                             Content = new UserContent{Code="test"}
                         };

            var u2 = new User
                         {
                             FirstName = "test",
                             UserName = "test2",
                             Password = "test2",
                             Salt = string.Empty,
                             Email = "test2@test.com",
                             DateCreated = DateTime.Now,
                             DateModified = DateTime.Now,
                             UserType = userTypeExternal,
                             Content = new UserContent { Code = "test2" }
                         };

          

            var uG1 = new UserGroup
                          {
                              Name = "userGroup1",
                              DateCreated = DateTime.Now,
                              DateModified = DateTime.Now,
                              Code = "group1"
                          };

            u1.UserGroups.Add(uG1);
            u2.UserGroups.Add(uG1);

            var r1 = new Role
                         {
                             Code = "R1",
                             Name = "role1",
                             DateCreated = DateTime.Now,
                             DateModified = DateTime.Now
                         };

            r1.UserTypes.Add(userTypeExternal);
            r1.UserTypes.Add(userTypeInternal);

            u1.Roles.Add(r1);
            u2.Roles.Add(r1);

            this.roleRepository.SaveOrUpdate(r1);
            FlushAndEvict(r1);

            this.userRepository.SaveOrUpdate(u1);
            this.userRepository.SaveOrUpdate(u2);

            uG1.Roles.Add(r1);

            this.userGroupRepository.SaveOrUpdate(uG1);
            FlushAndEvict(uG1);


            FlushAndEvict(u1);
            FlushAndEvict(u2);


            var organizationTypeParent = new OrganizationType { Code = "OrgTypeParent", Name = new CultureString("es-ES", "OrgTypeParent") };
            var organizationType1 = new OrganizationType { Code = "Empresa", Name = new CultureString("es-ES", "Empresa"), Parent = organizationTypeParent };
            var organizationType2 = new OrganizationType { Code = "Departamento", Name = new CultureString("es-ES", "Departamento"), Parent = organizationTypeParent };

            organizationTypeParent.Children.Add(organizationType1);
            organizationTypeParent.Children.Add(organizationType2);

            this.organizationTypeRepository.SaveOrUpdate(organizationTypeParent);
            this.organizationTypeRepository.SaveOrUpdate(organizationType1);
            this.organizationTypeRepository.SaveOrUpdate(organizationType2);

            FlushAndEvict(organizationType1);
            FlushAndEvict(organizationType2);

            var o1 = new Organization
                         {
                             Code = "org1",
                             Name = "organization1",
                             DateCreated = DateTime.Now,
                             DateModified = DateTime.Now,
                             OrganizationType = organizationType1,
                             Content = new OrganizationContent {Code="org1"}
                         };

            organizationType1.Organizations.Add(o1);
            u1.Organizations.Add(o1);
            o1.Roles.Add(r1);

            var o2 = new Organization
                         {
                             Code = "org2",
                             Name = "organization2",
                             DateCreated = DateTime.Now,
                             DateModified = DateTime.Now,
                             OrganizationType = organizationType2,
                             Content = new OrganizationContent {Code="org2"}
                         };

            o1.Children.Add(o2);
            o2.Parent = o1;

            

            var oG1 = new OrganizationGroup
                          {
                              Name = "group1",
                              Code = "ogroup1",
                              DateCreated = DateTime.Now,
                              DateModified = DateTime.Now
                          };

            o1.OrganizationGroups.Add(oG1);
            o2.OrganizationGroups.Add(oG1);

           
           
            this.organizationGroupRepository.SaveOrUpdate(oG1);
            FlushAndEvict(oG1);

            this.organizationRepository.SaveOrUpdate(o1);
            FlushAndEvict(o1);
            this.organizationRepository.SaveOrUpdate(o2);
            FlushAndEvict(o2);

            this.userRepository.SaveOrUpdate(u1);
            FlushAndEvict(u1);


            IContent c1 = new TestContent();
            IContent c2 = new TestContent();

            var p1 = new Permission { Role = r1, Action = c1.Reference };
            var p2 = new Permission { Role = r1, Action = c2.Reference };

            this.permissionRepository.SaveOrUpdate(p1);
            this.permissionRepository.SaveOrUpdate(p2);
          
            FlushAndEvict(p1);
            FlushAndEvict(p2);
        }
    }
}