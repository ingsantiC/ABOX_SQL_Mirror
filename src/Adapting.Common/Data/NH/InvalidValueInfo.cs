namespace Adapting.Common.Data.NH
{
    using System;
    using Interfaces;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Propiedades invalidas que usa Hibernate.
    /// </summary>
    public class InvalidValueInfo : IInvalidValueInfo
    {
        private readonly InvalidValue iv;

        /// <summary>
        /// Cosntructor
        /// </summary>
        /// <param name="iv"></param>
        public InvalidValueInfo(InvalidValue iv)
        {
            this.iv = iv;
        }


        /// <summary>
        /// Tipo de la entidad que se valida
        /// </summary>
        public Type EntityType
        {
            get { return iv.EntityType; }
        }

        /// <summary>
        /// Nombre de la propiedad que no pasa la validación
        /// </summary>
        public string PropertyName
        {
            get { return iv.PropertyName; }
        }

        /// <summary>
        /// Mensaje de validación
        /// </summary>
        public string Message
        {
            get { return iv.Message; }
        }
    }
}
