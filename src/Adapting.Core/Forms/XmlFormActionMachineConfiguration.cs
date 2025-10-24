namespace Adapting.Core.Forms
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Clase para la serialización de la configuración de la máquina de acciones de formularios
    /// </summary>
    [Serializable]
    [XmlRoot("formAction", Namespace = "urn:formAction-configuration")]
    public class XmlFormActionMachineConfiguration
    {
        /// <summary>
        /// Acciones disponibles
        /// </summary>
        [XmlArray("actions")]
        [XmlArrayItem("action")]
        public List<FormAction> Actions { get; set; }
    }
}
