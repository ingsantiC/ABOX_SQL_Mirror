namespace Adapting.Common.Interfaces
{
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interfaz que deben implementar los proveedores genéricos para ser autoregistrados
    /// en abox y estar disponibles en el contenedor.
    /// </summary>
    [SuppressMessage("Microsoft.Design", "CA1040:AvoidEmptyInterfaces")]
    public interface IProvider
    {
    }
}
