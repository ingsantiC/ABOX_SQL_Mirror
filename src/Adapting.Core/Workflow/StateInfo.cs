namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    ///<summary>
    /// Representa información sobre el estado
    ///</summary>
    [Serializable]
    public class StateInfo
    {
        public string GetStateName()
        {
            return string.IsNullOrWhiteSpace(Label) ? "Workflow, " + StateName : Label;
        }

        /// <summary>
        /// Obtiene o establece el identificador del estado
        /// </summary>
        [XmlIgnore]
        public int StateId { get; set; }

        // <summary>
        /// Obtiene o establece el identificador del estado
        /// </summary>
        [XmlIgnore]
        public string BpmnStateId { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del estado
        /// </summary>
        [XmlAttribute("name")]
        public string StateName { get; set; }

        /// <summary>
        /// Indica si se trata de un estado inicial
        /// </summary>
        [XmlAttribute("initial")]
        public bool IsInitial { get; set; }

        /// <summary>
        /// Obtiene o establece los roles y permisos que se deberán aplicar a la entidad cuando tenga este estado
        /// </summary>
        [XmlElement("role")]
        public List<RolePermissions> RolesPermissions { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre para mostrar de la transición
        /// </summary>
        [XmlAttribute("label")]
        public string Label { get; set; }
    }

    /// <summary>
    /// Representa un conjunto de permisos asociados a un role
    /// </summary>
    [Serializable]
    public class RolePermissions
    {
        /// <summary>
        /// Nombre del rol al que se aplican permisos
        /// </summary>
        [XmlAttribute("code")]
        public string EntityCode { get; set; }

        /// <summary>
        /// Entidad a la que se aplican permisos (user, organization o role). Si no se indica será "role".
        /// </summary>
        [XmlAttribute("entity")]
        public string Entity { get; set; }

        /// <summary>
        /// Colección de permisos necesarios para este rol.
        /// </summary>
        [XmlElement("permission")]
        public List<string> Permissions { get; set; }
    }
}
