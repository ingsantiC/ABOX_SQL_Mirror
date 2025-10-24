namespace Adapting.Core.Interfaces
{    
    using Workflow;

    public interface IWorkflowKeyword
    {
        /// <summary>
        /// Obtiene el valor de la palabra clave especificada
        /// </summary>
        /// <param name="context">Contexto con la información necesaria para obtener el valor de la palabra clave</param>
        /// <returns></returns>
        WorkflowKeyword GetValue(WorkflowContextBase context);        

        /// <summary>
        /// Obtiene una descripción del valor que obtendrá la palabra clave
        /// </summary>
        /// <returns>Texto explicativo</returns>
        string GetDescription();

        /// <summary>
        /// Obtiene el nombre de la palabra clave para mostrarlo en una interfaz de usuario
        /// </summary>
        string GetDisplayName();

        /// <summary>
        /// Obtiene el tipo de datos de la palabara clave (ver FieldType)
        /// </summary>
        string GetFieldType();
    }
}
