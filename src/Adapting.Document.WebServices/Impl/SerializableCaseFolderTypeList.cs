namespace Adapting.Document.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Adapting.Core.Metadata;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using System.Linq;

    /// <summary>
    /// Representa la estructura en xml de un listado de tipos de expediente
    /// </summary>
    [Serializable]
    [XmlRoot("dsDocument")]
    public class SerializableCaseFolderTypeList : ISerializableTypeList
    {
        /// <summary>
        /// Tipos de expediente
        /// </summary>
        [XmlElement("CaseFolders")]
        public List<SerializableCaseFolderType> CaseFolderTypes { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeList"></param>
        /// <returns></returns>
        public static SerializableCaseFolderTypeList BuildFromTypeList(IEnumerable<CaseFolderType> typeList)
        {
            var list = new SerializableCaseFolderTypeList
                           {
                               CaseFolderTypes = new List<SerializableCaseFolderType>()
                           };

            foreach (var caseFolderType in typeList)
            {
                list.CaseFolderTypes.Add(SerializableCaseFolderType.BuildFromType(caseFolderType));
            }

            return list;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class SerializableCaseFolderType
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("code")]
        public string Code { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// Identificador del tipo CaseFolder padre
        /// </summary>
        [XmlElement("parentId")]
        public string ParentId { get; set; }

        /// <summary>
        /// Código del tipo CaseFolderal padre
        /// </summary>
        [XmlElement("parentCode")]
        public string ParentCode { get; set; }

        /// <summary>
        /// Código de la carpeta por defecto del tipo
        /// </summary>
        [XmlElement("defaultFolder")]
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
        /// <param name="CaseFolderType"></param>
        /// <returns></returns>
        public static SerializableCaseFolderType BuildFromType(CaseFolderType caseFolderType)
        {
            var allcodeMetadata = new List<string>();
            var compulsoryCodeMetadata = new List<string>();

            var CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var listSchema = CustomFieldService.FindAllSchemas(caseFolderType);

            foreach (var schema in listSchema)
            {
                var fiedls = schema.Fields;

                foreach (var field in fiedls)
                {
                    if (field.Compulsory)
                    {
                        compulsoryCodeMetadata.Add(field.Code);
                    }

                    allcodeMetadata.Add(field.Code);
                }
            }

            return new SerializableCaseFolderType
                       {
                           Id = caseFolderType.Id.ToString(),
                           Code = caseFolderType.Code,
                           Name = caseFolderType.Name.ToString(),
                           ParentId = caseFolderType.Parent == null ? string.Empty : caseFolderType.Parent.Id.ToString(),
                           ParentCode = caseFolderType.Parent == null ? string.Empty : caseFolderType.Parent.Code,
                           DefaultFolderCode = caseFolderType.DefaultFolder != null ? caseFolderType.DefaultFolder.Code : string.Empty,
                           CompulsoryCodMetadata = String.Join(",", compulsoryCodeMetadata),
                           CodMetadata = String.Join(",", allcodeMetadata)
            };
        }
    }
}
