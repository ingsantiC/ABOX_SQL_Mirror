// <copyright file="AccessLog.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-12-12</date>
// <summary>AccessLog</summary>

namespace Adapting.Core.Application
{
    using System;
    using Adapting.Common;
    using Adapting.Common.NH;
    using Membership;

    /// <summary>
    /// Represents an entry of the access log.
    /// </summary>
    public class AccessLog : PersistentObject
    {
        /// <summary>
        /// Gets or sets the user trying to log in.
        /// </summary>
        /// <value>The name of the user.</value>
        public virtual User User { get; set; }

        /// <summary>
        /// Gets or sets the action to perform.
        /// </summary>
        /// <value>The action.</value>
        public virtual AccessAction Action { get; set; }

        /// <summary>
        /// Gets or sets the date of the attempt.
        /// </summary>
        /// <value>The date of the attempt.</value>
        public virtual DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the IP of the machine triyng to log on.
        /// </summary>
        /// <value>The IP of the remote machine.</value>
        public virtual string IP { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the attempd succeeded or not.
        /// </summary>
        /// <value>
        /// <c>true</c> if succeeded; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IsSuccess { get; set; }

        /// <summary>
        /// Gets or sets the reason if the log on attempt is denied.
        /// </summary>
        /// <value>The reason.</value>
        public virtual string Reason { get; set; }
    }
}