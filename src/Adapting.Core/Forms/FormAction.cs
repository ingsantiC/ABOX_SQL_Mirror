namespace Adapting.Core.Forms
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Representa una acción de un formulario
    /// </summary>
    [Serializable]
    [XmlRoot("action")] // Este root es para poder validar la acción de forma individual (webservice)
    public class FormAction
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="FormAction" />.
        /// </summary>
        public FormAction()
        {
            this.FormActionParams = new List<FormActionParam>();
        }
        
        /// <summary>
        /// Obtiene o establece el nombre de la acción a ejecutar (nombre del método)
        /// </summary>
        [XmlAttribute("type")]
        public string Name { get; set; }

        /// <summary>
        /// Obtiene o establece el conjunto de parámetros de la acción a ejeuctar
        /// </summary>
        [XmlElement("param")]
        public List<FormActionParam> FormActionParams { get; set; }
               
        /// <summary>
        /// Inicializa el objeto
        /// </summary>
        /// <param name="name">Acción a ejecutar</param>
        /// <param name="formActionParams">Los parámetros para esta acción</param>
        public FormAction(string name, List<FormActionParam> formActionParams)
        {
           this.Name = name;
            this.FormActionParams = formActionParams;
        }
    }
}
