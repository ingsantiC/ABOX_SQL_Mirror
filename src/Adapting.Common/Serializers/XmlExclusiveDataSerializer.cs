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
    /// Ejemplo de atributo para serializar los metadatos desde otra clase:
    /// <code>
    ///     [XmlElement("Metadata")]
    ///     public XmlMetadataSerializer Metadata { get; set; }
    /// </code>
    /// </summary>
    [Serializable]
    [SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
    public class XmlExclusiveDataSerializer : Dictionary<string, string>, IXmlSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        public XmlExclusiveDataSerializer()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        public XmlExclusiveDataSerializer(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        /// <summary>
        /// Obtiene el schema
        /// </summary>
        /// <returns></returns>
        public XmlSchema GetSchema()
        {
            return null;
        }

        /// <summary>
        /// Lee todos los nodos dentro de la etiqueta DatosExclusive (nomenclatura de los nodos: "_códigoCampo")
        ///  El guión bajo es por si el código empieza con un número, pues no sería un nombre de etiqueta xml válido
        /// </summary>
        /// <param name="reader"></param>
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

                if (reader.Name == "ExclusiveData")
                {
                    reader.ReadEndElement();
                    break; // Fin de metadataos
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteXml(XmlWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
