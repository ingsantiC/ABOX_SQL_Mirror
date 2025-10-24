// <copyright file="UserIdentity.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2009-04-22</date>
// <summary>UserIdentity que implementa IIdentity con un User</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Security.Principal;

    /// <summary>
    /// Implementa un <see cref="IIdentity" /> que contiene un <see cref="User" />.
    /// </summary>
    public class UserIdentity : IIdentity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserIdentity"/> class.
        /// </summary>
        /// <param name="user">The user to pass to the <see cref="UserIdentity" />.</param>
        public UserIdentity(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            this.Id = user.Id;
            this.Name = user.UserName;
            this.DefaultLanguage = user.DefaultLanguage;
            this.Photo = user.Photo;
        }

        public Guid Id
        {
            get; private set;
        }

        /// <summary>
        /// Gets the name of the current user.
        /// </summary>
        /// <value></value>
        /// <returns>
        /// The name of the user on whose behalf the code is running.
        /// </returns>
        public string Name
        {
            get; private set;
        }

        public string DefaultLanguage
        {
            get; private set;
        }

        public Guid? Photo
        {
            get; private set;
        }

        /// <summary>
        /// Gets the type of authentication used.
        /// </summary>
        /// <value></value>
        /// <returns>
        /// The type of authentication used to identify the user.
        /// </returns>
        public string AuthenticationType
        {
            get { return "Forms"; }
        }

        /// <summary>
        /// Gets a value that indicates whether the user has been authenticated.
        /// </summary>
        /// <value></value>
        /// <returns>true if the user was authenticated; otherwise, false.
        /// </returns>
        public bool IsAuthenticated
        {
            get { return true; }
        }
    }
}