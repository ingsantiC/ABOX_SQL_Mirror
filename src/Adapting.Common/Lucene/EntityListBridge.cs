namespace Adapting.Common.Lucene
{
    using System;
    using System.Collections;
    using System.Globalization;
    using global::Lucene.Net.Documents;
    using Interfaces;
    using NHibernate.Search.Bridge;

    /// <summary>
    /// Bridge de Lucene para indexar listas de entidades de abox.
    /// </summary>
    public class EntityListBridge : IFieldBridge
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
            IEnumerable collection = value as IEnumerable;
            if (collection == null)
            {
                return;
            }

            foreach (var o in collection)
            {
                IEntity<int> e = o as IEntity<int>;
                Field field = null;
                if (e != null)
                {
                    field = new Field(name, e.Id.ToString(CultureInfo.InvariantCulture), store, index);
                }

                IEntity<Guid> eG = o as IEntity<Guid>;
                if (eG != null)
                {
                    field = new Field(name, eG.Id.ToString(), store, index);
                }

                if (field == null)
                {
                    continue;
                }

                if (boost.HasValue)
                {
                    field.SetBoost(boost.Value);
                }
                document.Add(field);
            }
        }
    }
}
