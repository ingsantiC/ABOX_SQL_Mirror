namespace Adapting.Core.Contents
{
    using Common.Culture;
    using Common.Validation;
    using NHibernate.Type;

    /// <summary>
    /// En una extensión de <see cref="File">File</see>/>. Representa un fichero descargable.
    /// </summary>
    public class DownloadFile : File
    {
        private CultureString title;

        /// <summary>
        /// Título
        /// </summary>
        [NotEmptyCultureString]
        public virtual CultureString Title
        {
            get { return title; }
            set
            {
                this.title = value;

                //Cortamos el título si es mayor de 255, como medida de protección, y la insercción en StaticContent no falle.
                this.Name = this.title.ToString().Length > 255 ? this.title.ToString().Substring(0, 255) : this.title.ToString();
            }
        }

        /// <summary>
        /// Texto alternativo
        /// </summary>
        public virtual CultureString Alt { get; set; }

        /// <summary>
        /// Categoria del descargable
        /// </summary>
        public virtual StaticContentCategory Category
        {
            get { return Parent as StaticContentCategory; }
            set { Parent = value; }
        }

        /// <summary>
        /// Tipo de fichero descargable (imagen/fichero)
        /// </summary>
        public virtual DownloadsType FileType { get; set; }       
    }

    public enum DownloadsType
    {
        File,
        Image,
        Flash
    }

    public class DownloadFileType : EnumStringType<DownloadsType>
    {
    }
}
