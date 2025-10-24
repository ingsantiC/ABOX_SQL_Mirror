// <copyright file="EventLog.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-11-12</date>
// <summary>Event log entry.</summary>

namespace Adapting.Core.Application
{
    using System;
    using Common;
    using Common.NH;

    /// <summary>
    /// Represents an entry of the event log.
    /// </summary>
    public class EventLog : PersistentObject
    {
        /// <summary>
        /// Gets or sets the user name that performs the action.
        /// Cuando no hay un usuario disponible por algún motivo, se puede poner algo en este campo.
        /// </summary>
        /// <value>The user that performs the action.</value>
        public virtual string UserName { get; set; }

        /// <summary>
        /// Gets or sets the user that performs the action.
        /// </summary>
        /// <value>The user that performs the action.</value>

        /// <summary>
        /// Gets or sets the action referece.
        /// </summary>
        /// <value>The action reference.</value>
        public virtual EventAction Action { get; set; }

        /// <summary>
        /// Gets or sets the date of the event.
        /// </summary>
        /// <value>The date of the event.</value>
        public virtual DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the target type name of the event.
        /// </summary>
        /// <value>The target type name.</value>
        public virtual string Target { get; set; }

        /// <summary>
        /// Gets or sets the name of the target.
        /// </summary>
        /// <value>The name of the target.</value>
        public virtual string TargetName { get; set; }

        /// <summary>
        /// Gets or sets the tatget id.
        /// </summary>
        /// <value>The tatget id.</value>
        public virtual Guid TargetId { get; set; }

        /// <summary>
        /// Gets or sets the module name
        /// </summary>
        public virtual string Module { get; set; }

        /// <summary>
        /// Gets or sets the Ip Client Address
        /// </summary>
        public virtual string Ip { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>The description.</value>
        public virtual string Description { get; set; }

        /// <summary>
        /// Gets or sets the parameters. See <see cref="XmlData" />.
        /// </summary>
        /// <value>The parameters.</value>
        public virtual XmlData Parameters { get; set; }

        /// <summary>
        /// Obtiene el nombre del tipo de entidad que se ha registrado en el log (Usuario, Role, Tipo documental, etc.)
        /// </summary>
        /// <returns></returns>
        public virtual string GetEntityType()
        {
            return string.Empty;
        }
    }

}