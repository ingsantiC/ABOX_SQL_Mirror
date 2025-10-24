namespace Adapting.Document.Domain
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Adapting.Common.Interfaces;
    using Adapting.Core.Metadata;

    [DataContract(Name = "FolderType", Namespace = "Adapting.Document.Domain")]
    public class FolderType : EntityTypeBase
    {
        /// <summary>
        /// Código con el que se identifica el tipo de carpata raíz, del que heredan todos
        /// </summary>
        public static string RootCode = "RootFolderType";

        /// <summary>
        /// Ruta de la imagen pequeña rellena por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultSmallFilledFolderImageSource = "~/Content/Images/folder_small.png";

        /// <summary>
        /// Ruta de la imagen grande rellena por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultLargeFilledFolderImageSource = "~/Content/Images/folder.png";

        /// <summary>
        /// Ruta de la imagen pequeña vacia por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultSmallEmptyFolderImageSource = "~/Content/Images/emptyfolder_small.png";

        /// <summary>
        /// Ruta de la imagen grande vacia por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultLargeEmptyFolderImageSource = "~/Content/Images/emptyfolder.png";

        /// <summary>
        /// Identificador de la imagen pequeña rellena
        /// </summary>
        public static string SmallFilledFolderImage = "smallFilledFolderImage";

        /// <summary>
        /// Identificador de la imagen grande rellena
        /// </summary>
        public static string LargeFilledFolderImage = "largeFilledFolderImage";

        /// <summary>
        /// Identificador de la imagen pequeña vacia
        /// </summary>
        public static string SmallEmptyFolderImage = "smallEmptyFolderImage";

        /// <summary>
        /// Identificador de la imagen grande vacia
        /// </summary>
        public static string LargeEmptyFolderImage = "largeEmptyFolderImage";

        /// <summary>
        /// Indica si el tipo tiene automatismo de subcarpetas para documentos.
        /// </summary>
        public virtual bool FolderAutomatismDocuments { get; set; }

        /// <summary>
        /// Indica si el tipo tiene automatismo de subcarpetas para expedientes.
        /// </summary>
        public virtual bool FolderAutomatismCasefolders { get; set; }

        public FolderType()
        {
            this.Entity = "Folder";

            Schemas = new List<Schema>();
            Children = new List<EntityTypeBase>();
        }       
    }
}
