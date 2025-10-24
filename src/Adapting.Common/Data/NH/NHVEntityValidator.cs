namespace Adapting.Common.Data.NH
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using Interfaces;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Validador de hibernate
    /// </summary>
    public class NHVEntityValidator : IEntityValidator
    {
        private readonly ValidatorEngine validatorEngine;

        /// <summary>
        /// Validador de hibernate
        /// </summary>
        public NHVEntityValidator()
        {
            this.validatorEngine = NHibernate.Validator.Cfg.Environment.SharedEngineProvider.GetEngine();
        }

        /// <summary>
        /// Indica si es válido
        /// </summary>
        /// <param name="entityInstance"></param>
        /// <returns></returns>
        public bool IsValid(object entityInstance)
        {
            return validatorEngine.IsValid(entityInstance);
        }

        /// <summary>
        /// Valida
        /// </summary>
        /// <param name="entityInstance"></param>
        /// <returns></returns>
        public IList<IInvalidValueInfo> Validate(object entityInstance)
        {
            InvalidValue[] iv = validatorEngine.Validate(entityInstance);
            return
                new List<IInvalidValueInfo>(
                    from invalidValue in iv
                    select (IInvalidValueInfo)new InvalidValueInfo(invalidValue));
        }

        /// <summary>
        /// Valida
        /// </summary>
        /// <param name="entityInstance"></param>
        /// <param name="property"></param>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TP"></typeparam>
        /// <returns></returns>
        public IList<IInvalidValueInfo> Validate<T, TP>(T entityInstance, Expression<Func<T, TP>> property) where T : class
        {
            InvalidValue[] iv = validatorEngine.Validate(entityInstance);
            return
                new List<IInvalidValueInfo>(
                    from invalidValue in iv
                    where invalidValue.PropertyName == property.Name
                    select (IInvalidValueInfo)new InvalidValueInfo(invalidValue));
        }

        /// <summary>
        /// Valida
        /// </summary>
        /// <param name="entityInstance"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public IList<IInvalidValueInfo> Validate(object entityInstance, string propertyName)
        {
            InvalidValue[] iv = validatorEngine.Validate(entityInstance);
            return
                new List<IInvalidValueInfo>(
                    from invalidValue in iv
                    where invalidValue.PropertyName == propertyName
                    select (IInvalidValueInfo)new InvalidValueInfo(invalidValue));
        }
    }
}
