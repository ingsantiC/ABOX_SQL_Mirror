namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Intrerfaz para indicar si la entidad posee un atributo de estado de modo que puede
    /// ser incluida en un workflow de máquina de estados.
    /// </summary>
    public interface IHasWorkflowState
    {
        /// <summary>
        /// Gets or sets the current states.
        /// </summary>
        /// <value>The current state.</value>
        int CurrentState { get; set; }
    }
}