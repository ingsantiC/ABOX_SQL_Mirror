namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Representa un parámetro de una acción o guarda del workflow
    /// </summary>
    public class WorkflowArgumentInfo
    {
        [Obsolete("Utilizar el constructor con parámetros")]
        public WorkflowArgumentInfo() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name">Nombre del parámetro</param>
        /// <param name="displayName">Nombre a mostrar (por ejemplo en aplicaciones externas como el HotEditor)</param>
        /// <param name="description">Descripción del significado del parámetro</param>
        /// <param name="minOccurs">Número mínimo de veces que el argumento debe aparecer en la acción/guarda. 0 indica sin limitaciones</param>
        /// <param name="maxOccurs">Número máximo de veces que el argumento debe aparecer en la acción/guarda. 0 indica sin limitaciones</param>
        /// <param name="fieldType">Tipo de datos del argumento</param>
        public WorkflowArgumentInfo(string name, string displayName, string description, int minOccurs, int maxOccurs, string fieldType)
        {
            this.Name = name;
            this.DisplayName = displayName;
            this.MinOccurs = minOccurs;
            this.MaxOccurs = maxOccurs;
            this.FieldType = fieldType;
            this.Description = description;

            // Valores por defecto
            this.AcceptKeywords = false;
            this.FieldListValues = new Dictionary<string, string>();
        }

        public WorkflowArgumentInfo(string name, string displayName, string description, int minOccurs, int maxOccurs, string fieldType, bool acceptKeywords) : this(name, displayName, description, minOccurs, maxOccurs, fieldType)
        {
            this.AcceptKeywords = acceptKeywords;
        }

        /// <summary>
        /// Nombre del parámetro
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Nombre a mostrar (por ejemplo en aplicaciones externas como el HotEditor)
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Descripción del significado del parámetro
        /// </summary>
        public string Description { get; set; }

        private bool isRequired;

        /// <summary>
        /// Indica si el parámetro es obligatorio
        /// </summary>
        [Obsolete("Utilizar la propiedad MinOccurs para saber si es obligatorio")]
        public bool IsRequired
        {
            get { return MinOccurs > 0 || isRequired; }
            set { isRequired = value; }
        }

        /// <summary>
        /// Número mínimo de veces que el argumento debe aparecer en la acción/guarda. 0 indica sin limitaciones
        /// </summary>
        public int MinOccurs { get; set; }

        /// <summary>
        /// Número máximo de veces que el argumento debe aparecer en la acción/guarda. 0 indica sin limitaciones
        /// </summary>
        public int MaxOccurs { get; set; }

        /// <summary>
        /// Tipo de datos del argumento
        /// </summary>
        public string FieldType { get; set; }

        /// <summary>
        /// En el caso de ser un argumento de tipo lista, contendrá los códigos y valores
        /// </summary>
        public Dictionary<string, string> FieldListValues { get; set; }

        /// <summary>
        /// Indica si el valor del argumento puede ser una palabra clave
        /// </summary>
        public bool AcceptKeywords { get; set; }
    }
}
