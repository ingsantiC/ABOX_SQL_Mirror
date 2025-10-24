namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Xml.Serialization;

    /// <summary>
    /// Representa una precondición a cumplir para la ejecución de una transición del workflow
    /// </summary>
    [Serializable]
    [XmlRoot("guard")]
    public class WorkflowGuard
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowGuard" />.
        /// Debe estar para la deserialización.
        /// </summary>
        private WorkflowGuard()
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowGuard" />.
        /// </summary>
        /// <param name="stateName">Nombre del estado al que aplica la guarda.</param>
        /// <param name="transition">Nombre de la transición a la que aplica la guarda.</param>
        /// <param name="name">Nombre de la guarda.</param>
        /// <param name="workflowGuardParams">Parámtros de la guarda.</param>
        public WorkflowGuard(string stateName, string transition, string name, List<WorkflowGuardParam> workflowGuardParams)
        {
            this.StateName = stateName;
            this.Transition = transition;
            this.Name = name;
            this.WorkflowGuardParams = workflowGuardParams;
        }

        /// <summary>
        /// Obtiene o establece el nombre de la guarda a comprobar
        /// </summary>
        [XmlAttribute("type")]
        public string Name { get; set; }

        /// <summary>
        /// Obtiene o establece el conjunto de parámetros de la acción a ejeuctar
        /// </summary>
        [XmlElement("param")]
        public List<WorkflowGuardParam> WorkflowGuardParams { get; set; }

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
    }
}
