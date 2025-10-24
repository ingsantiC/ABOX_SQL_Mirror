// <copyright file="File.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-10-27</date>
// <summary>File content.</summary>



namespace Adapting.Core.Contents
{
    using System;
    using System.Globalization;
    using System.Net.Mime;
    using System.Runtime.Serialization;
	using System.Collections.Generic;
	using Membership;
    using Common.Attributes;
    using Common.Interfaces;

    /// <summary>
    /// Represents a content of type file.
    /// </summary>
    [RegistryEntity(IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "FileContent", Namespace = "Adapting.Core.Contents")]
    public class File : StaticContent, ICloneable, IAuditable
    {

        public File()
        {
            DownloadedUsers = new List<User>();
        }

        /// <summary>
        /// Indica si un anexo fue "eliminado"
        /// </summary>
        public virtual bool IsAnnexRemoved { get; set; } //Esto puede ser provisional mientras se encuentra una mejor solucion

        /// <summary>
        /// Gets the reference to the content.
        /// </summary>
        /// <value>The reference.</value>
        public override string Reference
        {
            get
            {
                return this.Name.ToLower(CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// Gets or sets a description of the file
        /// </summary>
        [DataMember]
        public virtual string Description { get; set; }

        /// <summary>
        /// Gets or sets the size in bytes.
        /// </summary>
        /// <value>The size in bytes.</value>
        [DataMember]
        public virtual long Size { get; set; }

        /// <summary>
        /// Gets or sets the path of the file.
        /// </summary>
        /// <value>The path of the file.</value>
        public virtual string Path { get; set; }

        /// <summary>
        /// Gets or sets the MIME type of the file. Should be in <see cref="MediaTypeNames"/>.
        /// </summary>
        /// <value>The MIME type of the file.</value>
        [DataMember]
        public virtual string MimeType { get; set; }

        /// <summary>
        /// Gets or sets the HASH of the file.
        /// </summary>
        /// <value>The HASH of the file.</value>
        public virtual string Hash { get; set; }

        /// <summary>
        /// Gets or sets the number of pages
        /// </summary>
        public virtual int? NumberOfPages { get; set; }

        /// <summary>
        /// Gets or sets the number of Position
        /// </summary>
        public virtual int Position { get; set; }

        /// <summary>
        /// Obtener el autor del fichero. Se implementa para anexos segundarios.
        /// </summary>
        /// <value>Nombre del autor.</value>
        public virtual string AuthorName { get; set; }

        /// <summary>
        /// Gets or sets the name of the repository to which this file is associated.
        /// </summary>
        /// <value>The repository name.</value>
        [DataMember]
        public virtual string RepositoryName { get; set; }

        /// <summary>
        /// Crea una copia del objeto File con los campos de interés, pero devolviendo siempre una nueva copia (Deep Copy)
        /// </summary>
        /// <returns>
        /// A new object that is a copy of this instance.
        /// </returns>
        public virtual object Clone()
        {
            return new File
                       {
                           Description = this.Description,
                           Size = this.Size,
                           Path = this.Path,
                           MimeType = this.MimeType,
                           Name = this.Name,
                           RepositoryName = this.RepositoryName,
                           Hash = Hash
                       };
        }

        public override bool HasCachedAcl
        {
            get
            {
                return false;
            }
        }

        public override string ToString()
        {
            return this.Name;
        }

        /// <summary>
        /// Esta función se utilizará para validar que el fichero no ha sido modificado (record)
        /// </summary>
        /// <returns></returns>
        public virtual bool IsValidChecksum()
        {
            return true;
        }

        /// <summary>
        /// Users who downloaded this file
        /// </summary>
        /// <returns></returns>
        public virtual IList<User> DownloadedUsers { get; set; }
        public virtual string Reason { get; set; }
    }
}