namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Representa información sobre una transición
    /// </summary>
    [Serializable]
    public class TransitionInfo
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="TransitionInfo" />.
        /// </summary>
        public TransitionInfo()
        {
            this.EntityRoles = new List<EntityRole>();
            this.Actions = new List<WorkflowAction>();
        }

        public string GetTransitionName()
        {
            return string.IsNullOrWhiteSpace(Label) ? "Workflow, " + TransitionName : Label;
        }

        /// <summary>
        /// Obtiene o establece el id de la transición. Es el que utiliza internamente la maquina de estados
        /// </summary>
        [XmlIgnore]
        public int TransitionId { get; set; }

        /// <summary>
        /// Obtiene o establece el id de la transición dentro del BPMN.
        /// </summary>
        [XmlIgnore]
        public string BpmnTransitionId { get; set; }

        /// <summary>
        /// Obtiene o establece el orden de la transición.
        /// </summary>
        [XmlIgnore]
        public int OrderPriority { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición
        /// </summary>
        [XmlAttribute("name")]
        public string TransitionName { get; set; }

        /// <summary>
        /// Obtiene o establece el identificador del estado inicial
        /// </summary>
        [XmlIgnore]
        public int InitialStateId { get; set; }

        /// <summary>
        /// Obtiene o establece el identificador del estado inicial
        /// </summary>
        [XmlIgnore]
        public string BpmnInitialStateId { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del estado inicial
        /// </summary>
        [XmlElement("initialState")]
        public string InitialStateName { get; set; }

        /// <summary>
        /// Obtiene o establece el identificador del estado final
        /// </summary>
        [XmlIgnore]
        public int FinalStateId { get; set; }

        /// <summary>
        /// Obtiene o establece el identificador del estado final
        /// </summary>
        [XmlIgnore]
        public string BpmnFinalStateId { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del estado final
        /// </summary>
        [XmlElement("finalState")]
        public string FinalStateName { get; set; }

        /// <summary>
        /// Obtiene o establece los roles que pueden ejecutar la transición
        /// </summary>
        [XmlArray("roles")]
        [XmlArrayItem("role")]
        public List<EntityRole> EntityRoles { get; set; }

        /// <summary>
        /// Obtiene o establece la guarda a cumplir para el cambio de estado
        /// </summary>
        [XmlElement("guard")]
        public WorkflowGuard Guard { get; set; }

        /// <summary>
        /// Indica si el item actual esta cumpliendo la guarda
        /// </summary>
        [XmlIgnore]
        public bool GuardFails { get; set; }

        /// <summary>
        /// Mensaje que se obtiene tras la evaluación de la guarda
        /// </summary>
        [XmlIgnore]
        public string GuardFailMessage { get; set; }

        /// <summary>
        /// Obtiene o establece las acciones que se realizan en esta transición.
        /// </summary>
        [XmlArray("actions")]
        [XmlArrayItem("action")]
        public List<WorkflowAction> Actions { get; set; }

        /// <summary>
        /// Obtiene o establece el icono de la transición
        /// </summary>
        [XmlAttribute("icon")]
        public string IconPath { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre para mostrar de la transición
        /// </summary>
        [XmlAttribute("label")]
        public string Label { get; set; }
    }

    [Serializable]
    public class EntityRole
    {
        /// <summary>
        /// Entidad a la que representa el rol (user, organization o role). Si no se indica será "role".
        /// </summary>
        [XmlAttribute("entity")]
        public string Entity { get; set; }

        /// <summary>
        /// Código de la entidad que representa el rol
        /// </summary>
        [XmlText]        
        public string Code { get; set; }
    }
}
