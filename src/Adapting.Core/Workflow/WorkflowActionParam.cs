namespace Adapting.Core.Workflow
{
    using System;
    using System.Xml.Serialization;

    /// <summary>
    /// Representa un parámetro de una acción a ejecutar por el workflow
    /// </summary>
    [Serializable]
    public class WorkflowActionParam
    {
        /// <summary>
        /// Obtienen o establece el nombre del parámetro del método
        /// </summary>
        [XmlAttribute("name")]
        public string Name { get; set; }

        /// <summary>
        /// Obtiene o establece el valor del parámetro
        /// </summary>
        [XmlText]
        public string Value { get; set; }
    }
}
