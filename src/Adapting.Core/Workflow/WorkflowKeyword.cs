namespace Adapting.Core.Workflow
{
    /// <summary>
    /// Representa el resultado al evaluar el valor de una palabra clave del workflow
    /// </summary>
    public class WorkflowKeyword
    {
        /// <summary>
        /// Nombre de la palabra clave
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Valor de la palabra clave
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Tipo de resultado de la palabra clave (algún valor de la clase estática FieldType)
        /// </summary>
        public string FieldType { get; set; }

        /// <summary>
        /// Nombre a mostrar en la interfaz de usuario
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Descripción de la palabra clave
        /// </summary>
        public string Description { get; set; }

        public WorkflowKeyword(string fieldType, string displayName, string description)
        {            
            this.FieldType = fieldType;
            this.DisplayName = displayName;
            this.Description = description;
        }
    }
}
