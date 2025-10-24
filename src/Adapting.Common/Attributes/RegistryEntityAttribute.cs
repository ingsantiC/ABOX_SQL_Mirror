namespace Adapting.Common.Attributes
{
    using System;

    /// <summary>
    /// Este atributo se usa para indicar que la clase espeficiada es buscable en la interfaz
    /// y aparecerá en el selector de entidades.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class RegistryEntityAttribute : Attribute
    {
        /// <summary>
        /// Obtiene o establece la clave del valor de la configuración a combprobar para habilitar o no
        /// esta entidad en las búsquedas.
        /// La condición se buscará en la sección de configuración con el nombre del módulo y el valor
        /// dado a esta clave y debería ser un valor booleano.
        /// </summary>
        /// <value>La clave de la condición a comprobar.</value>
        public string SearchableCondition { get; set; }

        /// <summary>
        /// Indica si la entidad es buscable
        /// </summary>
        public bool IsSearchable{ get; set; }

        /// <summary>
        /// obtiene o establece la clave de Configuración que hay que comprobar para que se puedan dar de alta workflow de esta entidad
        /// </summary>
        public string HasWorkflowCondition { get; set; }

        /// <summary>
        /// Indica si la entidad se puede importar
        /// </summary>
        public bool IsImportable { get; set; }

        /// <summary>
        /// Indica si la entidad se puede importar por medio de ajax
        /// </summary>
        public bool IsAjaxImportable { get; set; }
        
        /// <summary>
        /// Indica si la entidad es exportable
        /// </summary>
        public bool IsExportable { get; set; }

        /// <summary>
        /// obtiene o establece la clave de Configuración que hay que comprobar para que se pueda exportar esta entidad
        /// </summary>
        public string ExportCondition { get; set; }

        /// <summary>
        /// obtiene o establece la clave de Configuración que hay que comprobar para que se pueda etiquetar esta entidad
        /// </summary>
        public string LabeledCondition { get; set; }

    }
}
