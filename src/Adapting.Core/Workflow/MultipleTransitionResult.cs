namespace Adapting.Core.Workflow
{
    using Interfaces;

    /// <summary>
    /// Representa el resultado tras ejecutar un cambio de estado de un elemento mediante una transición masiva
    /// </summary>
    public class MultipleTransitionResult
    {
        /// <summary>
        /// Contenido del que se ha realizado el cambio de estado
        /// </summary>
        public IWorkflableContent Content { get; set; }

        /// <summary>
        /// Resultado del cambio de estado
        /// </summary>
        public WorkflowResult Result { get; set; }
    }
}
