namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Clase para la serialización de la configuración de la máquina de estados
    /// </summary>
    [Serializable]
    [XmlRoot("workflow", Namespace = "urn:workflow-configuration")]
    public class XmlStateMachineConfiguration
    {
        /// <summary>
        /// Estados disponibles
        /// </summary>
        [XmlArray("states")]
        [XmlArrayItem("state")]
        public List<StateInfo> States { get; set; }

        /// <summary>
        /// Transiciones disponibles
        /// </summary>
        [XmlArray("transitions")]
        [XmlArrayItem("transition")]
        public List<TransitionInfo> Transitions { get; set; }
    }
}
