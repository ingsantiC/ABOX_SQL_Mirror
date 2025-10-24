namespace Adapting.Common.Attributes
{
    using System;

    /// <summary>
    /// Atributo para especificar que el campo debe ignorarse a la hora de ejecutar el Listener de Nhibernate para actualizar Fechas (Adapting.Common.Data.NH.EntityDateListener).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class EntityDateListenerIgnoreAttribute : Attribute
    {
    }
}
