using Adapting.Common.Attributes;

namespace Adapting.Document.Domain
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Core.Metadata;

    [RegistryEntity(IsSearchable = false, IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "CaseFolderType", Namespace = "Adapting.Document.Domain")]
    public class CaseFolderType : EntityTypeBase
    {
        /// <summary>
        /// Código con el que se identifica el tipo de expediente raíz, del que heredan todos
        /// </summary>
        public static string RootCode = "RootCaseFolderType";

        /// <summary>
        /// Imagen por defecto para representar gráficamente al tipo
        /// </summary>
        public static string DefaultCaseFolderTypeImageId = "D817340A-AF9D-40F2-A72A-14C20B95507E";

        /// <summary>
        /// Ruta de la imagen pequeña rellena por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultSmallFilledFolderImageSource = "~/Content/Images/casefolder_small.png";

        /// <summary>
        /// Ruta de la imagen grande rellena por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultLargeFilledFolderImageSource = "~/Content/Images/casefolder.png";

        /// <summary>
        /// Ruta de la imagen pequeña vacia por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultSmallEmptyFolderImageSource = "~/Content/Images/emptycasefolder_small.png";

        /// <summary>
        /// Ruta de la imagen grande vacia por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultLargeEmptyFolderImageSource = "~/Content/Images/emptycasefolder.png";

        /// <summary>
        /// Identificador de la imagen pequeña rellena
        /// </summary>
        public static string SmallFilledCaseFolderImage = "smallFilledCaseFolderImage";

        /// <summary>
        /// Identificador de la imagen grande rellena
        /// </summary>
        public static string LargeFilledCaseFolderImage = "largeFilledCaseFolderImage";

        /// <summary>
        /// Identificador de la imagen pequeña vacia
        /// </summary>
        public static string SmallEmptyCaseFolderImage = "smallEmptyCaseFolderImage";

        /// <summary>
        /// Identificador de la imagen grande vacia
        /// </summary>
        public static string LargeEmptyCaseFolderImage = "largeEmptyCaseFolderImage";

        public virtual IList<CaseFolderElement> CaseFolderElements { get; set; }

        /// <summary>
        /// Obtiene o establece la carpeta por defecto asociada al tipo
        /// </summary>
        public virtual Folder DefaultFolder { get; set; }

        /// <summary>
        /// Indica si la serie es de tipo almacenamiento
        /// </summary>
        public virtual bool IsStorageType { get; set; }

        /// <summary>
        /// Indica si los Holders se van a ubicar antes de los docummentos (No se cumple para tipos de almacenamiento)
        /// </summary>
        public virtual bool AreHoldersBeforeDocuments { get; set; }

        public CaseFolderType()
        {
            this.Entity = "CaseFolder";

            Schemas = new List<Core.Metadata.Schema>();
            CaseFolderElements = new List<CaseFolderElement>();
            Children = new List<EntityTypeBase>();
        }

        public virtual void AddCaseFolderElement(CaseFolderElement caseFolderElement)
        {
            this.CaseFolderElements.Add(caseFolderElement);
            caseFolderElement.CaseFolderType = this;
        }        

        public virtual int CountCaseFolderElements()
        {
            var count = 0;
            if (CaseFolderElements != null)
            {
                foreach (var caseFolderElement in CaseFolderElements)
                {
                    count += caseFolderElement.Cardinality;
                }
            }
            return count;
        }              
    }
}
