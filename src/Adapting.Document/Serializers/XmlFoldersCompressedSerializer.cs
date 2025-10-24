using Adapting.Common.Serializers;
using Adapting.Document.Domain.Compress;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Adapting.Document.Serializers
{
    [Serializable]
    [XmlRoot("xml")]
    public class XmlFoldersCompressedSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("foldercompressed")]
        public List<XmlFolderCompressedSerializer> Folders { get; set; }
    }

    public class XmlFolderCompressedSerializer
    {
        [XmlElement("AboxId", IsNullable = true)]
        public string AboxId { get; set; }

        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("LevelRisk")]
        public string LevelRisk { get; set; }


        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Author", IsNullable = true)]
        public string Author { get; set; }

        [XmlElement("Description", IsNullable = true)]
        public string Description { get; set; }

        [XmlElement("DateCreated", IsNullable = true)]
        public string DateCreated { get; set; }

        [XmlElement("EntityType")]
        public string FolderTypeCompressed { get; set; }

        [XmlElement("Parent")]
        public string ParentFolder { get; set; }

        [XmlElement("VersionCode")]
        public string VersionCode { get; set; }

        [XmlElement("Metadata")]
        public XmlMetadataSerializer Metadata { get; set; }

        [XmlElement("OfficialDate", IsNullable = true)]
        public string OfficialDate { get; set; }

        [XmlElement("AG", IsNullable = true)]
        public string AG { get; set; }
        
        [XmlElement("AC", IsNullable = true)]
        public string AC { get; set; }
        
        [XmlElement("CT", IsNullable = true)]
        public string CT { get; set; }
        
        [XmlElement("E", IsNullable = true)]
        public string E { get; set; }
        
        [XmlElement("MD", IsNullable = true)]
        public string MD { get; set; }

        [XmlElement("S", IsNullable = true)]
        public string S { get; set; }

        public FolderCompressed GetFolderCompressed()
        {
            return new FolderCompressed()
            {
                Code = this.Code,
                Description = this.Description,
                Name = this.Name,
                Author = this.Author,
                DateCreated = !string.IsNullOrEmpty(this.DateCreated) ? DateTime.Parse(this.DateCreated) : DateTime.Now.ToUniversalTime()
            };
        }
    }
}
