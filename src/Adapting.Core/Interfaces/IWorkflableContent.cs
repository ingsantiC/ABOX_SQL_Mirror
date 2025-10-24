namespace Adapting.Core.Interfaces
{
    using Common.Interfaces;
    using Contents;

    /// <summary>
    /// Interfaz a implementar por aquellos elementos a los que se le puede asociar un workflow
    /// </summary>
    public interface IWorkflableContent : IContent, ITypedNode, IHasWorkflow
    {

    }
}
