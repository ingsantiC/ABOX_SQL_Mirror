namespace Adapting.Core.Workflow
{
    using System;
    using System.Xml.Serialization;

    /// <summary>
    /// Representa un parámetro de una guarda de la transición de un workflow
    /// </summary>
    [Serializable]
    public class WorkflowGuardParam
    {
        /// <summary>
        /// Constructor privado para deserialización
        /// </summary>
        private WorkflowGuardParam()
        {
        }

        public WorkflowGuardParam(string name, string value)
        {
            this.Name = name;
            this.Value = value;
        }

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
