
namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using Common.Attributes;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Providers;
    using Common.Util;
    using Core.Application;
    using Core.Contexts.CodeGenerators;
    using Core.Data;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Settings;
    using Common.Licensing;
    using Core.Contents;
    using CodeGenerators.Context;
    using NHibernate;
    using Adapting.Core.Events;
    using Microsoft.Practices.ServiceLocation;
    using System.Text.RegularExpressions;
    using System.Web.Mvc;
    using System.IO;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Template;
    using Adapting.Core.Portal;
    using System.Web;
    using Adapting.Core.Web.Helpers;
    using Adapting.Common.Messaging;
    using Adapting.Core.Web.Messaging;
    using Adapting.Network.Domain.Messaging;
    using Adapting.Network.Utils;

    [Service]
    public class UserService : IUserService
    {
        private IRepository<User> UserRepository { get; set; }

        private IRepository<UserPasswordHistory> UserPasswordHistoryRepository { get; set; }

        private IContentRepository<Contact> ContactRepository { get; set; }

        private IContentRepository<UserContent> UserContentRepository { get; set; }

        private IRepository<UserType> UserTypeRepository { get; set; }

        private IRepository<Organization> OrganizationRepository { get; set; }

        private IRepository<Role> RoleRepository { get; set; }

        private IRepository<UserGroup> UserGroupRepository { get; set; }

        private IRepository<OrganizationGroup> OrganizationGroupRepository { get; set; }

        private IRepository<OrganizationType> OrganizationTypeRepository { get; set; }

        private IRepository<Permission> PermissionRepository { get; set; }

        private IRepository<IModule> ModuleRepository { get; set; }

        private IRepository<Field> FieldRepository { get; set; }

        private IRepository<FieldValue> FieldValueRepository { get; set; }

        private IRepository<AccessLog> AccessLogRepository { get; set; }        

        public CodeGenerationProvider CodeGenerationProvider { get; set; }

        public IPersistentUtil PersistentUtil { get; set; }

        public StaticContentCodeGenerator ContentCodeGenerator { get; set; }


        public UserService()
        {
            throw new NotImplementedException();
        }

        public UserService(IRepository<User> userRepository, IContentRepository<UserContent> userContentRepository, IRepository<Organization> organizationRepository, IRepository<Role> roleRepository, IRepository<UserGroup> userGroupRepository, IRepository<OrganizationGroup> organizationGroupRepository, IRepository<OrganizationType> organizationTypeRepository, IRepository<UserType> userTypeRepository, IRepository<Permission> permissionRepository, IRepository<IModule> moduleRepository, IRepository<Field> fieldRepository, IRepository<FieldValue> fieldValueRepository, IRepository<AccessLog> accessLogRepository, IContentRepository<Contact> contactRepository, IRepository<UserPasswordHistory> userPasswordHistoryRepository = null)
        {
            this.UserRepository = userRepository;
            this.UserContentRepository = userContentRepository;
            this.UserTypeRepository = userTypeRepository;
            this.OrganizationRepository = organizationRepository;
            this.RoleRepository = roleRepository;
            this.UserGroupRepository = userGroupRepository;
            this.OrganizationGroupRepository = organizationGroupRepository;
            this.OrganizationTypeRepository = organizationTypeRepository;
            this.PermissionRepository = permissionRepository;
            this.FieldRepository = fieldRepository;
            this.FieldValueRepository = fieldValueRepository;
            this.ModuleRepository = moduleRepository;
            this.AccessLogRepository = accessLogRepository;
            this.ContactRepository = contactRepository;
            this.UserPasswordHistoryRepository = userPasswordHistoryRepository;
        }

        public void Initialize()
        {
            // TODO :: Completar la inicialización si es necesaria
        }

        #region Usuarios

        public User GetUser(Guid id)
        {
            var user = this.UserRepository.Get(id);

            if (user != null)
            {
                PersistentUtil.Inicialize(user.Roles);
            }

            return user;
        }

        public IQueryable<UserPasswordHistory> FindAllUserPasswordsHistory()
        {
            return this.UserPasswordHistoryRepository.FindAll();
        }

        public int GetUserPasswordHistoryCount(User user)
        {          
            return this.FindAllUserPasswordsHistory().Where(x => x.User.Id == user.Id).Count();
        }        

        public void DeleteUserPasswordHistory(UserPasswordHistory userPasswordHistory)
        {           
            UserPasswordHistoryRepository.Delete(userPasswordHistory);           
        }

        public bool ExistPasswordInTheHistory(User user, string newPassword)
        {
            var result = false;
            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
            var maxPasswordHistoryEntry = configurationService.GetConfigurationEntry("Network", "MaxNumberPasswordHistory");

            //Comprobar si ya existe la contraseña en el historial
            if (maxPasswordHistoryEntry != null && !string.IsNullOrEmpty(maxPasswordHistoryEntry.Value))
            {
                var maxPasswordHistory = 0;
                if (int.TryParse(maxPasswordHistoryEntry.Value, out maxPasswordHistory))
                {
                    if (maxPasswordHistory > 0)
                    {
                        var userPasswordsHistory = this.FindAllUserPasswordsHistory().Where(x => x.User.Id == user.Id);

                        foreach (var userPasswordHistory in userPasswordsHistory)
                        {
                            //Crear Hash usando el Salt de las contraseñas del historial para validar la nueva contraseña.
                            var newPasswordHash = PasswordHelper.CreatePasswordHash(newPassword, userPasswordHistory.Salt);

                            if (newPasswordHash == userPasswordHistory.Password)
                            {
                                result = true;
                                break;
                            }
                        }
                    }
                }
            }            

            return result;
            
        }

        public void CreateUserPasswordHistory(User user)
        {
            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();    
            UserPasswordHistory userPasswordHistory = null;

            var maxPasswordHistoryEntry = configurationService.GetConfigurationEntry("Network", "MaxNumberPasswordHistory");

            if (maxPasswordHistoryEntry != null && !string.IsNullOrEmpty(maxPasswordHistoryEntry.Value))
            {
                var passwordHistoryEntryValue = 0;
                if (int.TryParse(maxPasswordHistoryEntry.Value, out passwordHistoryEntryValue))
                {
                    if (passwordHistoryEntryValue > 0)
                    {
                        var passwordHistoryCount = GetUserPasswordHistoryCount(user);                       

                        //El total de contraseñas guardadas debe ser menor al limite que está en configuración.
                        if (passwordHistoryCount >= passwordHistoryEntryValue)
                        {
                            var passwordsToDelete = passwordHistoryCount - passwordHistoryEntryValue;
                            var totalDeleted = 0;
                         
                            foreach (var passwordHistory in this.FindAllUserPasswordsHistory().Where(x => x.User.Id == user.Id).OrderBy(x => x.Id))
                            {
                                DeleteUserPasswordHistory(passwordHistory);
                                totalDeleted++;
                                if(totalDeleted  == passwordsToDelete + 1)
                                {
                                    break;
                                }
                            }                            
                        }               

                        //Guardar contraseña anterior en el historial de contraseñas, antes de cambiarla.
                        userPasswordHistory = new UserPasswordHistory();
                        userPasswordHistory.Password = user.Password;
                        userPasswordHistory.Salt = user.Salt;
                        userPasswordHistory.User = user;

                    }
                }
            }           

            if(userPasswordHistory != null)
            {
                UserPasswordHistoryRepository.SaveOrUpdate(userPasswordHistory);
            }         
        }    
      
        public User SaveUser(User user)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingUser(user, e);

            if (!e.Cancel)
            {
                var savedUser = this.UserRepository.SaveOrUpdate(user);

                OnAfterSavingUser(user, e);

                return savedUser;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public User GetUser(string userName)
        {
            var user = this.UserRepository.FindOne(x => x.UserName.Equals(userName));

            if (user != null)
            {
                PersistentUtil.Inicialize(user.Roles);
            }

            return user;
        }

        public User GetUserByMail(string email)
        {
            return UserRepository.FindOne(x => x.Email == email);
        }

        /// <summary>
        /// Determina si el usuario <paramref name="user"/> hace parte de aquellos que no pueden ser editados.
        /// </summary>
        /// <param name="user">Usuario a verificar.</param>
        /// <returns>
        ///   <c>true</c> si el usuario <paramref name="user"/> pertenece a aquellos que no pueden ser editados; de lo contrario, <c>false</c>.
        /// </returns>
        public bool IsUneditatbleUser(User user)
        {
            return (new[] {"partner", "super"}).Contains(user.UserName) || user.Hidden;
        }

        /// <summary>
        /// Determina si el usuario <paramref name="user"/> hace parte de aquellos que no cuentan en la licencia.
        /// </summary>
        /// <param name="user">Usuario a verificar.</param>
        /// <returns>
        ///   <c>true</c> si el usuario <paramref name="user"/> pertenece a aquellos que no cuentan en la licencia; de lo contrario, <c>false</c>.
        /// </returns>
        public bool IsExcludedLicenseUser(User user)
        {
            return (new[] {"partner", "super","test"}).Contains(user.UserName);
        }       

        public User UpdateUser(User user)
        {
            return this.UserRepository.SaveOrUpdate(user);
        }

        private bool ValidateChangeUserType(User user, UserType newUserType)
        {
            if (user == null)
            {
                throw new ArgumentNullException("Usuario nulo");
            }

            if (user.UserType == null)
            {
                throw new ArgumentNullException("Tipo actual de usuario nulo");
            }

            if (newUserType == null)
            {
                throw new ArgumentNullException("Nuevo tipo de usuario nulo");
            }

            // De activo a pasivo valida licencia de pasivo
            if (!user.UserType.IsPassive && newUserType.IsPassive)
            {
                if (IsMaxPassiveUsersLicenceExceeded())
                {
                    throw new OperationNotPossibleException("No puede hacer el cambio debido a que las licencias de usuarios pasivos está completa");
                }
            }

            // De pasivo a activo valida licencia de pasivo
            if (user.UserType.IsPassive && !newUserType.IsPassive)
            {
                if (IsMaxActiveUsersLicenceExceeded())
                {
                    throw new OperationNotPossibleException("No puede hacer el cambio debido a que las licencias de usuarios activos está completa");
                }
            }

            // De igual a igual
            if (user.UserType.Code == newUserType.Code)
            {
                throw new OperationNotPossibleException("Por favor, elija un tipo de usuario diferente al actual.");
            }

            return true;
        }

        public User ChangeUserType(User user, UserType newUserType)
        {
            // Validación
            if (!ValidateChangeUserType(user, newUserType)) return null;

            // Borra los metadatos del usuario
            if (user.Content.FieldValues != null)
            {
                var fieldValues = user.Content.FieldValues;
                foreach (var fieldValue in fieldValues)
                {
                    FieldValueRepository.Delete(fieldValue);
                }
                user.Content.FieldValues.Clear();
            }

            user.UserType = newUserType;

            // De activo a pasivo
            if(newUserType.IsPassive)
            {
                user.Roles.Clear();
                user.Roles.Add(GetRole(Role.Passive));
            }
            else // De activo a activo o de pasivo a activo
            {
                var roles = newUserType.Roles.ToList();
                user.Roles.Clear();
                user.Roles = roles;
                GetOrCreateHiddenRoleForUser(user);
            }
            
            return UserRepository.SaveOrUpdate(user);
        }

        public Organization ChangeOrganizationType(Organization organization, OrganizationType newOrganizationType)
        {
            if (organization == null)
            {
                throw new ArgumentNullException();
            }

            if (newOrganizationType == null)
            {
                throw new ArgumentNullException();
            }

            if (organization.OrganizationType == newOrganizationType)
            {
                return organization;
            }

            if (organization.Content.FieldValues != null)
            {
                var fieldValues = organization.Content.FieldValues;
                foreach (var fieldValue in fieldValues)
                {
                    FieldValueRepository.Delete(fieldValue);
                }
                organization.Content.FieldValues.Clear();
            }

            organization.OrganizationType = newOrganizationType;

            return OrganizationRepository.SaveOrUpdate(organization);
        }

        /// <summary>
        /// Borra el usuario especificado.
        /// </summary>
        /// <param name="user">El usuario a borrar.</param>
        /// <param name="actionUser">El usuario que ejecuta la acción</param>
        /// <exception cref="OperationNotPossibleException">Lanza esta excepción si no es posible realizar la operación.</exception>
        public bool DeleteUser(User user, IPrincipal actionUser)
        {
            var e = new DeleteEventArgs
                        {
                            User = actionUser
                        };

            OnDeletingUserValidation(user, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingUser(user, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            // Borramos logs de acceso
            foreach (var log in this.AccessLogRepository.FindAll().Where(x => x.User == user))
            {
                AccessLogRepository.Delete(log);
            }

            // Borramos usuario
            this.UserRepository.Delete(user);

            OnAfterDeletingUser(user, e);

            return true;
        }

        public bool DeleteUser(Guid id)
        {
            return this.DeleteUser(this.UserRepository.Get(id), null);
        }

        public IQueryable<User> GetUsers()
        {
            return this.UserRepository.FindAll().Where(u => u.Hidden == false).OrderBy(u => u.LastName);
        }

        public IQueryable<User> GetUsers(bool? disabled)
        {
            var query = this.GetUsers();

            if (disabled.HasValue)
            {
                query = query.Where(u => u.Enabled == !disabled);
            }

            return query;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string search)
        {
            var users = this.GetUsers(disabled);

            search = search.ToLower();

            // TODO :: buscar también en campos variables
            return from u in users
                   where
                       u.Email.ToLower().Contains(search) || u.UserName.ToLower().Contains(search) ||
                       u.FirstName.ToLower().Contains(search) || u.LastName.ToLower().Contains(search)
                   select u;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization)
        {
            var users = this.GetUsers(disabled, search);

            if (organization != null)
            {
                users = users.Where(u => u.Organizations.Contains(organization));
            }

            return users;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization, Role role)
        {
            var users = this.GetUsers(disabled, search, organization);

            if (role != null)
            {
                users = users.Where(u => u.Roles.Contains(role));
            }

            return users;
        }

        public IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization, Role role, UserType userType)
        {
            var users = this.GetUsers(disabled, search, organization, role);

            if (userType != null)
            {
                users = users.Where(u => u.UserType == userType);
            }

            return users;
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

        public IQueryable<User> FindAllUsers()
        {
            return from user in this.UserRepository.FindAll() select user;
        }

        public IQueryOver<User, User> FindAllQueryUsers()
        {
            return UserRepository.FindAllQueryOver().Where(x => !x.Hidden);
        }

        public IQueryOver<User, User> FindAllQueryUsers(bool showHidden)
        {
            return showHidden
                ? this.UserRepository.FindAllQueryOver()
                : this.UserRepository.FindAllQueryOver().Where(x => !x.Hidden);
        }

        /// <summary>
        /// Evalua si un usuario pertenece a una Organización
        /// </summary>
        /// <param name="organization"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool IsUserInOrganization(Organization organization, User user)
        {
            var allOrganizations = this.OrganizationRepository.FindAllQueryOver();

            var userOrg = allOrganizations.Where(x => x.Id == organization.Id).JoinQueryOver<User>(x => x.Users).Where(c => c.Id == user.Id);

            return userOrg.RowCount() > 0;
        }

        /// <summary>
        /// Obtiene el complementario de la intersección de todos los usuarios que pertenecen a una organización y el nuevo listado de usuarios
        /// </summary>
        /// <param name="organization"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public IEnumerable<User> FindExcludedUsers(Organization organization, IEnumerable<User> user)
        {
            var userquery =
                this.UserRepository.FindAllQueryOver().WhereRestrictionOn(x => x.Id).Not.IsInG(
                    user.Select(x => x.Id).ToArray()).JoinQueryOver<Organization>(x => x.Organizations).Where(
                        c => c.Id == organization.Id);


            return userquery.List();
        }


        private IEnumerable<Organization> FindExcludedOrganizations(User user, IEnumerable<Organization> organizations)
        {
            //las organizaciones q estan en user.organizations y q no estan en organizations

            return user.Organizations.Where(organization => !organizations.Contains(organization)).ToList();
        }

        private IEnumerable<Organization> FindNewOrganizations(User user, IEnumerable<Organization> organizations)
        {
            //Las organizacione que no está en user.organizations y q si q están en organizatiosn

            var orgs = new List<Organization>();

            foreach (var organization in organizations)
            {
                if (!user.Organizations.Contains(organization))
                {
                    orgs.Add(organization);
                }
            }

            return orgs;
        }

        public void UpdateOrganizationUsers(Organization organization, IEnumerable<User> users, bool isNewOrganization)
        {
            if (isNewOrganization)
            {
                foreach (var user in users)
                {
                    this.AddUserToOrganization(user, organization);
                }

                return;
            }

            //1. Obtengo los nuevos usuarios, es decir, los usuario q pertenecen a users y q no estan en organization.Users
            var newUsers = users.Where(user => !this.IsUserInOrganization(organization, user)).ToList();

            foreach (var user in newUsers)
            {
                this.AddUserToOrganization(user, organization);
            }

            //2. Obtengo los usuarios q se han eliminado de la organización, es decir, los q estan en organization.Users y no estan users.

            var excludedUsers = this.FindExcludedUsers(organization, users);

            foreach (var user in excludedUsers)
            {
                this.RemoveUserFromOrganization(user, organization);
            }
        }

        /// <summary>
        /// Actualiza las organizaciones de un usuario.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="current">Nuevas organizaciones</param>
        /// <param name="isNewUser"></param>
        public void UpdateUserOrganizations(User user, IEnumerable<Organization> current, bool isNewUser)
        {
            if (isNewUser)
            {
                //Si es nuevo se añade el usuario a todas las organizaciones 
                foreach (var organization in current)
                {
                    this.AddUserToOrganization(user, organization);
                }

                return;
            }

            //Mejor trabajar con la info del usuario de la base de datos
            var u = this.UserRepository.Get(user.Id);

            // 1. obtengo las nuevas organizaciones 
            var neworganizations = this.FindNewOrganizations(u, current);

            // 2. obtengo las organizaciones que se han eliminado
            var excluded = this.FindExcludedOrganizations(u, current);

            // Añado el usuario a las nuevas organizaciones y lo elimino de las antiguas

            foreach (var neworganization in neworganizations)
            {
                this.AddUserToOrganization(user, neworganization);
            }

            foreach (var organization in excluded)
            {
                this.RemoveUserFromOrganization(user, organization);
            }
        }

        /// <summary>
        /// Añade el usuario a un organización y si esa organización tiene un rol oculto le añade el rol al usuario.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="organization"></param>
        public void AddUserToOrganization(User user, Organization organization)
        {
            //Añado el usuario a la organización
            organization.AddUser(user);
            //Si tiene un rol la organización, le añado el rol al usuario.

            var orole = this.GetRole(string.Format("o{0}", organization.Id));

            if (orole != null)
            {
                if (!user.Roles.Contains(orole))
                {
                    user.Roles.Add(orole);
                }
            }
        }

        /// <summary>
        /// Elimina un usuario de la organización y si la organización tiene un rol oculto, elimina el rol de la organización del usuario
        /// </summary>
        /// <param name="user"></param>
        /// <param name="organization"></param>
        public void RemoveUserFromOrganization(User user, Organization organization)
        {
            organization.RemoveUser(user);

            var orole = this.GetRole(string.Format("o{0}", organization.Id));

            if (orole != null)
            {
                if (user.Roles.Contains(orole))
                {
                    user.Roles.Remove(orole);
                }
            }
        }

        public IList<User> FindAllUsers(Func<User, bool> order)
        {
            return (from user in this.UserRepository.FindAll() select user).OrderBy(order).ToList();
        }

        public IList<User> FindUsersByUserName(string search)
        {
            return (from user in this.UserRepository.FindAll()
                    where user.UserName == search
                    select user).ToList();
        }

        public User FindUserByUserName(string userName)
        {
            return UserRepository.FindOne(x => x.UserName == userName);
        }

        public IList<User> FindUsersByEmail(string search)
        {
            return (from user in this.UserRepository.FindAll()
                    where user.Email == search
                    select user).ToList();
        }

        public IList<User> FindUsersByRole(Role role)
        {
            return (from user in this.UserRepository.FindAll()
                    where user.Roles.Contains(role)
                    select user).ToList();
        }

        public IQueryable<User> GetUsersByOrganization(Organization organization)
        {
            return (from user in this.UserRepository.FindAll()
                    where user.Organizations.Contains(organization)
                    select user);

        }

        public IList<User> FindUsersByOrganization(Organization organization)
        {
            return this.GetUsersByOrganization(organization).ToList();
        }

        public bool IsEnableUser(int id)
        {
            return this.UserRepository.Get(id).Enabled;
        }

        public UserContent GetUserContent(Guid id)
        {
            return UserContentRepository.Get(id);
        }

        public UserContent GetUserContent(string code)
        {
            return UserContentRepository.FindAll().FirstOrDefault(x => x.Code == code);
        }

        public void SaveUserContent(UserContent userContent)
        {
            UserContentRepository.SaveOrUpdateContent(userContent, false);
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

        #region Contacts
        public Contact GetContact(Guid id)
        {
            return this.ContactRepository.Get(id);
        }

        public Contact GetContact(string code)
        {
            return this.ContactRepository.FindAll().Where(x => x.Code == code).FirstOrDefault();
        }

        public Contact GetContactByEmail(string email)
        {
            return this.ContactRepository.FindAll().Where(x => x.Email == email).FirstOrDefault();
        }

        public Contact SaveContact(Contact contact)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingContact(contact, e);

            if (!e.Cancel)
            {
                var savedContact = this.ContactRepository.SaveOrUpdateContent(contact, false);

                OnAfterSavingContact(contact, e);

                return savedContact;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public void DeleteContact(Contact contact)
        {
            var e = new DeleteEventArgs();

            OnDeletingContactValidation(contact, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingContact(contact, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            //Borramos la categoría
            ContactRepository.Delete(contact);
        }

        public void DeleteContact(Guid id)
        {
            DeleteContact(GetContact(id));
        }

        public IQueryable<Contact> FindAllContact()
        {
            return this.ContactRepository.FindAll().Where(x => x.Code != Contact.RootCode);
        }

        public IQueryable<Contact> FindAllContactByEmail(string email)
        {
            return this.ContactRepository.FindAll().Where(x => x.Code != Contact.RootCode && x.Email == email);
        }

        #endregion

        #region Tipos de usuario

        public string GenerateContactCode()
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Contact));
            var context = new ContactCodeGenerationContext(this);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public UserType GetUserType(Guid id)
        {
            return this.UserTypeRepository.Get(id);
        }

        public UserType GetUserType(string code)
        {
            return this.UserTypeRepository.FindOne(x => x.Code.Equals(code));
        }

        public UserType SaveUserType(UserType userType)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingUserType(userType, e);

            if (!e.Cancel)
            {
                if (userType.Id == Guid.Empty)
                {
                    // TODO:: decidir si guardamos la fecha aqui o en el interceptor
                    userType.DateCreated = DateTime.Now;
                }

                userType.DateModified = DateTime.Now;

                var savedUserType = this.UserTypeRepository.SaveOrUpdate(userType);

                OnAfterSavingUserType(userType, e);

                return savedUserType;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public UserType UpdateUserType(UserType userType)
        {
            if (userType.Id == Guid.Empty)
            {
                userType.DateCreated = DateTime.Now;
            }

            userType.DateModified = DateTime.Now;

            return this.UserTypeRepository.SaveOrUpdate(userType);
        }

        public UserType SetDefaultUserType()
        {
            return this.GetUserType("Interno");
        }

        public bool DeleteUserType(UserType userType)
        {
            var e = new DeleteEventArgs();

            OnDeletingUserTypeValidation(userType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingUserType(userType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            this.UserTypeRepository.Delete(userType);

            return true;
        }

        public bool DeleteUserType(Guid id)
        {
            return this.DeleteUserType(this.UserTypeRepository.Get(id));
        }

        public IQueryable<UserType> FindAllUserTypes()
        {
            // TODO :: no mostar RootUserType? .Except(new[] {UserTypeRepository.FindOne(x => x.Code == UserType.RootCode)})
            return this.UserTypeRepository.FindAll();
        }

        public IList<UserType> FindAllActiveUserTypes()
        {
            return UserTypeRepository.FindAll().Where(x => !x.IsPassive).ToList();
        }

        #endregion

        #region Roles

        public Role SaveRole(Role role)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingRole(role, e);

            if (!e.Cancel)
            {
                var savedRole = this.RoleRepository.SaveOrUpdate(role);

                OnAfterSavingRole(role, e);

                return savedRole;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public Role UpdateRole(Role role)
        {
            return this.RoleRepository.SaveOrUpdate(role);
        }

        public void DeleteRole(Role role)
        {
            var e = new DeleteEventArgs();

            OnDeletingRoleValidation(role, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException("Delete", role);
            }

            OnBeforeDeletingRole(role, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException("Delete", role);
            }

            this.RoleRepository.Delete(role);
        }

        public void DeleteRole(Guid id)
        {
            this.RoleRepository.Delete(this.RoleRepository.Get(id));
        }

        public IEnumerable<Role> GetRoles(string search)
        {
            return from role in this.FindAllRoles() where role.Name.Contains(search) select role;
        }

        public Role GetRole(Guid id)
        {
            return this.RoleRepository.Get(id);
        }

        public Role GetRole(string code)
        {
            return this.RoleRepository.FindAll().Where(x => x.Code == code).SingleOrDefault();
        }

        public IQueryable<Role> FindAllRoles()
        {
            return from role in this.RoleRepository.FindAll()
                   select role;
        }

        public IQueryOver<Role, Role> FindAllQueryRoles()
        {
            return RoleRepository.FindAllQueryOver();
        }

        public IEnumerable<Role> FindAllRoles(bool hidden)
        {
            return (from role in this.RoleRepository.FindAll()
                    where role.Hidden == hidden
                    select role);
        }

        public IEnumerable<Role> FindAllRoles(bool hidden, bool protect)
        {
            return (from role in this.RoleRepository.FindAll()
                    where role.Hidden == hidden && role.IsProtected == protect
                    select role);
        }

        public IList<Role> FindRolesByName(string search)
        {
            return (from role in this.FindAllRoles(false)
                    where role.Name == search
                    select role).ToList();
        }

        public IList<Role> FindRolesByCode(string code)
        {
            return (from role in this.FindAllRoles()
                    where role.Code.ToLowerInvariant() == code.ToLowerInvariant()
                    select role).ToList();
        }

        public IList<Role> FindRolesByCodeExceptActual(string code, Guid id)
        {
            return (from role in this.FindAllRoles()
                    where role.Code.ToLowerInvariant() == code.ToLowerInvariant() && role.Id != id
                    select role).ToList();
        }

        public Role GetRoleEntity(string entity, string code, bool createRole)
        {
            Role role = null;

            entity = entity ?? string.Empty;

            switch (entity.ToLower())
            {
                case "user":

                    var user = this.GetUser(code);

                    if (user != null)
                    {
                        role = this.GetRole("u" + user.Id);

                        if (role == null && createRole)
                        {
                            role = this.GetOrCreateHiddenRoleForUser(user);
                        }
                    }

                    break;

                case "organization":

                    var organization = this.GetOrganization(code);

                    if (organization != null)
                    {
                        role = this.GetRole("o" + organization.Id);

                        if (role == null && createRole)
                        {
                            role = this.GetOrCreateHiddenRoleForOrganization(organization);
                        }
                    }

                    break;

                default:
                    role = this.GetRole(code);
                    break;
            }

            return role;
        }

        #endregion

        #region Organizaciones

        public Organization SaveOrganization(Organization organization)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingOrganization(organization, e);

            if (!e.Cancel)
            {
                CustomFieldHelper.AssingTrdVersion(organization);

                var savedOrganization = this.OrganizationRepository.SaveOrUpdate(organization);

                OnAfterSavingOrganization(organization, e);

                return savedOrganization;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public Organization UpdateOrganization(Organization organization)
        {
            return this.OrganizationRepository.SaveOrUpdate(organization);
        }

        public void DeleteOrganization(Organization organization)
        {
            var e = new DeleteEventArgs();

            OnDeletingOrganizationValidation(organization, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingOrganization(organization, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            this.OrganizationRepository.Delete(organization);
        }

        public void DeleteOrganization(Guid id)
        {
            var organization = this.OrganizationRepository.Get(id);

            if (organization != null)
            {
                DeleteOrganization(organization);
            }
        }

        public IList<Organization> FindAllRootOrganizations()
        {
            return (from organization in this.OrganizationRepository.FindAll()
                    where organization.Parent == null
                    select organization).ToList();
        }

        public Organization GetOrganization(Guid id)
        {
            return this.OrganizationRepository.Get(id);
        }

        public Organization GetOrganization(string code)
        {
            var orgs = OrganizationRepository.FindAll().Where(x => x.Code == code).ToList();

            if (!orgs.Any())
                return null;

            if (orgs.Count == 1)
                return orgs.First();

            var trdVersionActive = CustomFieldHelper.SearchTrdVersion();

            if (trdVersionActive != null)
            {
                var filtered = orgs.Where(x => x.Content.TrdVersionId == trdVersionActive).ToList();

                if (filtered.Count == 1)
                    return filtered.First();

                if (filtered.Count > 1)
                    return filtered.OrderByDescending(x => x.DateCreated).FirstOrDefault();
            }

            return orgs.FirstOrDefault();

        }

        public IEnumerable<Organization> GetOrganizations(string search)
        {
            var organizations = this.OrganizationRepository.FindAll();

            // TODO :: buscar también en campos variables
            return from o in organizations
                   where o.Name.Contains(search)
                   select o;
        }

        public IEnumerable<Organization> GetOrganizations(string search, OrganizationType organizationType)
        {
            var organizations = this.GetOrganizations(search);

            if (organizationType != null)
            {
                organizations = from o in organizations
                                where o.OrganizationType == organizationType
                                select o;
            }

            return organizations;
        }

        public IQueryable<Organization> FindAllOrganizations()
        {
            return (from org in this.OrganizationRepository.FindAll() select org);
        }

        public IQueryable<Organization> FindAllEnableOrganizations()
        {
            return OrganizationRepository.FindAll().Where(x => x.Enabled);
        }

        public IQueryOver<Organization, Organization> FindAllQueryOverOrganizations()
        {
            return OrganizationRepository.FindAllQueryOver();
        }

        public IQueryOver<Organization, Organization> FindAllQueryOrganizations()
        {
            return OrganizationRepository.FindAllQueryOver().Where(x => x.Enabled);
        }
        public IQueryOver<Organization, Organization> FindAllQueryOrganizations(bool IsReadUncommit=false)
        {
            return OrganizationRepository.FindAllQueryOver(IsReadUncommit).Where(x => x.Enabled);
        }
        public IList<Organization> FindOrganizationByName(string search)
        {
            return (from org in this.OrganizationRepository.FindAll()
                    where org.Name == search
                    select org).ToList();
        }

        public IList<Organization> CalculateAllParentsOrganizations(Organization organization)
        {
            var list = new List<Organization>();

            if (organization.Parent != null && organization.Parent.Code != organization.Code)
            {
                list.Add(organization.Parent);
                list.AddRange(CalculateAllParentsOrganizations(organization.Parent));
            }

            return list;
        }

        /// <summary>
        /// Obtiene todas las organizaciones que no son descendientes de la organización pasada como parámetro
        /// </summary>
        /// <param name="organization"></param>
        /// <returns></returns>
        public IList<Organization> FindPossibleParentOrganizations(Organization organization)
        {
            return OrganizationRepository.FindAll().Where(x => x.Content.Parent.Id != organization.Id).ToList();
        }

        public IList<Organization> FindOrganizationsByParent(Organization parentOrganization)
        {
            return OrganizationRepository.FindAll().Where(x => x.Parent == parentOrganization).ToList();
        }

        public IList<Organization> FindOrganizationsByCodeExceptActual(string code, Guid id)
        {
            return (from organization in this.FindAllOrganizations()
                    where organization.Code.ToLowerInvariant() == code.ToLowerInvariant() && organization.Id != id
                    select organization).ToList();
        }

        public bool ExistOrganization(string code)
        {
            return this.GetOrganization(code) != null;
        }

        public bool ExistOrganization(Guid id)
        {
            return this.OrganizationRepository.Any(x=> x.Id == id);
        }

        [Obsolete("Este metodo esta obsoleto, porfavor use el metodo GenerateOrganizationCode(Organization parent, OrganizationType organizationType).")]
        public string GenerateOrganizationCode()
        {
            var context = new OrganizationCodeGenerationContext(this);

            return this.ContentCodeGenerator.Generate(typeof(Organization), GlobalSettings.Current.OrganizationsCodeGenerator, context);
        }

        [Obsolete("Este metodo esta obsoleto, porfavor use el metodo GenerateOrganizationCode(Organization parent, OrganizationType organizationType).")]
        public string GenerateOrganizationCode(Organization parent)
        {
            var context = new OrganizationCodeGenerationContext(this, parent);

            return this.ContentCodeGenerator.Generate(typeof(Organization), GlobalSettings.Current.OrganizationsCodeGenerator, context);
        }

        [Obsolete("Este metodo esta obsoleto, porfavor use el metodo GenerateOrganizationCode(Organization parent, OrganizationType organizationType).")]
        public string GenerateOrganizationCode(OrganizationType organizationType)
        {
            var context = new OrganizationCodeGenerationContext(this, organizationType);

            return this.ContentCodeGenerator.Generate(typeof(Organization), GlobalSettings.Current.OrganizationsCodeGenerator, context);
        }

        public string GenerateOrganizationCode(Organization parent, OrganizationType organizationType, bool commit = true)
        {
            var context = parent != null
                ? (organizationType != null
                    ? new OrganizationCodeGenerationContext(this, parent, organizationType)
                    : new OrganizationCodeGenerationContext(this, parent))
                : (organizationType != null
                    ? new OrganizationCodeGenerationContext(this, organizationType)
                    : new OrganizationCodeGenerationContext(this));

            return this.ContentCodeGenerator.Generate(typeof(Organization), GlobalSettings.Current.OrganizationsCodeGenerator, context, commit, OrganizationCount);
        }

        public int OrganizationCount(string code)
        {
            return this.OrganizationRepository.FindAllQueryOver().Where( x => x.Code == code).RowCount();
        }

        public bool IsOrganizationCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Organization), GlobalSettings.Current.OrganizationsCodeGenerator);

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return true;
        }

        #endregion

        #region Grupos de usuarios

        public UserGroup GetUserGroup(Guid id)
        {
            return this.UserGroupRepository.Get(id);
        }

        public UserGroup GetUserGroup(string code)
        {
            return this.UserGroupRepository.FindAll().Where(x => x.Code == code).FirstOrDefault();
        }

        public UserGroup SaveUserGroup(UserGroup userGroup)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingUserGroup(userGroup, e);

            if (!e.Cancel)
            {
                var savedUserGroup = this.UserGroupRepository.SaveOrUpdate(userGroup);

                OnAfterSavingUserGroup(userGroup, e);

                return savedUserGroup;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public UserGroup UpdateUserGroup(UserGroup userGroup)
        {
            return this.UserGroupRepository.SaveOrUpdate(userGroup);
        }

        public void DeleteUserGroup(UserGroup userGroup)
        {
            var e = new DeleteEventArgs();

            OnDeletingUserGroupValidation(userGroup, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException("Delete", userGroup);
            }

            OnBeforeDeletingUserGroup(userGroup, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException("Delete", userGroup);
            }

            this.UserGroupRepository.Delete(userGroup);

        }

        public void DeleteUserGroup(Guid id)
        {
            this.UserGroupRepository.Delete(this.UserGroupRepository.Get(id));
        }

        public IList<UserGroup> FindAllUserGroups()
        {
            return (from userGroup in this.UserGroupRepository.FindAll() select userGroup).ToList();
        }

        public IList<UserGroup> FindUserGroupByName(string search)
        {
            return (from userGroup in this.UserGroupRepository.FindAll()
                    where userGroup.Name == search
                    select userGroup).ToList();
        }

        #endregion

        #region Grupos de organizaciones

        public OrganizationGroup GetOrganizationGroup(Guid id)
        {
            return this.OrganizationGroupRepository.Get(id);
        }

        public OrganizationGroup GetOrganizationGroup(string code)
        {
            return this.OrganizationGroupRepository.FindAll().Where(x => x.Code == code).FirstOrDefault();
        }

        public OrganizationGroup SaveOrganizationGroup(OrganizationGroup organizationGroup)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingOrganizationGroup(organizationGroup, e);

            if (!e.Cancel)
            {
                var savedOrganizationGroup = this.OrganizationGroupRepository.SaveOrUpdate(organizationGroup);

                OnAfterSavingOrganizationGroup(organizationGroup, e);

                return savedOrganizationGroup;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public OrganizationGroup UpdateOrganizationGroup(OrganizationGroup organizationGroup)
        {
            if (organizationGroup.Id == Guid.Empty)
            {
                organizationGroup.DateCreated = DateTime.Now;
            }

            organizationGroup.DateModified = DateTime.Now;

            return this.OrganizationGroupRepository.SaveOrUpdate(organizationGroup);
        }

        public void DeleteOrganizationGroup(OrganizationGroup organizationGroup)
        {
            var e = new DeleteEventArgs();

            OnDeletingOrganizationGroupValidation(organizationGroup, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException("Delete", organizationGroup);
            }

            OnBeforeDeletingOrganizationGroup(organizationGroup, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException("Delete", organizationGroup);
            }
            foreach (var organization in
                organizationGroup.Organizations.Where(organization => organization.OrganizationGroups != null))
            {
                organization.OrganizationGroups.Remove(organizationGroup);
            }

            this.OrganizationGroupRepository.Delete(organizationGroup);
        }

        public void DeleteOrganizationGroup(Guid id)
        {
            DeleteOrganizationGroup(this.OrganizationGroupRepository.Get(id));
        }

        public IList<OrganizationGroup> FindAllOrganizationGroups()
        {
            return (from orgGroup in this.OrganizationGroupRepository.FindAll() select orgGroup).ToList();
        }

        public IList<OrganizationGroup> FindOrganizationGroupByName(string search)
        {
            return (from orgGroup in this.OrganizationGroupRepository.FindAll()
                    where orgGroup.Name == search
                    select orgGroup).ToList();
        }

        #endregion

        #region Tipos de organizaciones

        public OrganizationType GetOrganizationType(Guid id)
        {
            return this.OrganizationTypeRepository.Get(id);
        }

        public OrganizationType GetOrganizationType(string code)
        {
            return this.OrganizationTypeRepository.FindOne(x => x.Code.Equals(code));
        }

        public OrganizationType SaveOrganizationType(OrganizationType organizationType)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingOrganizationType(organizationType, e);

            if (!e.Cancel)
            {
                var savedOrganizationType = this.OrganizationTypeRepository.SaveOrUpdate(organizationType);

                OnAfterSavingOrganizationType(organizationType, e);

                return savedOrganizationType;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public OrganizationType UpdateOrganizationType(OrganizationType organizationType)
        {
            return this.OrganizationTypeRepository.SaveOrUpdate(organizationType);
        }

        public OrganizationType SetDefaultOrganizationType()
        {
            return this.GetOrganizationType("Empresa");
        }

        public void DeleteOrganizationType(OrganizationType organizationType)
        {
            var e = new DeleteEventArgs();

            OnDeletingOrganizationTypeValidation(organizationType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingOrganizationType(organizationType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            // Le asignamos como padre de los hijos del elemento a borrar al padre de este
            if (organizationType.Children.Count > 0)
            {
                foreach (var type in organizationType.Children)
                {
                    organizationType.Parent.AddChildren(type);
                }
                this.OrganizationTypeRepository.Update(organizationType.Parent as OrganizationType);
            }

            this.OrganizationTypeRepository.Delete(organizationType);

        }

        public void DeleteOrganizationType(Guid id)
        {
            this.DeleteOrganizationType(this.OrganizationTypeRepository.Get(id));
        }

        public IQueryable<OrganizationType> FindAllOrganizationTypes()
        {
            return from orgType in this.OrganizationTypeRepository.FindAll() select orgType;
        }

        public IQueryable<OrganizationType> FindAllRootOrganizationTypes()
        {
            return from orgType in this.OrganizationTypeRepository.FindAll() where orgType.Parent == null select orgType;
        }

        public IList<OrganizationType> FindOrganizationTypesByName(string search)
        {
            return (from orgType in this.OrganizationTypeRepository.FindAll()
                    where orgType.Name.ToString(Thread.CurrentThread.CurrentCulture.Name) == search
                    select orgType).ToList();
        }

        public IList<OrganizationType> FindAllOrganizationTypesWithoutChildren(OrganizationType currentType)
        {
            var childtypes = new List<OrganizationType> { currentType };

            foreach (var childtype in currentType.Children)
            {
                childtypes.Add(childtype as OrganizationType);
                childtypes.AddRange(GetChildTypes(childtype as OrganizationType));
            }

            return OrganizationTypeRepository.FindAll().ToList().Except(childtypes).ToList();
        }

        public IList<OrganizationType> FindOrganizationTypesByCode(string code)
        {
            return OrganizationTypeRepository.FindAll().Where(x => x.Code == code).ToList();
        }

        public IList<OrganizationType> FindOrganizationTypesByCodeExpectActual(string code, Guid id)
        {
            return OrganizationTypeRepository.FindAll().Where(x => x.Code == code && x.Id != id).ToList();
        }

        public string GenerateUserTypeCode()
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(UserType), GlobalSettings.Current.UserTypesCodeGenerator);
            var context = new UserTypeCodeGenerationContext(this);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        private IList<OrganizationType> GetChildTypes(OrganizationType organizationType)
        {
            var childOrganizationTypes = new List<OrganizationType>();

            var childs = OrganizationTypeRepository.FindAll().Where(x => x.Parent.Id == organizationType.Id).ToList();

            if (childs.Count > 0)
            {
                foreach (var child in childs)
                {
                    childOrganizationTypes.Add(child);

                    childOrganizationTypes.AddRange(GetChildTypes(child));
                }
            }

            return childOrganizationTypes;
        }

        #endregion

        public IList<Permission> FindAllPermissions()
        {
            return (from permission in this.PermissionRepository.FindAll() select permission).ToList();
        }

        public void DeletePermission(Permission permission)
        {
            this.PermissionRepository.Delete(permission);
        }

        public Role GetOrCreateHiddenRoleForUser(User user)
        {
            var userRole = this.GetRole("u" + user.Id);

            if (userRole != null)
            {
                // Le asignamos el rol a la entidad
                if (!user.Roles.Contains(userRole) && user.UserType != null && !user.UserType.IsPassive)
                {
                    user.Roles.Add(userRole);
                }
                return userRole;
            }

            userRole = new Role
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = string.Format("Internal Role for user {0}.", user.UserName),
                Hidden = true,
                Name = user.FullName,
                Code = "u" + user.Id
            };

            this.SaveRole(userRole);

            // Le asignamos el rol a la entidad
            if (!user.Roles.Contains(userRole))
            {
                user.Roles.Add(userRole);
            }

            this.UpdateUser(user);

            return userRole;
        }

        public Role GetOrCreateAnyRol(string code)
        {
            Guid guid;
            if (Guid.TryParse(code, out guid))
                return this.GetOrCreateAnyRol(guid);

            Role role = this.GetRole(code);
            if(role == null)
            {
                var u = this.GetUser(code);
                if(u != null)
                {
                    role = this.GetOrCreateHiddenRoleForUser(u);
                }
                else
                {
                    var o = this.GetOrganization(code);
                    if(o != null)
                    {
                        role = this.GetOrCreateHiddenRoleForOrganization(o);
                    }
                }
            }
            return role;
        }

        public Role GetOrCreateAnyRol(Guid id)
        {
            Role role = this.GetRole(id);
            if (role == null)
            {
                var u = this.GetUser(id);
                if (u != null)
                {
                    role = this.GetOrCreateHiddenRoleForUser(u);
                }
                else
                {
                    var o = this.GetOrganization(id);
                    if (o != null)
                    {
                        role = this.GetOrCreateHiddenRoleForOrganization(o);
                    }
                }
            }
            return role;
        }

        public List<Guid> GetIdsRolesFromUser(User user)
        {
            var ids = new List<Guid>();

            // TODO :: ¿No sería más fácil filtrar la lista de tareas por rol?
            // Obtenemos tareas asociadas a los roles del usuario
            foreach (var role in user.Roles)
            {
                if (ids.All(x => x != role.Id))
                {
                    ids.Add(role.Id);
                }
            }

            // Obtenemos tareas asociadas a alguna organización del usuario
            foreach (var organization in user.Organizations)
            {
                var organizationRole = organization.Roles.FirstOrDefault(x => x.Code == "o" + organization.Id);
                if (organizationRole != null && ids.All(x => x != organizationRole.Id))
                {
                    if (organizationRole != null)
                    {
                        ids.Add(organizationRole.Id);
                    }

                }
            }

            //Obtenemos las tareas asignadas al rol usuario en caso que no haya sido añadido a user.Roles
            var userRol = GetOrCreateHiddenRoleForUser(user);
            if (ids.All(x => x != userRol.Id))
            {
                ids.Add(userRol.Id);
            }

            return ids;
        }

        public List<User> GetUsersByRolList(List<Role> roles)
        {
            var result = new List<User>();

            foreach (var role in roles.Where(x => x.Hidden))
            {
                if (role.Code.StartsWith("u"))
                {
                    if (Guid.TryParse(role.Code.TrimStart('u'), out var userId))
                    {
                        var user = GetUser(userId);
                        result.Add(user);
                    }
                }
            }

            return result;
        }

        public List<Organization> GetOrganizationsByRolList(List<Role> roles)
        {
            var result = new List<Organization>();

            foreach (var role in roles.Where(x => x.Hidden))
            {
                if (role.Code.StartsWith("o"))
                {
                    if (Guid.TryParse(role.Code.TrimStart('o'), out var organizationId))
                    {
                        var organization = GetOrganization(organizationId);
                        result.Add(organization);
                    }
                }
            }

            return result;
        }

        public List<Role> GetRolesByUserList(List<User> users, List<Role> roles)
        {
            foreach (var user in users)
            {
                var role = GetOrCreateHiddenRoleForUser(user);
                if (role != null)
                {
                    if (!roles.Contains(role))
                    {
                        roles.Add(role);
                    }
                }
            }

            return roles;
        }

        public List<Role> GetRolesByOrganizationList(List<Organization> organizations, List<Role> roles)
        {
            foreach (var organization in organizations)
            {
                var role = GetOrCreateHiddenRoleForOrganization(organization);
                if (role != null)
                {
                    if (!roles.Contains(role))
                    {
                        roles.Add(role);
                    }
                }
            }

            return roles;
        }

        public Role GetOrCreateHiddenRoleForOrganization(Organization organization)
        {
            var organizationRole = this.GetRole("o" + organization.Id);

            if (organizationRole != null)
            {
                return organizationRole;
            }

            organizationRole = new Role
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = string.Format("Internal Role for organization {0}.", organization.Code),
                Hidden = true,
                Name = organization.Name,
                Code = "o" + organization.Id
            };

            this.SaveRole(organizationRole);

            // Le asignamos el rol a la entidad
            if (!organization.Roles.Contains(organizationRole))
            {
                organization.Roles.Add(organizationRole);
            }

            //Le asignamos el rol a todos los usuarios

            if (organization.Users.Any())
            {
                foreach (var user in organization.Users)
                {
                    if (!user.Roles.Contains(organizationRole))
                    {
                        user.Roles.Add(organizationRole);
                    }
                }
            }

            this.UpdateOrganization(organization);

            return organizationRole;
        }

        /// <summary>
        /// LICENSE::MaxUsers -> Validación de la licencia para el número máximo de usuarios activos. Son todos los usuarios menos los de tipo pasivo y los deshabilitados
        /// </summary>
        /// <returns></returns>
        public bool IsMaxActiveUsersLicenceExceeded()
        {
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            try
            {
                var license = License.Load(dataPath);
                
                if (license.MaxActiveUsers == -1)
                {
                    return false; // No hay límite de usuarios
                }

                var numActiveUsers = this.UserRepository.FindAll().Count(x => !x.UserType.IsPassive && x.Enabled);

                //se restan de las licencias los usuarios especiales: partner, Super, Test, Admin
                if (this.GetUser("partner") != null)
                {
                    numActiveUsers -= 1;
                }
                
                if (this.GetUser("test") != null)
                {
                    numActiveUsers -= 1;
                }

                if (this.GetUser("super") != null)
                {
                    numActiveUsers -= 1;
                }

                if (this.GetUser("admin") != null)
                {
                    numActiveUsers -= 1;
                }

                // Restamos los tres usuarios ocultos que vienen con la carga básica: super, partner, admin y test

                return license.MaxActiveUsers <= numActiveUsers;
            }
            catch (LicenseException)
            {
                return true;
            }
        }

        /// <summary>
        /// devuelve la cantidad de usuarios admitidos en licencia.
        /// estos son los admitidos por la licencia no los configurados en parametrización
        /// </summary>
        /// <returns></returns>
        public int CountUsersLicence(bool passive)
        {
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            try
            {
                var license = License.Load(dataPath);

                return passive ? license.MaxPassiveUsers : license.MaxActiveUsers;
            }
            catch (LicenseException)
            {
                return 0;
            }
        }

        public int GetCountUserWithoutUserSpecial(bool passive)
        {
            var users = passive ? this.UserRepository.FindAll().Where(x => x.UserType.IsPassive && x.Enabled) : this.UserRepository.FindAll().Where(x => !x.UserType.IsPassive && x.Enabled);
             
             var numActiveUsers = users.Count();
            //se restan de las licencias los usuarios especiales: partner, Super, Test, Admin
             if (users.Any(x=> x.UserName == "partner"))
            {
                numActiveUsers -= 1;
            }

             if (users.Any(x => x.UserName == "test"))
            {
                numActiveUsers -= 1;
            }

             if (users.Any(x => x.UserName == "super"))
            {
                numActiveUsers -= 1;
            }

             if (users.Any(x => x.UserName == "admin"))
            {
                numActiveUsers -= 1;
            }
            return numActiveUsers;
        }

        /// <summary>
        /// LICENSE::MaxUsers -> Validación de la licencia para el número máximo de usuarios activos. Son todos los usuarios menos los de tipo pasivo y los deshabilitados
        /// </summary>
        /// <returns></returns>
        public bool IsMaxActiveUsersLicenceExceeded(int maxUserConfig)
        {
            try
            {
                var numActiveUsers = this.UserRepository.FindAll().Count(x => !x.UserType.IsPassive && x.Enabled);
                
                //se restan de las licencias los usuarios especiales: partner, Super, Test, Admin
                if (this.GetUser("partner") != null)
                {
                    numActiveUsers -= 1;
                }

                if (this.GetUser("test") != null)
                {
                    numActiveUsers -= 1;
                }

                if (this.GetUser("super") != null)
                {
                    numActiveUsers -= 1;
                }

                if (this.GetUser("admin") != null)
                {
                    numActiveUsers -= 1;
                }

                return maxUserConfig <= numActiveUsers;
            }
            catch (LicenseException)
            {
                return true;
            }
        }

        /// <summary>
        /// LICENSE::MaxActiveUsers -> Obtiene el número máximo de usuarios activos permitidos por la licencia
        /// </summary>
        /// <returns>-1 si no tiene límite de usuarios</returns>
        public int GetMaxActiveUsersByLicense()
        {
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            try
            {
                var license = License.Load(dataPath);

                return license.MaxActiveUsers;
            }
            catch (LicenseException)
            {
                return 0;
            }
        }

        /// <summary>
        /// LICENSE::Usuarios_Pasivos_Max -> Validación de la licencia para el número máximo de usuarios pasivos
        /// </summary>
        /// <returns></returns>
        public bool IsMaxPassiveUsersLicenceExceeded()
        {
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            try
            {
                var license = License.Load(dataPath);

                if (license.MaxPassiveUsers == -1)
                {
                    return false; // No hay límite de usuarios pasivos
                }

                var numPassiveUsers = this.UserRepository.FindAll().Count(x => x.UserType.IsPassive && x.Enabled);

                return license.MaxPassiveUsers <= numPassiveUsers;
            }
            catch (LicenseException)
            {
                return true;
            }
        }

        /// <summary>
        /// LICENSE::Usuarios_Pasivos_Max -> Validación de la licencia para el número máximo de usuarios pasivos
        /// </summary>
        /// <returns></returns>
        public bool IsMaxPassiveUsersLicenceExceeded(int maxUserConfig)
        {
            try
            {
                var numPassiveUsers = this.UserRepository.FindAll().Count(x => x.UserType.IsPassive && x.Enabled);

                return maxUserConfig <= numPassiveUsers;
            }
            catch (LicenseException)
            {
                return true;
            }
        }

        /// <summary>
        /// LICENSE::Usuarios_Pasivos_Max -> Obtiene el número máximo de usuarios pasivos permitidos por la licencia
        /// </summary>
        /// <returns>-1 si no tiene límite de usuarios pasivos</returns>
        public int GetMaxPassiveUsersByLicense()
        {
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            try
            {
                var license = License.Load(dataPath);

                return license.MaxPassiveUsers;
            }
            catch (LicenseException)
            {
                return 0;
            }
        }

        #region Eventos
        /// <summary>
        /// Evento para añadir validaciones adicionales a medida a las entidades de abox
        /// <remarks></remarks>
        /// </summary>
        public static event EventHandler<ValidateEventArgs> ValidateUser;

        public void OnValidateUser(User item, ValidateEventArgs e)
        {
            if (ValidateUser != null)
            {
                ValidateUser(item, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingContact;

        public void OnBeforeSavingContact(Contact contact, SaveEventArgs e)
        {
            if (BeforeSavingContact != null)
            {
                BeforeSavingContact(contact, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingContact;

        public void OnAfterSavingContact(Contact contact, SaveEventArgs e)
        {
            if (AfterSavingContact != null)
            {
                AfterSavingContact(contact, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingOrganizationGroup;

        public void OnBeforeSavingOrganizationGroup(OrganizationGroup organizationGroup, SaveEventArgs e)
        {
            if (BeforeSavingOrganizationGroup != null)
            {
                BeforeSavingOrganizationGroup(organizationGroup, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingOrganizationGroup;

        public void OnAfterSavingOrganizationGroup(OrganizationGroup organizationGroup, SaveEventArgs e)
        {
            if (AfterSavingOrganizationGroup != null)
            {
                AfterSavingOrganizationGroup(organizationGroup, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingOrganizationType;

        public void OnBeforeSavingOrganizationType(OrganizationType organizationType, SaveEventArgs e)
        {
            if (BeforeSavingOrganizationType != null)
            {
                BeforeSavingOrganizationType(organizationType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingOrganizationType;

        public void OnAfterSavingOrganizationType(OrganizationType organizationType, SaveEventArgs e)
        {
            if (AfterSavingOrganizationType != null)
            {
                AfterSavingOrganizationType(organizationType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingRole;

        public void OnBeforeSavingRole(Role role, SaveEventArgs e)
        {
            if (BeforeSavingRole != null)
            {
                BeforeSavingRole(role, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingRole;

        public void OnAfterSavingRole(Role role, SaveEventArgs e)
        {
            if (AfterSavingRole != null)
            {
                AfterSavingRole(role, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingUserGroup;

        public void OnBeforeSavingUserGroup(UserGroup userGroup, SaveEventArgs e)
        {
            if (BeforeSavingUserGroup != null)
            {
                BeforeSavingUserGroup(userGroup, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingUserGroup;

        public void OnAfterSavingUserGroup(UserGroup userGroup, SaveEventArgs e)
        {
            if (AfterSavingUserGroup != null)
            {
                AfterSavingUserGroup(userGroup, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingUserType;

        public void OnBeforeSavingUserType(UserType userType, SaveEventArgs e)
        {
            if (BeforeSavingUserType != null)
            {
                BeforeSavingUserType(userType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingUserType;

        public void OnAfterSavingUserType(UserType userType, SaveEventArgs e)
        {
            if (AfterSavingUserType != null)
            {
                AfterSavingUserType(userType, e);
            }
        }


        public static event EventHandler<SaveEventArgs> BeforeSavingUser;

        public void OnBeforeSavingUser(User user, SaveEventArgs e)
        {
            if (BeforeSavingUser != null)
            {
                BeforeSavingUser(user, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingUser;

        public void OnAfterSavingUser(User user, SaveEventArgs e)
        {
            if (AfterSavingUser != null)
            {
                AfterSavingUser(user, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingOrganization;

        public void OnBeforeSavingOrganization(Organization organization, SaveEventArgs e)
        {
            if (BeforeSavingOrganization != null)
            {
                BeforeSavingOrganization(organization, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingOrganization;

        public void OnAfterSavingOrganization(Organization organization, SaveEventArgs e)
        {
            if (AfterSavingOrganization != null)
            {
                AfterSavingOrganization(organization, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> DeletingRoleValidation;

        private void OnDeletingRoleValidation(Role role, DeleteEventArgs e)
        {
            if (DeletingRoleValidation != null)
            {
                DeletingRoleValidation(role, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingRole;

        private void OnBeforeDeletingRole(Role role, DeleteEventArgs e)
        {
            if (BeforeDeletingRole != null)
            {
                BeforeDeletingRole(role, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingUserValidation;

        private void OnDeletingUserValidation(User user, DeleteEventArgs e)
        {
            if (DeletingUserValidation != null)
            {
                DeletingUserValidation(user, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingUser;

        private void OnBeforeDeletingUser(User user, DeleteEventArgs e)
        {
            if (BeforeDeletingUser != null)
            {
                BeforeDeletingUser(user, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> AfterDeletingUser;

        private void OnAfterDeletingUser(User user, DeleteEventArgs e)
        {
            if (AfterDeletingUser != null)
            {
                AfterDeletingUser(user, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> DeletingUserTypeValidation;

        private void OnDeletingUserTypeValidation(UserType userType, DeleteEventArgs e)
        {
            if (DeletingUserTypeValidation != null)
            {
                DeletingUserTypeValidation(userType, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingUserType;

        private void OnBeforeDeletingUserType(UserType userType, DeleteEventArgs e)
        {
            if (BeforeDeletingUserType != null)
            {
                BeforeDeletingUserType(userType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingUserGroupValidation;

        private void OnDeletingUserGroupValidation(UserGroup userGroup, DeleteEventArgs e)
        {
            if (DeletingUserGroupValidation != null)
            {
                DeletingUserGroupValidation(userGroup, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingUserGroup;

        private void OnBeforeDeletingUserGroup(UserGroup userGroup, DeleteEventArgs e)
        {
            if (BeforeDeletingUserGroup != null)
            {
                BeforeDeletingUserGroup(userGroup, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingOrganizationValidation;

        private void OnDeletingOrganizationValidation(Organization organization, DeleteEventArgs e)
        {
            if (DeletingOrganizationValidation != null)
            {
                DeletingOrganizationValidation(organization, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingOrganization;

        private void OnBeforeDeletingOrganization(Organization organization, DeleteEventArgs e)
        {
            if (BeforeDeletingOrganization != null)
            {
                BeforeDeletingOrganization(organization, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingOrganizationTypeValidation;

        private void OnDeletingOrganizationTypeValidation(OrganizationType organizationType, DeleteEventArgs e)
        {
            if (DeletingOrganizationTypeValidation != null)
            {
                DeletingOrganizationTypeValidation(organizationType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingOrganizationType;

        private void OnBeforeDeletingOrganizationType(OrganizationType organizationType, DeleteEventArgs e)
        {
            if (BeforeDeletingOrganizationType != null)
            {
                BeforeDeletingOrganizationType(organizationType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingOrganizationGroupValidation;

        private void OnDeletingOrganizationGroupValidation(OrganizationGroup organizationGroup, DeleteEventArgs e)
        {
            if (DeletingOrganizationGroupValidation != null)
            {
                DeletingOrganizationGroupValidation(organizationGroup, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingOrganizationGroup;

        private void OnBeforeDeletingOrganizationGroup(OrganizationGroup organizationGroup, DeleteEventArgs e)
        {
            if (BeforeDeletingOrganizationGroup != null)
            {
                BeforeDeletingOrganizationGroup(organizationGroup, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingContactValidation;

        private void OnDeletingContactValidation(Contact contact, DeleteEventArgs e)
        {
            if (DeletingContactValidation != null)
            {
                DeletingContactValidation(contact, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingContact;

        private void OnBeforeDeletingContact(Contact contact, DeleteEventArgs e)
        {
            if (BeforeDeletingContact != null)
            {
                BeforeDeletingContact(contact, e);
            }
        }

        #endregion

        public bool NotifyForUser(User user, string password, string body)
        {
            //servicios
            var messagingService = ServiceLocator.Current.GetInstance<IMessagingService>();
            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            var BodyTemplate = helper.Resource("Core, " + body);

            var senderAddress = new MailAddress(GlobalSettings.Current.Client, MailSettings.Current.MailingMail);
            var recipientAddress = new MailAddress(user.Name, user.Email);

            //plantilla para la notificacion
            Template notifyTemplate = null;

            try
            {
                SiteView siteView = siteService.GetSiteViewByDomain("public");

                string url;

                if (siteView == null)
                {
                    url = HttpContext.Current != null
                                ? string.Format("{0}://{1}{2}", HttpContext.Current.Request.Url.Scheme,
                                                HttpContext.Current.Request.Url.Authority,
                                                HttpContext.Current.Request.ApplicationPath)
                                : string.Empty;
                }
                else
                {
                    url = SiteViewHelpers.GetSiteViewUrl(new HttpContextWrapper(HttpContext.Current),
                                                            siteView.Domain);
                }

                string siteViewMode = GlobalSettings.Current.SiteViewMode;
                string showPath = siteViewMode.ToLower();

                //-------------- Para configuración por PATH ------------------//
                if (showPath.ToLower() != "domain")
                    url = string.Format("{0}/", url);

                //-------------- Armar el Subject del correo ------------------//
                string subject = string.Format("Notificacion abox: Activacion de cuenta");

                //-------------- Armar el body del correo ------------------//
                BodyTemplate = BuildTemplate(user, BodyTemplate, password);
                

                var values = new List<TemplateFieldValue>
                                {
                                    new TemplateFieldValue(TemplateFieldType.Text, "Body", BodyTemplate),
                                    new TemplateFieldValue(TemplateFieldType.Text, "ClientName",
                                                        GlobalSettings.Current.Client),
                                    new TemplateFieldValue(TemplateFieldType.Text, "ClientMail",
                                                        MailSettings.Current.ContactMail),
                                    new TemplateFieldValue(TemplateFieldType.Date, "SendDate",
                                                        DateTime.Now.ToLocalTime().ToString()),
                                    new TemplateFieldValue(TemplateFieldType.Text, "Url", url),
                                };

                var repository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                if (notifyTemplate == null)
                    notifyTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);

                var htmlBody = MailNotificationFactory.GetMailBody(values, repository, notifyTemplate, user.DefaultLanguage);

                MailMessageData mailMessageData = new MailMessageData(subject, htmlBody);

                return messagingService.Send(senderAddress, recipientAddress, mailMessageData);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public bool NotifyForUserWithPassExpired(User user)
        {
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            //Servicios
            var messagingService = ServiceLocator.Current.GetInstance<IMessagingService>();
            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            var salt = PasswordHelper.CreateSalt(8);
            var dateToExpire = DateTime.Now.ToUniversalTime().AddHours(3);
            TemporalDatasUtils.Sessions.ServerVariables.Set(user.UserName + "_hashNewPassword", salt, user.UserName, dateToExpire);

            // Url
            SiteView siteView = siteService.GetSiteViewByDomain("public");

            string url;

            if (siteView == null)
            {
                url = HttpContext.Current != null
                            ? string.Format("{0}://{1}{2}", HttpContext.Current.Request.Url.Scheme,
                                            HttpContext.Current.Request.Url.Authority,
                                            HttpContext.Current.Request.ApplicationPath)
                            : string.Empty;
            }
            else
            {
                url = SiteViewHelpers.GetSiteViewUrl(new HttpContextWrapper(HttpContext.Current),
                                                        siteView.Domain);
            }

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower();

            //-------------- Para configuración por PATH ------------------//
            if (showPath.ToLower() != "domain")
                url = string.Format("{0}/", url);
   
            try
            {
                // Construimos y enviamos el recordatorio
                var body = helper.Resource("Core, SendNotificationToUserAndChangePassword", string.Format("{0}Login/ResetPassword?userName={1}&hash={2}", url, user.Name, HttpUtility.UrlEncode(salt)));

                // Campos a sustituir en la plantilla
                var values = new List<TemplateFieldValue>
                            {
                                new TemplateFieldValue(TemplateFieldType.Text, "Body", body),
                                new TemplateFieldValue(TemplateFieldType.Text, "ClientName", GlobalSettings.Current.Client),
                                new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", MailSettings.Current.ContactMail),
                                new TemplateFieldValue(TemplateFieldType.Date, "SendDate",  DateTime.Now.ToLocalTime().ToString()),
                                new TemplateFieldValue(TemplateFieldType.Text, "Url", url)
                            };

                var repository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                var notifyTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);

                var htmlBody = MailNotificationFactory.GetMailBody(values, repository, notifyTemplate, user.DefaultLanguage);

                string subject = string.Format("Notificacion abox: Activacion de cuenta");

                var message = new MailMessageData(subject, htmlBody);

                var mailRecipient = new MailAddress(user.FullName, user.Email);
                
                var mailSender = new MailAddress(string.Empty, MailSettings.Current.MailingMail);

                var send = messagingService.Send(mailSender, mailRecipient, message);
            }
            catch (Exception)
            {

                throw;
            }

            return false;
        }

        private string BuildTemplate(User user, string body, string Password)
        {
            if (Regex.IsMatch(body, @"(\[)") && Regex.IsMatch(body, @"(\])"))
            {

                var Keywords = Regex.Matches(body, @"(\[.*?\])");
                foreach (Match Keyword in Keywords)
                {

                    switch (Keyword.Value.ToLower())
                    {
                        case "[username]":
                            body = body.Replace(Keyword.Value, user.FirstName);
                            break;
                        case "[usercode]":
                            body = body.Replace(Keyword.Value, user.UserName);
                            break;
                        case "[userpass]":
                            body = body.Replace(Keyword.Value, Password);
                            break;
                    }
                }
            }
            if (body.ToLower().Contains(@"\n"))
            {
                body = body.Replace(@"\n", "<br>");
            }
            return body;
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }
    }
}