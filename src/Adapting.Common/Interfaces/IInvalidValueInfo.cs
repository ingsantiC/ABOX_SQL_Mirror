namespace Adapting.Common.Interfaces
{
    using System;

    /// <summary>
    /// Abstracción del resultado de la validación de un entidad.
    /// http://fabiomaulo.blogspot.com/2009/11/validation-abstraction-custom.html
    /// </summary>
    public interface IInvalidValueInfo
    {
        /// <summary>
        /// Tipo de la entidad que se valida
        /// </summary>
        Type EntityType { get; }

        /// <summary>
        /// Nombre de la propiedad que no pasa la validación
        /// </summary>
        string PropertyName { get; }

        /// <summary>
        /// Mensaje de validación
        /// </summary>
        string Message { get; }
    }
}
