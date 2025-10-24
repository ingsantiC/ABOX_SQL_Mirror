namespace Adapting.Core.Tests.TestHelpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using Common.Culture;
    using Common.Util;
    using Core.Membership;

    public class TestUserService : IUserService
    {
        private readonly User user1;
        private readonly User user2;
        private readonly User user3;
        private readonly User user4;
        private readonly UserType userType1, userType2, rootUserType;
        private readonly Role role1, role2, role7, user2Role, organization1Role;
        private readonly Organization organization1, organization2;
        private readonly OrganizationType organizationType1;
        private readonly OrganizationGroup organizationGroup1;

        private readonly UserGroup userGroup1;
        private readonly IList<UserGroup> userGroups;
        private readonly IList<User> users;
        private readonly IList<Role> roles;
        private readonly IList<Organization> organizations;
        private readonly IList<OrganizationType> organizationTypes;
        private readonly IList<OrganizationGroup> organizationGroups;
        private readonly IList<UserType> userTypes;

        public TestUserService()
        {
            this.userType1 = new UserType() { Code = "CLI", Name = new CultureString("es","Interno") };
            this.userType1.GetType().GetProperty("Id").SetValue(this.userType1, new Guid(), null);

            this.userType2 = new UserType() {Code = "EMP", Name = new CultureString("es","Clientes") };
            this.userType2.GetType().GetProperty("Id").SetValue(this.userType2, new Guid(), null);

            this.rootUserType = new UserType() { Code = "RootUserType", Name = new CultureString("es", "RootUserType") };
            this.userType2.GetType().GetProperty("Id").SetValue(this.rootUserType, new Guid(), null);

            this.userTypes = new List<UserType>() { this.userType1, userType2, rootUserType };

            var salt = PasswordHelper.CreateSalt(8);

            this.user1 = new User()
                             {
                                 DateCreated = DateTime.Now,
                                 DateModified = DateTime.Now,
                                 FirstName = "test",
                                 LastName = "test",
                                 UserName = "test1",
                                 Password = PasswordHelper.CreatePasswordHash("test1", salt),
                                 Salt = salt,
                                 Email = "test@test.com",
                                 Enabled = true,
                                 UserType = this.userType1
                             };

            this.user2 = new User()
                        {
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.Now,
                            FirstName = "test",
                            LastName = "test2",
                            UserName = "test2",
                            Password = PasswordHelper.CreatePasswordHash("test2", salt),
                            Salt = salt,
                            Email = "test2@test.com",
                            Enabled = true,
                            UserType = this.userType1
                        };

            this.user3 = new User()
                        {
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.Now,
                            FirstName = "test",
                            LastName = "test3",
                            UserName = "test3",
                            Password = PasswordHelper.CreatePasswordHash("test3", salt),
                            Salt = salt,
                            Email = "test3@test.com",
                            Enabled = true,
                            UserType = this.userType1
                        };

            this.user4 = new User()
                        {
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.Now,
                            FirstName = "test",
                            LastName = "test4",
                            UserName = "test4",
                            Password = PasswordHelper.CreatePasswordHash("test4", salt),
                            Salt = salt,
                            Email = "test4@test.com",
                            Enabled = false,
                            UserType = this.userType1
                        };

            this.user1.GetType().GetProperty("Id").SetValue(this.user1, 1, null);
            this.user2.GetType().GetProperty("Id").SetValue(this.user2, 2, null);
            this.user3.GetType().GetProperty("Id").SetValue(this.user3, 3, null);
            this.user4.GetType().GetProperty("Id").SetValue(this.user4, 4, null);

            this.users = new List<User>() { this.user1, this.user2, this.user3, this.user4 };

            this.role1 = new Role() {Name = "role1", Code = "ALL", UserTypes = new List<UserType>() {userType1}};
            this.role1.GetType().GetProperty("Id").SetValue(this.role1, 1, null);

            this.role2 = new Role() { Name = "role2", Code = "code2" };
            this.role2.GetType().GetProperty("Id").SetValue(this.role2, 2, null);

            this.role7 = new Role() { Name = "Consultor", Code = "con" };
            this.role7.GetType().GetProperty("Id").SetValue(this.role7, 7, null);

            this.user2Role = new Role() { Name = "Role User 2", Code = "u2" };
            this.user2Role.GetType().GetProperty("Id").SetValue(this.user2Role, 8, null);

            this.organization1Role = new Role() { Name = "Role Organization 1", Code = "o1" };
            this.organization1Role.GetType().GetProperty("Id").SetValue(this.organization1Role, 9, null);

            this.organization1 = new Organization()
                                {
                                    DateCreated = DateTime.Now,
                                    DateModified = DateTime.Now,
                                    Name = "organization1"
                                };

            this.organization1.GetType().GetProperty("Id").SetValue(this.organization1, 1, null);

            this.organization2 = new Organization()
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Name = "organization2"
            };

            this.organization2.GetType().GetProperty("Id").SetValue(this.organization2, 2, null);

            this.userGroup1 = new UserGroup()
                             {
                                 DateCreated = DateTime.Now,
                                 DateModified = DateTime.Now,
                                 Name = "group 1"
                             };

            this.userGroup1.GetType().GetProperty("Id").SetValue(this.userGroup1, 1, null);

            this.organizationGroup1 = new OrganizationGroup() { Name = "organization group1" };
            this.organizationGroup1.GetType().GetProperty("Id").SetValue(this.organizationGroup1, 1, null);

            this.organizationType1 = new OrganizationType() { Name = new CultureString("es","type1"), Code = "code1"};
            this.organizationType1.GetType().GetProperty("Id").SetValue(this.organizationType1, new Guid(), null);

            this.user1.Roles.Add(this.role1);
            this.user1.Organizations.Add(this.organization1);
            this.user1.UserGroups.Add(this.userGroup1);

            this.organization1.OrganizationType = this.organizationType1;

            this.userGroups = new List<UserGroup>() { this.userGroup1 };
            this.organizations = new List<Organization>() { this.organization1, organization2 };
            this.roles = new List<Role>() { this.role1, this.role2, this.role7, this.user2Role, this.organization1Role };
            this.organizationTypes = new List<OrganizationType>() { this.organizationType1 };
            this.organizationGroups = new List<OrganizationGroup>() { this.organizationGroup1 };

        }

        #region User
        public User GetUser(int id)
        {
            return this.users.Where(x => x.Id == id).SingleOrDefault();
        }

        public User GetUser(string username)
        {
            return (from u in this.users where u.UserName == username select u).Single();
        }

        public User GetUserByMail(string email)
        {
            return user1;
        }

        public User SaveUser(User user)
        {
            this.users.Add(user);

            return user;
        }

        public User UpdateUser(User user)
        {
            foreach (User u in this.users)
            {
                if (user.Id == u.Id)
                {
                    u.Email = user.Email;
                    u.UserName = user.UserName;
                    u.Password = user.Password;
                    u.Salt = user.Salt;
                    u.Enabled = user.Enabled;
                    return u;
                }
            }
            return user;
        }

        public User ChangeUserType(User user, UserType newUserType)
        {
            return user;
        }

        public bool DeleteUser(User user)
        {
            foreach (User usuario in this.users)
            {
                if (user == usuario)
                {
                    this.users.Remove(user);
                    break;
                }
            }

            return true;
        }

        public bool DeleteUser(int id)
        {
            foreach (User user2 in this.users)
            {
                if (id == user2.Id)
                {
                    this.users.Remove(user2);
                    break;
                }
            }

            return false;
        }

        public IQueryable<User> GetUsers()
        {
            return this.users.AsQueryable();
        }

        public IEnumerable<User> GetUsers(bool? showDisabled)
        {
            if (showDisabled.HasValue)
            {
                return this.users.Where(x => x.Enabled == !showDisabled);
            }
            return this.users;
        }

        public IEnumerable<User> GetUsers(bool? showDisabled, string searchString)
        {
            return this.users;
        }

        public IEnumerable<User> GetUsers(bool? showDisabled, string searchString, Organization organization)
        {
            return this.users;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string searchString, Organization organization, Role role)
        {
            return this.users;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string searchString, Organization organization, Role role, UserType userType)
        {
            return from u in this.GetUsers(disabled) where u.UserName.Contains(searchString) || u.FirstName.Contains(searchString) || u.LastName.Contains(searchString) select u;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string searchString, Organization organization, Role role, UserType userType, UserGroup userGroup)
        {
            var users = this.GetUsers(disabled, searchString, organization, role, userType);

            if (userGroup != null)
            {
                users = users.Where(u => u.UserGroups.Contains(userGroup));
            }
            return users;
        }

        public int CountUsers()
        {
            return this.users.Count;
        }

        public IList<User> FindAll(IList<Expression<Func<User, bool>>> criteria)
        {
            var query = (from user in this.users select user).AsQueryable();

            foreach (var criterion in criteria)
            {
                query.Where(criterion);
            }

            return query.ToList();
        }

        public IList<User> FindAllUsers()
        {
            return this.users;
        }

        public IList<User> FindAllUsers(int maxRows, int startIndex)
        {
            return this.GetUsers(false).ToList();
        }

        public IList<User> FindAllUsers(IEnumerable<Expression<Func<User, bool>>> criteria)
        {
            throw new System.NotImplementedException();
        }

        public IList<User> FindAllUsers(IEnumerable<Expression<Func<User, bool>>> criteria, IEnumerable<Expression<Func<User, object>>> orders)
        {
            throw new System.NotImplementedException();
        }

        public IList<User> FindUsersByUserName(string searchString)
        {
            return new List<User>();
        }

        public User FindUserByUserName(string userName)
        {
            return user2;
        }

        public IList<User> FindUsersByEmail(string searchString)
        {
            return (from u in this.users where u.Email == searchString select u).ToList();
        }

        public IList<User> FindUsersByRole(Role role)
        {
            return (from u in this.users where u.Roles.Contains(role) select u).ToList();
        }

        public IList<User> FindUsersByOrganization(Organization organization)
        {
            return (from u in this.users where u.Organizations.Contains(organization) select u).ToList();
        }

        public UserContent GetUserContent(Guid id)
        {
            return new UserContent();
        }

        public void SaveUserContent(UserContent userContent)
        {
            
        }

        public UserType GetUserType(Guid id)
        {
            return this.userType1;
        }

        public UserType GetUserType(string name)
        {
            return this.userTypes.Where(x => x.Code == name).FirstOrDefault();
        }

        public UserType SaveUserType(UserType userType)
        {
            return userType;
        }

        public UserType UpdateUserType(UserType userType)
        {
            return userType;
        }

        public UserType SetDefaultUserType()
        {
            return this.userType1;
        }

        public bool DeleteUserType(UserType userType)
        {
            return true;
        }

        public bool DeleteUserType(Guid id)
        {
            return true;
        }

        public IList<UserType> FindAllUserTypes()
        {
            return this.userTypes;
        }

        public string GenerateUserTypeCode()
        {
            return string.Empty;
        }

        public bool IsEnableUser(int idUser)
        {
            throw new System.NotImplementedException();
        }

        public bool ValidateCredentials(string username, string password)
        {
            var user = this.GetUser(username);

            if (user == null)
            {
                return false;
            }

            var hash = PasswordHelper.CreatePasswordHash(password, user.Salt);

            if (user.Password.Equals(hash))
            {
                return true;
            }

            return false;
        }
        #endregion

        #region Role
        public Role GetRole(int id)
        {
            return (from r in this.roles where r.Id == id select r).SingleOrDefault();
        }

        public Role GetRole(string code)
        {
            return (from r in this.roles where r.Code == code select r).SingleOrDefault();
        }

        public Role SaveRole(Role role)
        {
            if (!this.roles.Contains(role))
            {
                this.roles.Add(role);
            }

            return role;
        }

        public Role UpdateRole(Role role)
        {
            foreach (Role r in this.roles)
            {
                if (r == role)
                {
                    r.Name = role.Name;

                    return r;
                }
            }
            return role;
        }

        public void DeleteRole(Role role)
        {
            foreach (Role r in this.roles)
            {
                if (r == role)
                {
                    this.roles.Remove(r);
                    break;
                }
            }
        }

        public void DeleteRole(int id)
        {
            foreach (Role r in this.roles)
            {
                if (id == r.Id)
                {
                    this.roles.Remove(r);
                    break;
                }
            }
        }

        public IEnumerable<Role> GetRoles(string searchString)
        {
            return this.roles;
        }

        public IList<Role> FindAllRoles()
        {
            return (from r in this.roles select r).ToList();
        }

        public IEnumerable<Role> FindAllRoles(bool hidden)
        {
            return (from r in this.roles where r.Hidden == hidden select r);
        }

        public IEnumerable<Role> FindAllRoles(bool hidden, bool protect)
        {
            return (from r in this.FindAllRoles(hidden) where r.Protected == protect select r);
        }

        public IList<Role> FindRolesByName(string searchString)
        {
            return (from r in this.roles where r.Name == searchString select r).ToList();
        }

        public IList<Role> FindRolesByCode(string code)
        {
            return (from r in this.roles where r.Code == code select r).ToList();
        }

        #endregion

        #region Organization
        public Organization GetOrganization(int id)
        {
            return this.organizations.Where(x => x.Id == id).SingleOrDefault();
        }

        public Organization SaveOrganization(Organization organization)
        {
            this.organizations.Add(organization);
            return organization;
        }

        public Organization UpdateOrganization(Organization organization)
        {
            foreach (Organization org in this.organizations)
            {
                if (org.Id == organization.Id)
                {
                    org.Name = organization.Name;

                    return org;
                }
            }
            return organization;
        }

        public void DeleteOrganization(Organization organization)
        {
            foreach (Organization org in this.organizations)
            {
                if (org == organization)
                {
                    this.organizations.Remove(org);
                    break;
                }
            }
        }

        public void DeleteOrganization(int id)
        {
            foreach (Organization org in this.organizations)
            {
                if (id == org.Id)
                {
                    this.organizations.Remove(org);
                    break;
                }
            }
        }

        public IEnumerable<Organization> GetOrganizations(string searchString)
        {
            return this.organizations;
        }

        public IEnumerable<Organization> GetOrganizations(string searchString, OrganizationType organizationType)
        {
            throw new System.NotImplementedException();
        }

        public IList<Organization> FindAllRootOrganizations()
        {
            return this.organizations;
        }

        public IList<Organization> FindAllOrganizations()
        {
            return this.organizations;
        }

        public IList<Organization> FindAllOrganizationsExceptOne(Organization organization)
        {
            return this.organizations;
        }

        public IList<Organization> FindOrganizationByName(string searchString)
        {
            throw new System.NotImplementedException();
        }

        public IList<Organization> FindPossibleParentOrganizations(Organization organization)
        {
            return new List<Organization>();
        }

        public UserGroup GetUserGroup(int id)
        {
            return this.userGroup1;
        }
        #endregion

        #region UserGroup
        public UserGroup SaveUserGroup(UserGroup userGroup)
        {
            this.userGroups.Add(userGroup);

            return userGroup;
        }

        public UserGroup UpdateUserGroup(UserGroup userGroup)
        {
            foreach (UserGroup grupo in this.userGroups)
            {
                if (grupo == userGroup)
                {
                    grupo.Name = userGroup.Name;

                    return grupo;
                }
            }
            return userGroup;
        }

        public void DeleteUserGroup(UserGroup userGroup)
        {
            foreach (UserGroup userGroup2 in this.userGroups)
            {
                if (userGroup == userGroup2)
                {
                    this.userGroups.Remove(userGroup);
                    break;
                }
            }
        }

        public void DeleteUserGroup(int id)
        {
            foreach (UserGroup userGroup2 in this.userGroups)
            {
                if (id == userGroup2.Id)
                {
                    this.userGroups.Remove(userGroup2);
                    break;
                }
            }
        }

        public IList<UserGroup> FindAllUserGroups()
        {
            return this.userGroups;
        }

        public IList<UserGroup> FindUserGroupByName(string searchString)
        {
            throw new System.NotImplementedException();
        }
        #endregion

        #region OrganizationGroup
        public OrganizationGroup GetOrganizationGroup(int id)
        {
            return this.organizationGroup1;
        }

        public OrganizationGroup SaveOrganizationGroup(OrganizationGroup organizationGroup)
        {
            this.organizationGroups.Add(organizationGroup);
            return organizationGroup;
        }

        public OrganizationGroup UpdateOrganizationGroup(OrganizationGroup organizationGroup)
        {
            foreach (OrganizationGroup org in this.organizationGroups)
            {
                if (org == organizationGroup)
                {
                    org.Name = organizationGroup.Name;

                    return org;
                }
            }
            return organizationGroup;
        }

        public void DeleteOrganizationGroup(OrganizationGroup organizationGroup)
        {
            foreach (OrganizationGroup org in this.organizationGroups)
            {
                if (org == organizationGroup)
                {
                    this.organizationGroups.Remove(org);
                    break;
                }
            }
        }

        public void DeleteOrganizationGroup(int id)
        {
            foreach (OrganizationGroup group in this.organizationGroups)
            {
                if (id == group.Id)
                {
                    this.organizationGroups.Remove(group);
                    break;
                }
            }
        }

        public IList<OrganizationGroup> FindAllOrganizationGroups()
        {
            return this.organizationGroups;
        }

        public IList<OrganizationGroup> FindOrganizationGroupByName(string searchString)
        {
            throw new System.NotImplementedException();
        }
        #endregion

        #region OrganizationType
        public OrganizationType GetOrganizationType(Guid id)
        {
            return this.organizationType1;
        }

        public OrganizationType GetOrganizationType(string name)
        {
            return this.organizationType1;
        }

        public OrganizationType GetOrganizationTypeByCode(string code)
        {
            return this.organizationType1;
        }

        public OrganizationType SaveOrganizationType(OrganizationType organizationType)
        {
            this.organizationTypes.Add(organizationType);
            return organizationType;
        }

        public OrganizationType UpdateOrganizationType(OrganizationType organizationType)
        {
            foreach (OrganizationType org in this.organizationTypes)
            {
                if (org == organizationType)
                {
                    org.Name = organizationType.Name;

                    return org;
                }
            }
            return organizationType;
        }

        public OrganizationType SetDefaultOrganizationType()
        {
            return this.organizationType1;
        }

        public void DeleteOrganizationType(OrganizationType organizationType)
        {
            foreach (OrganizationType org in this.organizationTypes)
            {
                if (org == organizationType)
                {
                    this.organizationTypes.Remove(org);
                    break;
                }
            }
        }

        public void DeleteOrganizationType(Guid id)
        {
            foreach (OrganizationType type in this.organizationTypes)
            {
                if (id == type.Id)
                {
                    this.organizationTypes.Remove(type);
                    break;
                }
            }
        }

        public IList<OrganizationType> FindAllOrganizationTypes()
        {
            return this.organizationTypes;
        }

        public IList<OrganizationType> FindAllRootOrganizationTypes()
        {
            return this.organizationTypes;
        }

        public IList<OrganizationType> FindAllOrganizationTypesWithoutChildrens(OrganizationType currentType)
        {
            return this.organizationTypes;
        }

        public IList<OrganizationType> FindOrganizationTypesByCode(string code)
        {
            return new List<OrganizationType>();
        }

        public IList<OrganizationType> FindOrganizationTypesByCodeExpectActual(string code, Guid id)
        {
            return new List<OrganizationType>();
        }

        public IList<OrganizationType> FindOrganizationTypesByName(string searchString)
        {
            throw new System.NotImplementedException();
        }

        public void DeletePermission(Permission permission)
        {

        }

        public IList<Permission> FindAllPermissions()
        {
            return new List<Permission>();
        }

        #endregion

        public void Initialize()
        {
            throw new System.NotImplementedException();
        }

    }
}