namespace Adapting.Network.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Xml.Serialization;
    using Core.Metadata;

    [Serializable]
    [XmlRoot("metadata")]
    public class FieldSerializerList
    {
        [XmlElement("field")]
        public List<FieldSerializer> Fields { get; set; }

        public static FieldSerializerList BuildFromFieldList(IQueryable<Field> fields)
        {
            var list = new FieldSerializerList
            {
                Fields = new List<FieldSerializer>()
            };

            foreach (var field in fields)
            {
                if (field != null)
                {
                    list.Fields.Add(FieldSerializer.BuildFromField(field));
                }
            }

            return list.Fields.Count == 0 ? null : list;
        }
    }

    [Serializable]
    public class FieldSerializer
    {
        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("code")]
        public string Code { get; set; }

        [XmlElement("format")]
        public string Format { get; set; }

        [XmlElement("position")]
        public string Position { get; set; }

        [XmlElement("schemaCode")]
        public string SchemaCode { get; set; }

        [XmlElement("schemaName")]
        public string SchemaName { get; set; }

        [XmlElement("schemaEntity")]
        public string SchemaEntity { get; set; }

        public static FieldSerializer BuildFromField(Field field)
        {
            if (field?.Schema == null || field.Schema.Code.ToLower().Contains("aboxreport"))
            {
                return null;
            }

            return new FieldSerializer()
            {
                Name = field.Name.SingleString,
                Code = field.Code,
                Format = field.Type,
                Position = field.Position.ToString(CultureInfo.InvariantCulture),
                SchemaCode = field.Schema.Code,
                SchemaName = field.Schema.Name.SingleString,
                SchemaEntity = field.Schema.Entity
            };
        }
    }
}
