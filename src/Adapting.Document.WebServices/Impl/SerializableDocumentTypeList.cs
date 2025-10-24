namespace Adapting.Document.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Domain;
    using System.Linq;
    using Adapting.Core.Metadata;
    using Microsoft.Practices.ServiceLocation;

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [XmlRoot("dsDocument")]
    public class SerializableDocumentTypeList : ISerializableTypeList
    {

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("TiposDocumentales")]
        public List<SerializableDocumentType> DocumentTypes { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeList"></param>
        /// <returns></returns>
        public static SerializableDocumentTypeList BuildFromTypeList(IEnumerable<DocumentType> typeList)
        {
            var list = new SerializableDocumentTypeList
                           {
                               DocumentTypes = new List<SerializableDocumentType>()
                           };

            foreach (var documentType in typeList)
            {
                list.DocumentTypes.Add(SerializableDocumentType.BuildFromType(documentType));
            }

            return list;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class SerializableDocumentType
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("idTipo")]
        public string Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("codigoTipo")]
        public string Code { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("nombre")]
        public string Name { get; set; }

        /// <summary>
        /// Identificador del tipo documental padre
        /// </summary>
        [XmlElement("idPadre")]
        public string ParentId { get; set; }

        /// <summary>
        /// Código del tipo documental padre
        /// </summary>
        [XmlElement("codigoPadre")]
        public string ParentCode { get; set; }

        /// <summary>
        /// Código de la carpeta por defecto del tipo
        /// </summary>
        [XmlElement("carpetaPorDefecto")]
        public string DefaultFolderCode { get; set; }

        /// <summary>
        /// Codigos de metadatos Obligatorios
        /// </summary>
        [XmlElement("codMetadatosObl")]
        public string CompulsoryCodMetadata { get; set; }

        /// <summary>
        /// Codigos de metadatos
        /// </summary>
        [XmlElement("codMetadatos")]
        public string CodMetadata { get; set; }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="documentType"></param>
        /// <returns></returns>
        public static SerializableDocumentType BuildFromType(DocumentType documentType)
        {
            var allcodeMetadata = new List<string>();
            var compulsoryCodeMetadata = new List<string>();
            
            var CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var listSchema = CustomFieldService.FindAllSchemas(documentType);

            foreach (var schema in listSchema)
            {
                var fiedls = schema.Fields;

                foreach(var field in fiedls)
                {
                    if (field.Compulsory)
                    {
                        compulsoryCodeMetadata.Add(field.Code);
                    }

                    allcodeMetadata.Add(field.Code);
                }
            }
            

            return new SerializableDocumentType
                       {
                           Id = documentType.Id.ToString(),
                           Code = documentType.Code,
                           Name = documentType.Name.ToString(),
                           ParentId = documentType.Parent == null ? string.Empty : documentType.Parent.Id.ToString(),
                           ParentCode = documentType.Parent == null ? string.Empty : documentType.Parent.Code,
                           DefaultFolderCode = documentType.DefaultFolder != null ? documentType.DefaultFolder.Code : string.Empty,
                           CompulsoryCodMetadata = String.Join(",",compulsoryCodeMetadata),
                           CodMetadata = String.Join(",", allcodeMetadata)
                       };
        }
    }
}
