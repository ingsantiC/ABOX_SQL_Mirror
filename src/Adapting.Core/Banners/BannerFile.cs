namespace Adapting.Core.Banners
{
    using System;
    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Validation;
    using Contents;

    /// <summary>
    /// Representa cada uno de elementos que se van a mostrar en el banner.
    /// </summary>
    public class BannerFile : PersistentObjectWithTypedId<Guid>, IEntity<Guid>
    {
        private string name;

        /// <summary>
        /// Titulo del elemento
        /// </summary>
        [NotEmptyCultureString]
        public virtual CultureString Title { get; set; }

        /// <summary>
        /// Descripción del elemento
        /// </summary>
        public virtual CultureString Description { get; set; }

        /// <summary>
        /// Fichero relacionado al elemento
        /// </summary>
        public virtual DownloadFile DownloadFile { get; set; }

        /// <summary>
        /// Url relacionada al elemento.
        /// </summary>
        public virtual string Link { get; set; }

        /// <summary>
        /// Banner al que pertenece el elemento
        /// </summary>
        public virtual Banner Banner { get; set; }

        /// <summary>
        /// Establece si al hacer click sobre el banner se abre una ventana nueva.
        /// </summary>
        public virtual bool NewWindow { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was created. Should not be modified within the 
        /// life of the entity.
        /// </summary>
        /// <value>The date created.</value>
        public virtual DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was modified. Should be update every time a change is
        /// performed to the entity.
        /// </summary>
        /// <value>The date modified.</value>
        public virtual DateTime DateModified
        {
            get;
            set;
        }

        /// <summary>
        /// Gets a representative name of the entity.
        /// </summary>
        /// <value>The name of the entity</value>
        public virtual string Name
        {
            get
            {
                return this.Title.ToString().Length > 255
                           ? this.Title.ToString().Substring(0, 255)
                           : this.Title.ToString();
            }
            set { this.name = value; }
        }
    }
}
