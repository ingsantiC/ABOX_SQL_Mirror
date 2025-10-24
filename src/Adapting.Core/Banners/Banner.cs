namespace Adapting.Core.Banners
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Validation;
    using NHibernate.Validator.Constraints;

    public class Banner : PersistentObjectWithTypedId<Guid>, IEntity<Guid>
    {
        private string name;

        /// <summary>
        /// Título
        /// </summary>
        [NotEmptyCultureString]
        public virtual CultureString Title { get; set; }


        [NotNullNotEmpty]
        [Length(70)]
        public virtual string Code { get; set; }


        public virtual IList<BannerFile> Files { get; set; }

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
        public virtual DateTime DateModified { get; set; }

        /// <summary>
        /// Gets or sets the name of the form.
        /// </summary>
        /// <value>The name of the form.</value>
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(100)]
        public virtual string Name { get { return this.Title.ToString(Thread.CurrentThread.CurrentCulture.Name); } set { this.name = value; } }

        public virtual void AddFile(BannerFile bannerFile)
        {
            if (this.Files == null)
            {
                this.Files = new List<BannerFile>();
            }

            if (!this.Files.Contains(bannerFile))
            {
                this.Files.Add(bannerFile);
            }
        }
    }
}
