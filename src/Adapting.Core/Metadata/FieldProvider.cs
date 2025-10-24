namespace Adapting.Core.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;


    [Provider]
    public class FieldProvider : IProvider
    {
        [ImportMany]
        public IEnumerable<Lazy<Field, IFieldImplMetadata>> Fields { get; set; }

        public Type GetFieldType(string fieldType)
        {
            var field = (from f in Fields where f.Metadata.FieldType == fieldType select f.Value).FirstOrDefault();

            return field.GetType();
        }

        public bool IsSearchableField(string fieldType)
        {
            var field = (from f in Fields where f.Metadata.FieldType == fieldType select f).FirstOrDefault();

            if (field==null)
            {
                throw new ArgumentOutOfRangeException(nameof(fieldType), string.Format("No se ha registrado un tipo de metadato con el tipo {0}",fieldType));
            }

            return field.Metadata.Searchable;
        }

        public IEnumerable<string> FindAllFieldTypes()
        {
            var fieldTypes = new List<string>();

            foreach (var field in Fields)
            {
                fieldTypes.Add(field.Metadata.FieldType);
            }

            return fieldTypes;
        }
    }
}
