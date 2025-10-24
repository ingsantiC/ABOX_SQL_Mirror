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
    public class XmlBaseContactsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("basecontact")]
        public List<XmlBaseContactSerializer> BaseContacts { get; set; }
    }
}
