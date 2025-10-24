namespace Adapting.Core.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Representa un conjunto de usuarios para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlUsersSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("user")]
        public List<XmlUserSerializer> Users { get; set; }
    }
}
