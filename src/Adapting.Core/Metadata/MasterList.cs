// <copyright file="ListElement.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2009-02-03</date>
// <summary>Represents master list</summary>

namespace Adapting.Core.Metadata
{
    using System;
    using System.Collections.Generic;
    using Common;
    using Common.Attributes;
    using Common.Interfaces;

    /// <summary>
    /// Lista maestra.
    /// </summary>
    [RegistryEntityAttribute(IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    public class MasterList : PersistentObjectWithTypedId<Guid>, IEntity<Guid>, IProtected
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MasterList"/> class.
        /// </summary>
        public MasterList()
        {
            this.ListElements = new List<MasterListElement>();
        }

        public virtual DateTime DateCreated { get; set; }        

        public virtual DateTime DateModified { get; set; }
        
        public virtual string Name { get; set; }

        public virtual string Code { get; set; }

        /// <summary>
        /// Indica si la lista es protegida, por lo que únicamente podrá se editada por el superusuario/partner
        /// </summary>
        public virtual bool IsProtected { get; set; }

        /// <summary>
        /// Gets the master list elements
        /// </summary>
        public virtual IList<MasterListElement> ListElements { get; set; }
    }
}