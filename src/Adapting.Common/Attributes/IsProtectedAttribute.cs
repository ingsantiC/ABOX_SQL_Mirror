namespace Adapting.Common.Attributes
{
    using System;

    /// <summary>
    /// Marca a un controlador como protegido, por lo que no podrá ser utilizado para la generación de entradas de menú
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class IsProtectedAttribute : Attribute
    {
    }
}
