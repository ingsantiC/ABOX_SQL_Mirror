using Adapting.Common.Attributes;

namespace Adapting.Common.Data.NH
{
    using System;
    using Interfaces;
    using NHibernate.Event;
    using NHibernate.Persister.Entity;

    /// <summary>
    /// Listener de NHibernate que se encarga de actualizar correctamente las fechas de alta
    /// y modificación de las entidades antes de insertarlas o actualizarlas en base de datos.
    /// Ref: http://ayende.com/Blog/archive/2009/04/29/nhibernate-ipreupdateeventlistener-amp-ipreinserteventlistener.aspx
    /// </summary>
    public class EntityDateListener : IPreUpdateEventListener, IPreInsertEventListener
    {
        /// <summary>
        /// Return true if the operation should be vetoed.
        /// </summary>
        /// <param name="event">Event information.</param>
        /// <returns>True if the operation should be vetoed.</returns>
        public bool OnPreUpdate(PreUpdateEvent @event)
        {
            var entity = @event.Entity as IEntityBase;

            if (entity == null)
            {
                return false;
            }

            var t = entity.GetType();
            var pi = t.GetProperty("DateModified");
            if (pi != null)
            {
                var hasIsIdentity = Attribute.IsDefined(pi, typeof(EntityDateListenerIgnoreAttribute));
                if (!hasIsIdentity)
                {
                    var time = DateTime.Now.ToUniversalTime();

                    Set(@event.Persister, @event.State, "DateModified", time);

                    entity.DateModified = time;
                }
            }
            return false;
        }

        /// <summary>
        /// Return true if the operation should be vetoed.
        /// </summary>
        /// <param name="event">Event information.</param>
        /// <returns>True if the operation should be vetoed.</returns>
        public bool OnPreInsert(PreInsertEvent @event)
        {
            var entity = @event.Entity as IEntityBase;

            if (entity == null)
            {
                return false;
            }

            var t = entity.GetType();
            var time = DateTime.Now.ToUniversalTime();

            var pi = t.GetProperty("DateModified");
            if (pi != null)
            {
                var hasIsIdentity = Attribute.IsDefined(pi, typeof(EntityDateListenerIgnoreAttribute));
                if (!hasIsIdentity)
                {
                    Set(@event.Persister, @event.State, "DateModified", time);
                    entity.DateModified = time;
                }
            }

            pi = t.GetProperty("DateCreated");
            if (pi != null)
            {
                var hasIsIdentity = Attribute.IsDefined(pi, typeof(EntityDateListenerIgnoreAttribute));
                if (!hasIsIdentity)
                {
                    Set(@event.Persister, @event.State, "DateCreated", time);
                    entity.DateCreated = time;

                    var entityProperty = @event.Entity as IEntityBaseProperties;
                    if(entityProperty != null)
                    {
                        Set(@event.Persister, @event.State, "OfficialDate", time);
                        entityProperty.OfficialDate = time;
                    }                    
                }
            }

            return false;
        }

        private static void Set(IEntityPersister persister, object[] state, string propertyName, object value)
        {
            var index = Array.IndexOf(persister.PropertyNames, propertyName);

            if (index == -1)
            {
                return;
            }

            state[index] = value;
        }
    }
}