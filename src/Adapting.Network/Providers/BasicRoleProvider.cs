namespace Adapting.Network.Providers
{
    using System.Collections.Generic;
    using System.Web.Security;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;

    public class BasicRoleProvider : RoleProvider
    {
        private IUserService userService;

        public override string ApplicationName
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

        internal IUserService UserService
        {
            private get
            {
                if (this.userService == null)
                {
                    this.userService = ServiceLocator.Current.GetInstance<IUserService>();
                }

                return this.userService;
            }

            // Para establecerlo desde fuera en los tests unitarios
            set
            {
                this.userService = value;
            }
        }

        public override string[] GetRolesForUser(string username)
        {
            var user = this.UserService.GetUser(username);

            // TODO :: Calcular correctamente los roles del usuario
            var roles = new List<string>();            

            if (user != null)
            {            
                foreach (Role r in user.Roles)
                {
                    roles.Add(r.Name);
                }
            }

            roles.Add(Role.All); // Rol "Todos" para asignar permisos globales

            return roles.ToArray();
        }

        public override bool IsUserInRole(string username, string roleName)
        {
            var user = this.UserService.GetUser(username);

            foreach (Role r in user.Roles)
            {
                if (r.Name.Equals(roleName))
                {
                    return true;
                }
            }

            return false;
        }

        public override void CreateRole(string roleName)
        {
            throw new System.NotImplementedException();
        }

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            throw new System.NotImplementedException();
        }

        public override bool RoleExists(string roleName)
        {
            throw new System.NotImplementedException();
        }

        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            throw new System.NotImplementedException();
        }

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            throw new System.NotImplementedException();
        }

        public override string[] GetUsersInRole(string roleName)
        {
            throw new System.NotImplementedException();
        }

        public override string[] GetAllRoles()
        {
            throw new System.NotImplementedException();
        }

        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            throw new System.NotImplementedException();
        }
    }
}