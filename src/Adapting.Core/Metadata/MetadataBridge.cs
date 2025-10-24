namespace Adapting.Core.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using Contents;
    using Lucene.Net.Documents;
    using Lucene.Net.Util;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Search.Bridge;
    using Web.Contents;

    /// <summary>
    /// Bridge de metadatos para Lucene. Se encarga de indexar los metadatos asociados a la entidad.
    /// TODO :: Mover a Core.Common
    /// </summary>
    public class MetadataBridge : IFieldBridge
    {
        /// <summary>
        /// Establece el valor de la entrada.
        /// </summary>
        /// <param name="name">The name of the value.</param>
        /// <param name="value">The value.</param>
        /// <param name="document">The document.</param>
        /// <param name="store">The store.</param>
        /// <param name="index">The index.</param>
        /// <param name="boost">The boost.</param>
        public void Set(string name, object value, Document document, Lucene.Net.Documents.Field.Store store, Lucene.Net.Documents.Field.Index index, float? boost)
        {
            var values = value as IList<FieldValue>;

            if (values != null)
            {
                ProcessValues(values, document, store, index, boost);

                return;
            }

            var valuesDict = value as IDictionary<IProperty, IPropertyValue>;

            if (valuesDict != null)
            {
                ProcessValues(valuesDict, document, store, index, boost);

                return;
            }

            return;
        }

        private static void ProcessValues(IEnumerable<FieldValue> values, Document document, Lucene.Net.Documents.Field.Store store, Lucene.Net.Documents.Field.Index index, float? boost)
        {
            foreach (var val in values)
            {
                if(val.Field != null && !val.Field.Searchable)
                    continue;
                var fieldName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", val.Field.Schema.Code, val.Field.Code);

                var valueToIndex = val.Value;

                if (valueToIndex != null)
                {
                    valueToIndex = val.Value.ToLower();
                }

                var field = new Lucene.Net.Documents.Field(fieldName, valueToIndex, store, index);

                if (boost.HasValue)
                {
                    field.SetBoost(boost.Value);
                }

                document.Add(field);
            }
        }

        private static void ProcessValues(IDictionary<IProperty, IPropertyValue> values, Document document, Lucene.Net.Documents.Field.Store store, Lucene.Net.Documents.Field.Index index, float? boost)
        {
            foreach (var val in values)
            {
                var fieldName = val.Key.Label;

                var fieldValue = val.Value as FieldValue;

                if(fieldValue != null && fieldValue.Field != null && !fieldValue.Field.Searchable)
                    continue;

                var valueToIndex = val.Value.Value;

                if (valueToIndex != null)
                {
                    valueToIndex = val.Value.Value.ToLower();
                }

                var value = ProcessValue(val.Key.Type, valueToIndex);

                if (value != null)
                {
                    var field = new Lucene.Net.Documents.Field(fieldName, value, store, index);

                    if (boost.HasValue)
                    {
                        field.SetBoost(boost.Value);
                    }

                    document.Add(field);
                }
            }
        }


        private static string ProcessValue(string type, string value)
        {
         
            var fieldProvider = ServiceLocator.Current.GetInstance<FieldProvider>();

            var field = (Field) Activator.CreateInstance(fieldProvider.GetFieldType(type));

            return field.IndexedValue(value);

            
        }
    }

   
}