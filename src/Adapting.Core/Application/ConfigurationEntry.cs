// <copyright file="ConfigurationEntry.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-11-12</date>
// <summary>Configuration entry.</summary>

namespace Adapting.Core.Application
{
    using System;
    using System.Collections.Generic;
    using Adapting.Common;
    using Adapting.Core.Membership;
    using Microsoft.Practices.ServiceLocation;

    /// <summary>
    /// Represents an entry of the configuration.
    /// </summary>
    public class ConfigurationEntry : PersistentObjectWithTypedId<Guid>
    {
        /// <summary>
        /// Obtiene o establece la sección a la que pertenece la entrada de configuración
        /// </summary>
        public virtual string Section { get; set; }

        /// <summary>
        /// Obtiene o establece la palabra clave para identificar la opción de configuración
        /// </summary>
        public virtual string Keyword { get; set; }

        /// <summary>
        /// Obtiene o establece el valor de la opción de configuración
        /// </summary>
        public virtual string Value { get; set; }

        /// <summary>
        /// Obtiene o establece el formato del campo (string, boolean, etc.)
        /// </summary>
        public virtual string Format { get; set; }

        /// <summary>
        /// Indica si la entrada es visible por usuarios del rol ADM
        /// </summary>
        public virtual bool Admin { get; set; }

        /// <summary>
        /// Indica si la entrada es visible por usuario del rol PART
        /// </summary>
        public virtual bool Partner { get; set; }

        public override int GetHashCode()
        {
            return this.Section.GetHashCode() + this.Keyword.GetHashCode();
        }
        public virtual IUserService UserService
        {
            get { return ServiceLocator.Current.GetInstance<IUserService>(); }
        }
        public override bool Equals(object obj)
        {
            ConfigurationEntry other = obj as ConfigurationEntry;
            if (other == null)
            {
                return false;
            }

            if (this.Section == other.Section && this.Keyword == other.Keyword)
            {
                return true;
            }
            return false;
        }

        public virtual bool GetValueAsBool()
        {
            if (this.Value == "1" || this.Value == "true" || this.Value == "True")
            {
                return true;
            }
            return false;
        }

        public virtual int GetValueAsInt()
        {
            if (int.TryParse(this.Value, out  int parseValue))
            {
                return parseValue;
            }
            return 0;
        }
      
        public virtual List<Role> GetValueAsRoleLinkComment()
        {
            List<Role> Roles = new List<Role>();
            if (!string.IsNullOrEmpty(this.Value))
            {
                string[] parseValue = this.Value.Trim(',').Split(',');
                if (parseValue.Length > 0)
                {
                    foreach (var role in parseValue)
                    {
                        Role rol = UserService.GetRole(role);
                        if (rol != null) Roles.Add(rol);
                    }
                }
            }
            return Roles;
        }
        public virtual string GetValueAsString()
        {
            return this.Value;
        }

        public virtual DateTime GetValueAsDateTime()
        {
            if (DateTime.TryParse(this.Value, out DateTime parseValue))
            {
                return parseValue;
            }
            return DateTime.MinValue;
        }
    }
}