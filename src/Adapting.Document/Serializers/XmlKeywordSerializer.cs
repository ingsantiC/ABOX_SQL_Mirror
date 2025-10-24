using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml.Serialization;
using Adapting.Common.Culture;
using Adapting.Document.Domain;

namespace Adapting.Document.Serializers
{
    /// <summary>
    /// Representa un conjunto de carpetas para importarlas
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlKeywordsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("keyword")]
        public List<XmlKeywordSerializer> Keywords { get; set; }
    }

    [Serializable]
    public class XmlKeywordSerializer
    {
        /// <summary>
        /// Gets or sets Code.
        /// </summary>
        [XmlElement("Code")]
        public string Code { get; set; }

        /// <summary>
        /// Sets Code.
        /// </summary>
        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlElement("Name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Word.
        /// </summary>
        [XmlElement("Word")]
        public string Word { get; set; }

        /// <summary>
        /// Gets or sets Definition.
        /// </summary>
        [XmlElement("Definition")]
        public string Definition { get; set; }

        [XmlElement("Language")]
        public string Language { get; set; }

        /// <summary>
        /// Obtiene una keyword a partir de las propiedades de la serialización
        /// </summary>
        /// <returns>A folder</returns>        
        public Keyword GetKeyword()
        {
            return new Keyword()
            {
                Code = this.Code,
                Name = this.Name,
                Word = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Word),
                Definition = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Definition)
            };
        }
    }
}
