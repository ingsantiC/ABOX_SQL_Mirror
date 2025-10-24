namespace Adapting.Common.Lucene
{
    using System;
    using System.Globalization;
    using global::Lucene.Net.Documents;
    using Interfaces;
    using NHibernate.Search.Bridge;

    /// <summary>
    /// Bridge de Lucene para almacenar entidades genéricas de abox.
    /// </summary>
    public class EntityBridge : IFieldBridge
    {
        /// <summary>
        /// Establece el valor del objeto en la entidad.
        /// </summary>
        /// <param name="name">Nombre del campo</param>
        /// <param name="value">Valor del objeto a almacenar</param>
        /// <param name="document">Documento de Lucene</param>
        /// <param name="store">Modo de almacenamiento</param>
        /// <param name="index">Modo de indexación</param>
        /// <param name="boost">Boost del índice</param>
        public void Set(string name, object value, Document document, Field.Store store, Field.Index index, float? boost)
        {
            Field field;
            IEntity<int> entity = value as IEntity<int>;
            if (entity != null)
            {
                field = new Field(name, entity.Id.ToString(CultureInfo.InvariantCulture), store, index);
            }
            else
            {
                IEntity<Guid> guidEntity = value as IEntity<Guid>;
                if (guidEntity == null)
                {
                    return;
                }
                field = new Field(name, guidEntity.Id.ToString(), store, index);
            }

            if (boost.HasValue)
            {
                field.SetBoost(boost.Value);
            }
            document.Add(field);
        }
    }
}
