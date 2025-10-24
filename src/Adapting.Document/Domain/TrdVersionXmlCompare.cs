using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Adapting.Document.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot("root")]
    public class Root
    {
        [XmlElement("entities")]
        public Entities Entities { get; set; }
    }

    public class Entities
    {
        [XmlElement("entity")]
        public List<Entity> EntityList { get; set; }
    }

    public class Entity
    {
        [XmlElement("type")]
        public string Type { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("code")]
        public string Code { get; set; }

        [XmlElement("parent", IsNullable = true)]
        public string Parent { get; set; }
    }
}
