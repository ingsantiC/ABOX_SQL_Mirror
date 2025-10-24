namespace Adapting.Core.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using System.Diagnostics.CodeAnalysis;
    using System.Threading;
    using Common.Culture;
    using Core.Metadata;

    /// <summary>
    /// Representa un conjunto de esquema de metadatos para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlSchemasSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("schema")]
        public List<XmlSchemaSerializer> Schemas { get; set; }
    }
    
    /// <summary>
    /// Representa las propiedades básicas de un esquema de metadatos para importaciones
    /// </summary>
    [Serializable]
    public class XmlSchemaSerializer
    {
        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("Hidden")]
        public bool Hidden { get; set; }

        [XmlElement("ShowInForm")]
        public bool ShowInForm { get; set; }

        [XmlElement("Position")]
        public int Position { get; set; }
        
        [XmlElement("Types")]
        public string Types { get; set; }

        [XmlElement("Entity")]
        public string Entity { get; set; }

        [XmlElement("IsProtected")]
        public bool IsProtected { get; set; }

        /// <summary>
        /// Obtiene un usuario a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public Schema GetSchema()
        {
            return new Schema
            {
                Code = Code,
                Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, Name ?? string.Empty),
                Description = Description,
                Hidden = Hidden,
                ShowInForm = ShowInForm,
                Position = Position,
                IsProtected = IsProtected,
                DateCreated = DateTime.Now,
                Types = new List<EntityTypeBase>()
            };
        }
    }

}
