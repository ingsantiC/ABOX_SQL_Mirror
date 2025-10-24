

namespace Adapting.Common.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Runtime.Serialization;
    using System.Xml;
    using System.Xml.Schema;
    using System.Xml.Serialization;
    /// <summary>
    /// Serializa los metadatos de una entidad (desde el xml). 
    /// Ejemplo de atributo para serializar los InfoFields desde otra clase:
    /// <code>
    ///     [XmlElement("InfoFields")]
    ///     public XmlInfoFieldsSerializer InfoFields { get; set; }
    /// </code>
    /// </summary>
    [Serializable]
    [SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
    public  class XmlInfoFieldsSerializer : Dictionary<string, string>, IXmlSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        public XmlInfoFieldsSerializer()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        public XmlInfoFieldsSerializer(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
        public XmlSchema GetSchema()
        {
            return null;
        }

        public void ReadXml(XmlReader reader)
        {
            if (reader.IsEmptyElement)
            {
                return;
            }

            while (reader.Read())
            {
                if (reader.IsStartElement())
                {
                    if (!reader.IsEmptyElement)
                    {
                        this.Add(reader.Name.TrimStart('_'), reader.ReadString());
                    }
                }

                if (reader.Name == "InfoFields")
                {
                    reader.ReadEndElement();
                    break; // Fin de InfoFields
                }
            }
        }

        public void WriteXml(XmlWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
