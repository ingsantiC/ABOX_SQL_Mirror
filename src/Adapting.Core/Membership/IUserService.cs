// <copyright file="IUserService.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-07-23</date>
// <summary>IUserService</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Adapting.Core.Events;
    using Common.Interfaces;
    using NHibernate;

    public interface IUserService : IService
    {
        // USERS
        User GetUser(Guid id);

        User GetUser(string userName);

        User GetUserByMail(string email);

        /// <summary>
        /// Determina si el usuario <paramref name="user"/> hace parte de aquellos que no pueden ser editados.
        /// </summary>
        /// <param name="user">Usuario a verificar.</param>
        /// <returns>
        ///   <c>true</c> si el usuario <paramref name="user"/> pertenece a aquellos que no pueden ser editados; de lo contrario, <c>false</c>.
        /// </returns>
        bool IsUneditatbleUser(User user);

        /// <summary>
        /// Determina si el usuario <paramref name="user"/> hace parte de aquellos que no cuentan en la licencia.
        /// </summary>
        /// <param name="user">Usuario a verificar.</param>
        /// <returns>
        ///   <c>true</c> si el usuario <paramref name="user"/> pertenece a aquellos que no cuentan en la licencia; de lo contrario, <c>false</c>.
        /// </returns>
        bool IsExcludedLicenseUser(User user);

        User SaveUser(User user);

        User UpdateUser(User user);

        User ChangeUserType(User user, UserType newUserType);

        bool DeleteUser(User user, IPrincipal actionUser);

        bool DeleteUser(Guid id);

        IQueryable<User> GetUsers();

        int GetUserPasswordHistoryCount(User user);

        bool ExistPasswordInTheHistory(User user, string newPassword);

        void CreateUserPasswordHistory(User user);

        void DeleteUserPasswordHistory(UserPasswordHistory userPasswordHistory);

        IQueryable<User> GetUsers(bool? disabled);

        IEnumerable<User> GetUsers(bool? disabled, string search);

        IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization);

        IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization, Role role);

        IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization, Role role, UserType userType);

        IEnumerable<User> GetUsers(bool? disabled, string search, Organization organization, Role role, UserType userType, UserGroup userGroup);

        IQueryable<User> FindAllUsers();

        IQueryOver<User, User> FindAllQueryUsers();

        List<Guid> GetIdsRolesFromUser(User user);

        List<User> GetUsersByRolList(List<Role> roles);

        int OrganizationCount(string code);

        List<Role> GetRolesByUserList(List<User> users, List<Role> roles);

        List<Role> GetRolesByOrganizationList(List<Organization> organizations, List<Role> roles);

        List<Organization> GetOrganizationsByRolList(List<Role> roles);

        IQueryOver<User, User> FindAllQueryUsers(bool showHidden);

        /// <summary>
        /// Evalua si un usuario pertenece a una Organización
        /// </summary>
        /// <param name="organization"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        bool IsUserInOrganization(Organization organization, User user);

        /// <summary>
        /// Obtiene todos los usuarios que pertenecen a una organización y que no pertenecen al nuevo listado de usuarios
        /// </summary>
        /// <param name="organization"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        IEnumerable<User> FindExcludedUsers(Organization organization, IEnumerable<User> user);

        /// <summary>
        /// Actualiza los usuarios pertenecientes a una organización
        /// </summary>
        /// <param name="organization">Organización a actualizar</param>
        /// <param name="users">Usuarios que forman parte de la organización actualizada</param>
        /// <param name="isNewOrganization">Indica si es una organización nueva o una edición</param>
        void UpdateOrganizationUsers(Organization organization, IEnumerable<User> users, bool isNewOrganization);

        /// <summary>
        /// Actualiza las organizaciones de un usuario.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="current">Nuevas organizaciones</param>
        /// <param name="isNewUser"></param>
        void UpdateUserOrganizations(User user, IEnumerable<Organization> current, bool isNewUser);

        /// <summary>
        /// Añade el usuario a un organización y si esa organización tiene un rol oculto le añade el rol al usuario.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="organization"></param>
        void AddUserToOrganization(User user, Organization organization);

        /// <summary>
        /// Elimina un usuario de la organización y si la organización tiene un rol oculto, elimina el rol de la organización del usuario
        /// </summary>
        /// <param name="user"></param>
        /// <param name="organization"></param>
        void RemoveUserFromOrganization(User user, Organization organization);

        IList<User> FindUsersByUserName(string search);

        User FindUserByUserName(string userName);

        IList<User> FindUsersByEmail(string search);

        IList<User> FindUsersByRole(Role role);

        IQueryable<User> GetUsersByOrganization(Organization organization);

        IList<User> FindUsersByOrganization(Organization organization);

        UserContent GetUserContent(Guid id);

        UserContent GetUserContent(string code);

        void SaveUserContent(UserContent userContent);

        bool ValidateCredentials(string userName, string password);

        /// <summary>
        /// devuelve la cantidad de usuarios admitidos en licencia.
        /// estos son los admitidos por la licencia no los configurados en parametrización
        /// </summary>
        /// <returns></returns>
        
        int CountUsersLicence(bool passive);
        /// <summary>
        /// Elimina un usuario de la organización y si la organización tiene un rol oculto, elimina el rol de la organización del usuario
        /// </summary>
        /// <param name="user"></param>
        /// <param name="organization"></param>
        void OnValidateUser(User user, ValidateEventArgs e);

        /// <summary>
        /// Retorna la cantidad de usuarios activos excluyendo los usuarios especiales, si existen
        /// </summary>
        /// <returns></returns>
        int GetCountUserWithoutUserSpecial(bool passive);

        /// <summary>
        /// comprueba que la cantidad de usuarios activos sea menor a lo configurado por el administrador,
        /// independietemente de la cantidad que admita la licencia
        /// </summary>
        /// <param name="maxUserConfig">Usar ConfigurationService.GetConfigurationEntry("Network", "MaxActiveUsers").value para obtener este parametro</param>
        /// <returns></returns>
        bool IsMaxActiveUsersLicenceExceeded(int maxUserConfig);

        bool IsMaxActiveUsersLicenceExceeded();

        int GetMaxActiveUsersByLicense();

        bool IsMaxPassiveUsersLicenceExceeded();

        /// <summary>
        /// comprueba que la cantidad de usuarios pasivos sea menor a lo configurado por el administrador,
        /// independietemente de la cantidad que admita la licencia
        /// </summary>
        /// <param name="maxUserConfig">Usar ConfigurationService.GetConfigurationEntry("Network", "MaxPassiveUsers").value para obtener este parametro</param>
        /// <returns></returns>
        bool IsMaxPassiveUsersLicenceExceeded(int maxUserConfig);

        int GetMaxPassiveUsersByLicense();

        #region Contacts
        Contact GetContact(Guid id);
        Contact GetContact(string code);
        Contact GetContactByEmail(string email);
        Contact SaveContact(Contact contact);

        void DeleteContact(Contact contact);
        void DeleteContact(Guid id);

        IQueryable<Contact> FindAllContact();
        IQueryable<Contact> FindAllContactByEmail(string email);

        string GenerateContactCode();

        #endregion


        // USER TYPES
        UserType GetUserType(Guid id);

        UserType GetUserType(string code);

        UserType SaveUserType(UserType userType);

        UserType UpdateUserType(UserType userType);

        UserType SetDefaultUserType();

        bool DeleteUserType(UserType userType);

        bool DeleteUserType(Guid id);

        IQueryable<UserType> FindAllUserTypes();

        IList<UserType> FindAllActiveUserTypes();

        string GenerateUserTypeCode();

        // ROLES
        Role GetRole(Guid id);

        Role GetRole(string code);

        Role SaveRole(Role role);

        Role UpdateRole(Role role);

        void DeleteRole(Role role);

        void DeleteRole(Guid id);

        IEnumerable<Role> GetRoles(string search);

        IQueryable<Role> FindAllRoles();

        IQueryOver<Role, Role> FindAllQueryRoles();

        IEnumerable<Role> FindAllRoles(bool hidden);

        IEnumerable<Role> FindAllRoles(bool hidden, bool protect);

        IList<Role> FindRolesByName(string search);

        IList<Role> FindRolesByCode(string code);

        IList<Role> FindRolesByCodeExceptActual(string code, Guid id);

        /// <summary>
        /// Obtiene el rol oculto asociado a la entidad (usuario u organización) o bien el propio rol
        /// </summary>
        /// <param name="entity">Entida que representa el rol (user, organization o role)</param>
        /// <param name="code">Código de la entidad</param>
        /// <param name="createRole">Si se trata de un código de usuario u organización existente, creará el rol oculto que lo representa</param>
        /// <returns>Rol</returns>
        Role GetRoleEntity(string entity, string code, bool createRole);

        /// <summary>
        /// Crea o busca un rol, rol de usuario o rol de organización
        /// </summary>
        /// <param name="code"></param>
        /// <returns>El role creado</returns>
        Role GetOrCreateAnyRol(string code);

        /// <summary>
        /// Crea o busca un rol, rol de usuario o rol de organización
        /// </summary>
        /// <param name="id"></param>
        /// <returns>El role creado</returns>
        Role GetOrCreateAnyRol(Guid id);

        /// <summary>
        /// Crea un rol oculto para el usuario (Se utiliza para asignar permisos, tareas, etc.)
        /// </summary>
        /// <param name="user"></param>
        /// <returns>El role creado</returns>
        Role GetOrCreateHiddenRoleForUser(User user);

        /// <summary>
        /// Crea un rol oculto para la organización (Se utiliza para asignar permisos, tareas, etc.)
        /// </summary>
        /// <param name="organization"></param>
        /// <returns>El role creado</returns>
        Role GetOrCreateHiddenRoleForOrganization(Organization organization);

        // ORGANIZATIONS
        Organization GetOrganization(Guid id);

        Organization GetOrganization(string code);

        Organization SaveOrganization(Organization organization);

        Organization UpdateOrganization(Organization organization);

        void DeleteOrganization(Organization organization);

        Organization ChangeOrganizationType(Organization organization, OrganizationType newOrganizationType);

        void DeleteOrganization(Guid id);

        IEnumerable<Organization> GetOrganizations(string search);

        IEnumerable<Organization> GetOrganizations(string search, OrganizationType organizationType);

        IList<Organization> FindAllRootOrganizations();

        IQueryable<Organization> FindAllOrganizations();

        IQueryable<Organization> FindAllEnableOrganizations();

        IQueryOver<Organization, Organization> FindAllQueryOverOrganizations();

        IQueryOver<Organization, Organization> FindAllQueryOrganizations();

        IQueryOver<Organization, Organization> FindAllQueryOrganizations(bool IsReadUncommit = false);

        IList<Organization> FindOrganizationByName(string search);

        IList<Organization> CalculateAllParentsOrganizations(Organization organization);

        IList<Organization> FindPossibleParentOrganizations(Organization organization);

        IList<Organization> FindOrganizationsByParent(Organization parentOrganization);

        IList<Organization> FindOrganizationsByCodeExceptActual(string code, Guid id);

        bool IsOrganizationCodeEditable();

        string GenerateOrganizationCode();

        string GenerateOrganizationCode(Organization parent);

        string GenerateOrganizationCode(OrganizationType organizationType);

        string GenerateOrganizationCode(Organization parent, OrganizationType organizationType, bool commit = true);

        bool ExistOrganization(string code);

        bool ExistOrganization(Guid id);


        // USERGROUPS
        UserGroup GetUserGroup(Guid id);

        UserGroup GetUserGroup(string code);

        UserGroup SaveUserGroup(UserGroup userGroup);

        UserGroup UpdateUserGroup(UserGroup userGroup);

        void DeleteUserGroup(UserGroup userGroup);

        void DeleteUserGroup(Guid id);

        IList<UserGroup> FindAllUserGroups();

        IList<UserGroup> FindUserGroupByName(string search);


        // ORGANIZATIONGROUPS
        OrganizationGroup GetOrganizationGroup(Guid id);

        OrganizationGroup GetOrganizationGroup(string code);

        OrganizationGroup SaveOrganizationGroup(OrganizationGroup organizationGroup);

        OrganizationGroup UpdateOrganizationGroup(OrganizationGroup organizationGroup);

        void DeleteOrganizationGroup(OrganizationGroup organizationGroup);

        void DeleteOrganizationGroup(Guid id);

        IList<OrganizationGroup> FindAllOrganizationGroups();

        IList<OrganizationGroup> FindOrganizationGroupByName(string search);

        // ORGANIZATIONTYPES
        OrganizationType GetOrganizationType(Guid id);

        OrganizationType GetOrganizationType(string code);

        OrganizationType SaveOrganizationType(OrganizationType organizationType);

        OrganizationType UpdateOrganizationType(OrganizationType organizationType);

        OrganizationType SetDefaultOrganizationType();

        void DeleteOrganizationType(OrganizationType organizationType);

        void DeleteOrganizationType(Guid id);

        IQueryable<OrganizationType> FindAllOrganizationTypes();

        IQueryable<OrganizationType> FindAllRootOrganizationTypes();

        IList<OrganizationType> FindOrganizationTypesByName(string search);

        IList<OrganizationType> FindAllOrganizationTypesWithoutChildren(OrganizationType currentType);

        IList<OrganizationType> FindOrganizationTypesByCode(string code);

        IList<OrganizationType> FindOrganizationTypesByCodeExpectActual(string code, Guid id);

        // PERMISSIONS
        void DeletePermission(Permission permission);

        IList<Permission> FindAllPermissions();

        /// <summary>
        /// Envia un mensaje a un destinatario notificando sus credenciales de ingreso
        /// </summary>
        /// <returns></returns>
        bool NotifyForUser(User user, string password, string body);

        /// <summary>
        /// Envia mensajes a usuarios con la fecha de caducidad de contraseña inferior a la actual. 
        /// Notificando sus credenciales y obligandole a cambiar enseguida su contraseña
        /// </summary>
        /// <returns></returns>
        bool NotifyForUserWithPassExpired(User user);
    }
}