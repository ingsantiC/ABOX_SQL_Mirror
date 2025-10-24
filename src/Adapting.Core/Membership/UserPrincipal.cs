// <copyright file="UserPrincipal.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2009-04-22</date>
// <summary>UserPrincipal que implementa IPrincipal con un User</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Security.Principal;

    /// <summary>
    /// Implementa un <see cref="IPrincipal"/> que contiene un <see cref="UserIdentity" />.
    /// </summary>
    public class UserPrincipal : IPrincipal
    {
        private readonly User user;
        private readonly UserIdentity identity;

        private readonly List<string> roles;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserPrincipal"/> class.
        /// </summary>
        /// <param name="user">The user to contain.</param>
        public UserPrincipal(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            this.user = user;
            this.identity = new UserIdentity(user);

            // Inicializa la colección de códigos de rol del usuario
            // OJO! No actualizará si cambian los roles y el usuario está en la aplicación
            this.roles = new List<string>();

            roles.Add(Role.All);
            roles.Add(Role.Registered);

            foreach (var role in user.Roles)
            {
                roles.Add(role.Code);
            }

            foreach (var organization in user.Organizations)
            {
                foreach (var role in organization.Roles)
                {
                    roles.Add(role.Code);
                }
            }
        }

        /// <summary>
        /// Gets the identity of the current principal.
        /// </summary>
        /// <value></value>
        /// <returns>
        /// The <see cref="T:System.Security.Principal.IIdentity"/> object associated with the current principal.
        /// </returns>
        public IIdentity Identity
        {
            get { return this.identity; }
        }

        /// <summary>
        /// Determines whether the current principal belongs to the specified role.
        /// </summary>
        /// <param name="role">The name of the role for which to check membership.</param>
        /// <returns>
        /// true if the current principal is a member of the specified role; otherwise, false.
        /// </returns>
        public bool IsInRole(string role)
        {
            return this.roles.Any(r => r.Equals(role, StringComparison.OrdinalIgnoreCase));
        }

        public ReadOnlyCollection<string> Roles
        {
            get { return roles.AsReadOnly(); }
        }
    }
}