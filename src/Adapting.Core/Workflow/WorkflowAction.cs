namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Representa una entidad que agrupa los parámetros para un estado y una transición concretas
    /// </summary>
    [Serializable]
    [XmlRoot("action")] // Este root es para poder validar la acción de forma individual (webservice)
    public class WorkflowAction
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowAction" />.
        /// </summary>
        public WorkflowAction()
        {
            this.WorkflowParams = new List<WorkflowActionParam>();
        }

        /// <summary>
        /// Obtiene o establece el nombre del estado desde el que se inicia la transición
        /// </summary>
        [XmlIgnore]
        public string StateName { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición
        /// </summary>
        [XmlIgnore]
        public string Transition { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la acción a ejecutar (nombre del método)
        /// </summary>
        [XmlAttribute("type")]
        public string Name { get; set; }

        /// <summary>
        /// Obtiene o establece el conjunto de parámetros de la acción a ejeuctar
        /// </summary>
        [XmlElement("param")]
        public List<WorkflowActionParam> WorkflowParams { get; set; }
               
        /// <summary>
        /// Inicializa el objeto
        /// </summary>
        /// <param name="stateName">Nombre del estado</param>
        /// <param name="transition">Transición</param>
        /// <param name="name">Acción a ejecutar</param>
        /// <param name="workflowParams">Los parámetros del workflow para esta acción del workflow.</param>
        public WorkflowAction(string stateName, string transition, string name, List<WorkflowActionParam> workflowParams)
        {
            this.StateName = stateName;
            this.Transition = transition;
            this.Name = name;
            this.WorkflowParams = workflowParams;
        }
    }
}