namespace Adapting.Common.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;

    /// <summary>
    /// Interfaz que deben implementar los validadores de entidades.
    /// http://fabiomaulo.blogspot.com/2009/11/validation-abstraction-custom.html
    /// </summary>
    public interface IEntityValidator
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityInstance"></param>
        /// <returns></returns>
        bool IsValid(object entityInstance);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityInstance"></param>
        /// <returns></returns>
        IList<IInvalidValueInfo> Validate(object entityInstance);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityInstance"></param>
        /// <param name="property"></param>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TP"></typeparam>
        /// <returns></returns>
        IList<IInvalidValueInfo> Validate<T, TP>(T entityInstance, Expression<Func<T, TP>> property) where T : class;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityInstance"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        IList<IInvalidValueInfo> Validate(object entityInstance, string propertyName);
    }
}
