namespace Adapting.Common.NH
{
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;
    using global::Lucene.Net.Documents;

    /// <summary>
    /// Bridge de Lucene para obtener y almacenar información de los metadatos de las entidades.
    /// </summary>
    public class XmlMetadataBridge : NHibernate.Search.Bridge.IFieldBridge
    {
        /// <summary>
        /// Sets the specified value for the provided XML string.
        /// </summary>
        /// <param name="name">The field name.</param>
        /// <param name="value">The field value.</param>
        /// <param name="document">The current document.</param>
        /// <param name="store">The way the field is stored.</param>
        /// <param name="index">The way the field is indexed.</param>
        /// <param name="boost">The boost value.</param>
        public void Set(string name, object value, Document document, Field.Store store, Field.Index index, float? boost)
        {
            var xmlstring = value as string;

            if (xmlstring == null)
            {
                return;
            }

            var xml = XDocument.Load(new StringReader(xmlstring));

            var nodes = from node in xml.Descendants("property")
                        select new
                                   {
                                       Name = node.Attribute("code").Value,
                                       Format = node.Attribute("format").Value,
                                       Data = node.Value
                                   };
                               
            foreach (var node in nodes)
            {
                var field = new Field(node.Name, node.Data, store, index);

                if (boost.HasValue)
                {
                    field.SetBoost(boost.Value);
                }

                document.Add(field);
            }
        }
    }
}