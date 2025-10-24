namespace Adapting.Document.Services.CodeGenerators.DocumentGenerators.XmlSerialization
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Clase para la serialización de la configuración de la máquina de estados
    /// </summary>
    [Serializable]
    [XmlRoot("codeGenerator", Namespace = "urn:codeGenerator-configuration")]
    public class XmlCodeGeneratorConfiguration
    {
        /// <summary>
        /// Nombre del generador xml
        /// </summary>
        [XmlAttribute("name")]
        public string Name { get; set; }

        /// <summary>
        /// Reglas de generación de código
        /// </summary>
        [XmlArray("rules")]
        [XmlArrayItem("rule")]
        public List<XmlCodeGeneratorRule> Rules { get; set; }
    }
}
