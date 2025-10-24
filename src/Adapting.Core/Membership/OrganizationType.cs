// <copyright file="OrganizationType.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-08-08</date>
// <summary>Organization Type</summary>

namespace Adapting.Core.Membership
{
    using System.Collections.Generic;
    using Metadata;

    /// <summary>
    /// Repressenta un tipo de organización
    /// </summary>
    public class OrganizationType : EntityTypeBase
    {
        /// <summary>
        /// Código con el que se identifica el tipo de organización raíz, del que heredan todos
        /// </summary>
        public static string RootCode = "RootOrganizationType";        

        /// <summary>
        /// Inicializa una instancia de OrganizationType
        /// </summary>
        public OrganizationType()
        {
            Entity = "Organization";
            
            this.Schemas = new List<Schema>();
            this.Organizations = new List<Organization>();
            this.Children = new List<EntityTypeBase>();
        }

        /// <summary>
        /// Gets the organizations for this type.
        /// </summary>
        /// <value>The organizations.</value>
        public virtual IList<Organization> Organizations { get; set; }                
    }
}