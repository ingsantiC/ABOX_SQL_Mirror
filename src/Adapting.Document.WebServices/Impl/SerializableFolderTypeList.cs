namespace Adapting.Document.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Domain;
    using System.Linq;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Core.Metadata;

    /// <summary>
    /// Representa la estructura en xml de un listado de tipos de carpeta
    /// </summary>
    [Serializable]
    [XmlRoot("dsDocument")]
    public class SerializableFolderTypeList : ISerializableTypeList
    {
        /// <summary>
        /// Listado de tipos de carpetas
        /// </summary>
        [XmlElement("FolderTypes")]
        public List<SerializableFolderType> FolderTypes { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeList"></param>
        /// <returns></returns>
        public static SerializableFolderTypeList BuildFromTypeList(IEnumerable<FolderType> typeList)
        {
            var list = new SerializableFolderTypeList
                           {
                               FolderTypes = new List<SerializableFolderType>()
                           };

            foreach (var folderType in typeList)
            {
                list.FolderTypes.Add(SerializableFolderType.BuildFromType(folderType));
            }

            return list;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class SerializableFolderType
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
        /// Codigos de metadatos Obligatorios
        /// </summary>
        [XmlElement("codMetadatosObl")]
        public string CompulsoryCodMetadata { get; set; }

        /// <summary>
        /// Codigos de metadatos
        /// </summary>
        [XmlElement("codMetadatos")]
        public string CodMetadata { get; set; }



        public static SerializableFolderType BuildFromType(FolderType folderType)
        {
            var allcodeMetadata = new List<string>();
            var compulsoryCodeMetadata = new List<string>();

            var CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var listSchema = CustomFieldService.FindAllSchemas(folderType);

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

            return new SerializableFolderType
                       {
                           Id = folderType.Id.ToString(),
                           Code = folderType.Code,
                           Name = folderType.Name.ToString(),
                           CompulsoryCodMetadata = String.Join(",", compulsoryCodeMetadata),
                           CodMetadata = String.Join(",", allcodeMetadata)
                       };
        }
    }
}
