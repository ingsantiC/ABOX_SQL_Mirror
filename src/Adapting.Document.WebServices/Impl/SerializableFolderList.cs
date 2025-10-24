namespace Adapting.Document.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Domain;

    /// <summary>
    /// Representa la serialización de las carpetas
    /// </summary>
    [Serializable]
    [XmlRoot("dsDocument")]
    public class SerializableFolderList
    {
        /// <summary>
        /// Listado de carpetas
        /// </summary>
        [XmlElement("Carpetas")]
        public List<SerializableFolder> Folders { get; set; }

        /// <summary>
        /// Construye el listado a partir de un enumerable
        /// </summary>
        /// <param name="folders"></param>
        /// <returns></returns>
        public static SerializableFolderList BuildFromFolderList(IEnumerable<Folder> folders)
        {
            var list = new SerializableFolderList
            {
                Folders = new List<SerializableFolder>()
            };

            foreach (var folder in folders)
            {
                list.Folders.Add(SerializableFolder.BuildFromFolder(folder));
            }

            return list;
        }

        /// <summary>
        /// Representa la serialización de una carpeta
        /// </summary>
        [Serializable]
        public class SerializableFolder
        {
            /// <summary>
            /// Identificador de la carpeta
            /// </summary>
            [XmlElement("idCarpeta")]
            public string Id { get; set; }

            /// <summary>
            /// Código de la carpeta
            /// </summary>
            [XmlElement("codigo")]
            public string Code { get; set; }

            /// <summary>
            /// Nombre de la carpeta
            /// </summary>
            [XmlElement("nombre")]
            public string Name { get; set; }

            /// <summary>
            /// Carpeta padre
            /// </summary>
            [XmlElement("idPadre")]
            public string ParentId { get; set; }

            /// <summary>
            /// Indica si la carpeta es un expediente
            /// </summary>
            [XmlElement("isCaseFolder")]
            public string IsCaseFolder { get; set; }

            /// <summary>
            /// Obtiene la serialización de una carpeta
            /// </summary>
            /// <param name="folder"></param>
            /// <returns></returns>
            public static SerializableFolder BuildFromFolder(Folder folder)
            {
                return new SerializableFolder
                {
                    Id = folder.Id.ToString(),
                    Code = folder.Code,
                    Name = folder.Name,
                    ParentId = folder.Parent == null ? string.Empty : folder.Parent.Id.ToString(),
                    IsCaseFolder = folder.GetType() == typeof(CaseFolder) ? "True" : "False"
                };
            }
        }
    }
}
