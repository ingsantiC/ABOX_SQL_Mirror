namespace Adapting.Core.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Threading;
    using System.Xml.Serialization;
    using Common.Culture;
    using Metadata;

    [Serializable]
    [XmlRoot("xml")]
    public class XmlMasterListsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("masterlist")]
        public List<XmlMasterListSerializer> MasterLists { get; set; }
    }

    /// <summary>
    /// Representa las propiedades básicas de una organización para importaciones
    /// </summary>
    [Serializable]
    public class XmlMasterListSerializer
    {
        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        /// <summary>
        /// Obtiene una masterlist a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public MasterList GetMasterList()
        {
            return new MasterList()
            {
               DateCreated = DateTime.Now,
               Code = this.Code,
               Name = this.Name
            };
        }
    }

    [Serializable]
    [XmlRoot("xml")]
    public class XmlMasterListElementsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("masterlistelement")]
        public List<XmlMasterListElementSerializer> MasterListElements { get; set; }
    }

    [Serializable]
    public class XmlMasterListElementSerializer
    {
        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        [XmlElement("Value")]
        public string Value { get; set; }

        [XmlElement("Position")]
        public int Position { get; set; }

        [XmlElement("MasterList")]
        public string MasterList { get; set; }

        [XmlElement("ChildList")]
        public string ChildList { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("IsInactive")]
        public bool IsInactive { get; set; }

        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public MasterListElement GetMasterListElement()
        {
            return new MasterListElement()
            {
                Value = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Value),
                Code = this.Code,
                Position = this.Position,
                Description = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Description),
                IsInactive = this.IsInactive
            };
        }
    }
}
