namespace Adapting.Common.Interfaces
{
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interfaz del contexto de generación de códigos. Se deja total libertad pero
    /// siempre debe haber un ICodeGenerator acorde con la implementación concreta
    /// dado que no son intercambiables.
    /// </summary>
    [SuppressMessage("Microsoft.Design", "CA1040:AvoidEmptyInterfaces")]
    public interface ICodeGenerationContext
    {
    }
}
