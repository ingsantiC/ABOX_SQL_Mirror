namespace Adapting.Core.TestHelpers.Services
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Security.Principal;
    using Adapting.Core.Events;
    using Adapting.Core.Membership;
    using Common.Culture;
    using Common.Util;
    using NHibernate;

    public class TestUserService : IUserService
    {
        private readonly User user1;
        private readonly User user2;
        private readonly User user3;
        private readonly User user4;
        private readonly UserType userType1, userType2, passiveUserType, rootUserType;
        private readonly Role role1, role2, role7, user2Role, passiveRole, organization1Role;
        private readonly Organization organization1, organization2, parentOrganization;
        private readonly OrganizationType organizationType1;
        private readonly OrganizationGroup organizationGroup1;

        private readonly UserGroup userGroup1;
        private readonly IList<UserGroup> userGroups;
        private readonly IList<User> users;
        private readonly IList<Role> roles;
        private readonly IList<Organization> organizations, rootOrganizations;
        private readonly IList<OrganizationType> organizationTypes;
        private readonly IList<OrganizationGroup> organizationGroups;
        private readonly IList<UserType> userTypes;
        private readonly IList<Contact> contacts;

        private readonly Contact contact1;

        public TestUserService()
        {
            this.userType1 = new UserType { Code = "CLI", Name = new CultureString("es","Interno") };
            this.userType1.GetType().GetProperty("Id").SetValue(this.userType1, new Guid(), null);

            this.userType2 = new UserType {Code = "EMP", Name = new CultureString("es","Clientes") };
            this.userType2.GetType().GetProperty("Id").SetValue(this.userType2, new Guid(), null);

            this.passiveUserType = new UserType { Code = UserType.PassiveCode, Name = new CultureString("es", UserType.PassiveCode) };
            this.passiveUserType.GetType().GetProperty("Id").SetValue(this.passiveUserType, new Guid(), null);

            this.rootUserType = new UserType { Code = UserType.RootCode, Name = new CultureString("es", UserType.RootCode) };
            this.userType2.GetType().GetProperty("Id").SetValue(this.rootUserType, new Guid(), null);

            this.userTypes = new List<UserType> { this.userType1, userType2, passiveUserType, rootUserType };

            var salt = PasswordHelper.CreateSalt(8);

            this.user1 = new User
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

            this.user2 = new User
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

            this.user3 = new User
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

            this.user4 = new User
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

            this.user1.GetType().GetProperty("Id").SetValue(this.user1, new Guid("50CD2EAD-4330-4AC6-9468-B220E65832CD"), null);
            this.user2.GetType().GetProperty("Id").SetValue(this.user2, new Guid("CDB02AFF-93B4-47DE-A25B-57A95F1DE071"), null);
            this.user3.GetType().GetProperty("Id").SetValue(this.user3, new Guid("15352D04-A3E2-4CB1-95C7-EAABB9E2FB6E"), null);
            this.user4.GetType().GetProperty("Id").SetValue(this.user4, new Guid("BE7521AB-25AE-45D9-B588-EB8054EB286E"), null);

            this.users = new List<User> { this.user1, this.user2, this.user3, this.user4 };

            this.role1 = new Role {Name = "role1", Code = "__ALL__", UserTypes = new List<UserType>() {userType1}};
            this.role1.GetType().GetProperty("Id").SetValue(this.role1, new Guid("CFA1E787-E581-4035-A91E-CA30E9E1B85F"), null);

            this.role2 = new Role { Name = "role2", Code = "role2" };
            this.role2.GetType().GetProperty("Id").SetValue(this.role2, new Guid("2B1192A0-48A2-48E8-85BD-24D5C7A0EEAD"), null);

            this.role7 = new Role { Name = "Consultor", Code = "role7" };
            this.role7.GetType().GetProperty("Id").SetValue(this.role7, new Guid("B36E8C8B-CFB4-4A41-891C-033A66B403B1"), null);

            this.user2Role = new Role { Name = "Role User 2", Code = "u2" };
            this.user2Role.GetType().GetProperty("Id").SetValue(this.user2Role, new Guid("562998BF-0499-4A1C-9AD1-D488C7C36F6D"), null);

            this.passiveRole = new Role { Name = "passiveRole", Code = Role.Passive, UserTypes = new List<UserType>() { passiveUserType } };
            this.passiveRole.GetType().GetProperty("Id").SetValue(this.passiveRole, new Guid("110CB9F9-7480-4113-87FE-041D3AE8CDFE"), null);

            this.organization1Role = new Role { Name = "Role Organization 1", Code = "o1" };
            this.organization1Role.GetType().GetProperty("Id").SetValue(this.organization1Role, new Guid("0703C7E6-EF20-4F47-B1B5-58638EA667CC"), null);

            parentOrganization = new Organization
                                     {
                                         DateCreated = DateTime.Now,
                                         DateModified = DateTime.Now,
                                         Name = "parentOrganization",
                                         Code = "org0"
                                     };


            this.organization1 = new Organization
                                     {
                                         DateCreated = DateTime.Now,
                                         DateModified = DateTime.Now,
                                         Name = "organization1",
                                         Code= "org1",
                                         Parent = parentOrganization
                                     };

            this.organization1.GetType().GetProperty("Id").SetValue(this.organization1, new Guid("9D04E9E8-8596-4296-962C-F1B161741986"), null);

            this.organization2 = new Organization
                                     {
                                         DateCreated = DateTime.Now,
                                         DateModified = DateTime.Now,
                                         Name = "organization2",
                                         Code = "org2",
                                         Parent = parentOrganization
                                     };

            this.organization2.GetType().GetProperty("Id").SetValue(this.organization2, new Guid("D7483B12-F658-4946-B843-F6728B3DAC46"), null);

            parentOrganization.AddChildren(organization1);
            parentOrganization.AddChildren(organization2);

            this.userGroup1 = new UserGroup
                                  {
                                      DateCreated = DateTime.Now,
                                      DateModified = DateTime.Now,
                                      Name = "group 1",
                                      Code = "group1"
                                  };

            contact1 = new Contact
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Name = "Primer contacto",
                Code = "cont-01",
                Email = "prueba@prueba.com",
                FirstName = "Contacto",
                LastName = "Primero",
                BirthdayDate = DateTime.Now

            };

            contacts= new List<Contact>
                          {
                              contact1
                          };

            //this.userGroup1.GetType().GetProperty("Id").SetValue(this.userGroup1, 1, null);

            this.organizationGroup1 = new OrganizationGroup() { Name = "organization group1", Code = "group1" };
            //this.organizationGroup1.GetType().GetProperty("Id").SetValue(this.organizationGroup1, 1, null);

            this.organizationType1 = new OrganizationType() { Name = new CultureString("es","type1"), Code = "code1"};
            this.organizationType1.GetType().GetProperty("Id").SetValue(this.organizationType1, new Guid(), null);

            this.user1.Roles.Add(this.role1);
            this.user1.Organizations.Add(this.organization1);
            this.user1.UserGroups.Add(this.userGroup1);

            this.organization1.OrganizationType = this.organizationType1;
            this.organization2.OrganizationType = this.organizationType1;

            this.userGroups = new List<UserGroup> { this.userGroup1 };
            this.organizations = new List<Organization> { this.organization1, organization2 };
            rootOrganizations = new List<Organization> { parentOrganization};
            this.roles = new List<Role> { this.role1, this.role2, this.role7, this.user2Role, this.passiveRole, this.organization1Role };
            this.organizationTypes = new List<OrganizationType> { this.organizationType1 };
            this.organizationGroups = new List<OrganizationGroup> { this.organizationGroup1 };
        }

        #region User
        public User GetUser(Guid id)
        {
            return this.users.Where(x => x.Id == id).SingleOrDefault();
        }

        public User GetUser(string userName)
        {
            return (from u in this.users where u.UserName == userName select u).SingleOrDefault();
        }

        public User GetUserByMail(string email)
        {
            return user1;
        }

        public bool IsUneditatbleUser(User user)
        {
            return (new[] { "test", "partner", "super" }).Contains(user.UserName) || user.Hidden;
        }

        public bool IsExcludedLicenseUser(User user)
        {
            return (new[] { "test", "partner", "super" }).Contains(user.UserName);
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

        public bool DeleteUser(User user, IPrincipal actionUser)
        {
            foreach (var usuario in this.users)
            {
                if (user == usuario)
                {
                    this.users.Remove(user);
                    break;
                }
            }

            return true;
        }

        public bool DeleteUser(User user)
        {
            foreach (var usuario in this.users)
            {
                if (user == usuario)
                {
                    this.users.Remove(user);
                    break;
                }
            }

            return true;
        }

        public bool DeleteUser(Guid id)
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

        public IQueryable<User> GetUsers(bool? showDisabled)
        {
            if (showDisabled.HasValue)
            {
                return this.users.Where(x => x.Enabled == !showDisabled).AsQueryable();
            }

            return this.users.AsQueryable();
        }

        public IEnumerable<User> GetUsers(bool? showDisabled, string search)
        {
            return this.users;
        }

        public IEnumerable<User> GetUsers(bool? showDisabled, string search, Organization organization)
        {
            return this.users;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization, Role role)
        {
            return this.users;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization, Role role, UserType userType)
        {
            return from u in this.GetUsers(disabled) where u.UserName.Contains(search) || u.FirstName.Contains(search) || u.LastName.Contains(search) select u;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization, Role role, UserType userType, UserGroup userGroup)
        {
            var users = this.GetUsers(disabled, search, organization, role, userType);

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

        public IQueryable<User> FindAllUsers()
        {
            return this.users.AsQueryable();
        }

        public IQueryOver<User, User> FindAllQueryUsers()
        {
            return null;
        }

        public IQueryOver<User, User> FindAllQueryUsers(bool showHidden)
        {
            return null;
        }

        /// <summary>
        /// Evalua si un usuario pertenece a una Organización
        /// </summary>
        /// <param name="organization"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool IsUserInOrganization(Organization organization, User user)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Obtiene todos los usuarios que pertenecen a una organización y que no pertenecen al nuevo listado de usuarios
        /// </summary>
        /// <param name="organization"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public IEnumerable<User> FindExcludedUsers(Organization organization, IEnumerable<User> user)
        {
            return new List<User>();
        }

        public void UpdateOrganizationUsers(Organization organization, IEnumerable<User> users, bool isNewOrganization)
        {
            
        }

        /// <summary>
        /// Actualiza las organizaciones de un usuario.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="current">Nuevas organizaciones</param>
        /// <param name="isNewUser"></param>
        public void UpdateUserOrganizations(User user, IEnumerable<Organization> current, bool isNewUser)
        {
            return;
        }

        /// <summary>
        /// Añade el usuario a un organización y si esa organización tiene un rol oculto le añade el rol al usuario.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="organization"></param>
        public void AddUserToOrganization(User user, Organization organization)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Elimina un usuario de la organización y si la organización tiene un rol oculto, elimina el rol de la organización del usuario
        /// </summary>
        /// <param name="user"></param>
        /// <param name="organization"></param>
        public void RemoveUserFromOrganization(User user, Organization organization)
        {
            throw new NotImplementedException();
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

        public IList<User> FindUsersByUserName(string search)
        {
            return new List<User>();
        }

        public User FindUserByUserName(string userName)
        {
            return user2;
        }

        public IList<User> FindUsersByEmail(string search)
        {
            return (from u in this.users where u.Email == search select u).ToList();
        }

        public IList<User> FindUsersByRole(Role role)
        {
            return (from u in this.users where u.Roles.Contains(role) select u).ToList();
        }

        public IQueryable<User> GetUsersByOrganization(Organization organization)
        {
            throw new NotImplementedException();
        }

        public IList<User> FindUsersByOrganization(Organization organization)
        {
            return (from u in this.users where u.Organizations.Contains(organization) select u).ToList();
        }

        public UserContent GetUserContent(Guid id)
        {
            return new UserContent();
        }

        public UserContent GetUserContent(string code)
        {
            return new UserContent();
        }

        public void SaveUserContent(UserContent userContent)
        {
            
        }

        public IList<string> ImportUsers(Stream stream, bool overwrite)
        {
            return new List<string>();
        }

        public int GetCountUserWithoutUserSpecial(bool passive)
        {
            throw new NotImplementedException();
        }

        public bool IsMaxActiveUsersLicenceExceeded(int maxUserConfig)
        {
            throw new NotImplementedException();
        }

        public bool IsMaxActiveUsersLicenceExceeded()
        {
            return false;
        }

        public int GetMaxActiveUsersByLicense()
        {
            return 100;
        }

        public bool IsMaxPassiveUsersLicenceExceeded()
        {
            return true;
        }

        public bool IsMaxPassiveUsersLicenceExceeded(int maxUserConfig)
        {
            throw new NotImplementedException();
        }

        public int GetMaxPassiveUsersByLicense()
        {
            throw new NotImplementedException();
        }

        public Contact GetContact(Guid id)
        {
            return contact1;
        }

        public Contact GetContact(string code)
        {
            return contact1;
        }

        public Contact GetContactByEmail(string email)
        {
            return null;
        }

        public Contact SaveContact(Contact contact)
        {
            return contact1;
        }

        public void DeleteContact(Contact contact)
        {
            
        }

        public void DeleteContact(Guid id)
        {
            
        }

        public IQueryable<Contact> FindAllContact()
        {
            return contacts.AsQueryable();
        }

        public IQueryable<Contact> FindAllContactByEmail(string email)
        {
            return contacts.AsQueryable();
        }

        public string GenerateContactCode()
        {
            return string.Empty;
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

        public IQueryable<UserType> FindAllUserTypes()
        {
            return this.userTypes.AsQueryable();
        }

        public IList<UserType> FindAllActiveUserTypes()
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

        public int CountUsersLicence(bool passive)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Role
        public Role GetRole(Guid id)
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

        public void DeleteRole(Guid id)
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

        public IEnumerable<Role> GetRoles(string search)
        {
            return this.roles;
        }

        public IQueryable<Role> FindAllRoles()
        {
            return (from r in this.roles select r).AsQueryable();
        }

        public IQueryOver<Role, Role> FindAllQueryRoles()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Role> FindAllRoles(bool hidden)
        {
            return (from r in this.roles where r.Hidden == hidden select r);
        }

        public IEnumerable<Role> FindAllRoles(bool hidden, bool protect)
        {
            return (from r in this.FindAllRoles(hidden) where r.IsProtected == protect select r);
        }

        public IList<Role> FindRolesByName(string search)
        {
            return (from r in this.roles where r.Name == search select r).ToList();
        }

        public IList<Role> FindRolesByCode(string code)
        {
            return (from r in this.roles where r.Code == code select r).ToList();
        }

        public IList<Role> FindRolesByCodeExceptActual(string code, Guid id)
        {
            return (from r in this.roles where r.Code == code && r.Id != id select r).ToList();
        }

        public Role GetRoleEntity(string entity, string code, bool createRole)
        {
            throw new NotImplementedException();
        }

        public Role GetOrCreateAnyRol(string code)
        {
            return new Role();
        }

        public Role GetOrCreateAnyRol(Guid id)
        {
            return new Role();
        }

        public Role GetOrCreateHiddenRoleForUser(User user)
        {
            return new Role();
        }

        public Role GetOrCreateHiddenRoleForOrganization(Organization organization)
        {
            return new Role();
        }

        #endregion

        #region Organization
        public Organization GetOrganization(Guid id)
        {
            return organization1;
            //return this.organizations.Where(x => x.Id == id).FirstOrDefault();
        }

        public Organization GetOrganization(string code)
        {
            return organization2;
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

        public Organization ChangeOrganizationType(Organization organization, OrganizationType newOrganizationType)
        {
            foreach (Organization org in this.organizations)
            {
                if (org.Id == organization.Id)
                {
                    org.OrganizationType = newOrganizationType;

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

        public void DeleteOrganization(Guid id)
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

        public IEnumerable<Organization> GetOrganizations(string search)
        {
            return this.organizations;
        }

        public IEnumerable<Organization> GetOrganizations(string search, OrganizationType organizationType)
        {
            throw new System.NotImplementedException();
        }

        public IList<Organization> FindAllRootOrganizations()
        {
            return rootOrganizations;
        }

        public IQueryable<Organization> FindAllOrganizations()
        {
            return this.organizations.AsQueryable();
        }

        public IList<Organization> FindAllEnableOrganizations()
        {
            return this.organizations;
        }

        public IQueryOver<Organization, Organization> FindAllQueryOverOrganizations()
        {
            throw new System.NotImplementedException();
        }

        public IQueryOver<Organization, Organization> FindAllQueryOrganizations()
        {
            throw new System.NotImplementedException();
        }

        public IList<Organization> FindAllOrganizationsExceptOne(Organization organization)
        {
            return this.organizations;
        }

        public IList<Organization> FindOrganizationByName(string search)
        {
            throw new System.NotImplementedException();
        }

        public IList<Organization> CalculateAllParentsOrganizations(Organization organization)
        {
            throw new NotImplementedException();
        }

        public IList<Organization> FindPossibleParentOrganizations(Organization organization)
        {
            return new List<Organization>();
        }

        public IList<Organization> FindOrganizationsByCode(string code)
        {
            return new List<Organization>();
        }

        public IList<Organization> FindOrganizationsByParent(Organization parentOrganization)
        {
            return new List<Organization>();
        }

        public IList<Organization> FindOrganizationsByCodeExceptActual(string code, Guid id)
        {
            return new List<Organization>();
        }

        public bool IsOrganizationCodeEditable()
        {
            return false;
        }

        public string GenerateOrganizationCode()
        {
            return "Code";
        }

        public string GenerateOrganizationCode(Organization parent)
        {
            return "Code";
        }

        public string GenerateOrganizationCode(OrganizationType organizationType)
        {
            return "Code";
        }

        public string GenerateOrganizationCode(Organization parent, OrganizationType organizationType, bool commit = true)
        {
            return "Code";
        }

        public bool ExistOrganization(string code)
        {
            return false;
        }

        public bool ExistOrganization(Guid id)
        {
            return false;
        }

        public UserGroup GetUserGroup(Guid id)
        {
            return this.userGroup1;
        }

        public UserGroup GetUserGroup(string code)
        {
            return code == "newGroup" ? null : userGroup1;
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

        public void DeleteUserGroup(Guid id)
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

        public IList<UserGroup> FindUserGroupByName(string search)
        {
            throw new System.NotImplementedException();
        }
        #endregion

        #region OrganizationGroup
        public OrganizationGroup GetOrganizationGroup(Guid id)
        {
            return this.organizationGroup1;
        }

        public OrganizationGroup GetOrganizationGroup(string code)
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

        public void DeleteOrganizationGroup(Guid id)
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

        public IList<OrganizationGroup> FindOrganizationGroupByName(string search)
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

        public IQueryable<OrganizationType> FindAllOrganizationTypes()
        {
            return this.organizationTypes.AsQueryable();
        }

        public IQueryable<OrganizationType> FindAllRootOrganizationTypes()
        {
            return this.organizationTypes.AsQueryable();
        }

        public IList<OrganizationType> FindAllOrganizationTypesWithoutChildren(OrganizationType currentType)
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

        public IList<OrganizationType> FindOrganizationTypesByName(string search)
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



        IQueryable<Organization> IUserService.FindAllEnableOrganizations()
        {
            throw new NotImplementedException();
        }

        public List<Guid> GetIdsRolesFromUser(User user)
        {
            throw new NotImplementedException();
        }

        public List<User> GetUsersByRolList(List<Role> roles)
        {
            throw new NotImplementedException();
        }

        public List<Role> GetRolesByUserList(List<User> users, List<Role> roles)
        {
            throw new NotImplementedException();
        }

        public List<Role> GetRolesByOrganizationList(List<Organization> organizations, List<Role> roles)
        {
            throw new NotImplementedException();
        }

        public List<Organization> GetOrganizationsByRolList(List<Role> roles)
        {
            throw new NotImplementedException();
        }

        public int OrganizationCount(string code)
        {
            throw new NotImplementedException();
        }

        public void OnValidateUser(User user, ValidateEventArgs e)
        {
            throw new NotImplementedException();
        }

        public int GetUserPasswordHistoryCount(User user)
        {
            throw new NotImplementedException();
        }

        public void CreateUserPasswordHistory(User user)
        {
            throw new NotImplementedException();
        }

        public bool ExistPasswordInTheHistory(User user, string newPassword)
        {
            throw new NotImplementedException();
        }

        public void DeleteUserPasswordHistory(UserPasswordHistory userPasswordHistory)
        {
            throw new NotImplementedException();
        }

        public bool NotifyForUser(User user, string password, string body)
        {
            throw new NotImplementedException();
        }

        public bool NotifyForUserWithPassExpired(User user)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<Organization, Organization> FindAllQueryOrganizations(bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }
    }
}