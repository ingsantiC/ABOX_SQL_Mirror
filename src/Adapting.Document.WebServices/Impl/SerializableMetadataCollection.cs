namespace Adapting.Document.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Core.Metadata;
    using Core.Web.Metadata;
    using Domain;

    /// <summary>
    /// Serializador de una colección de metadatos
    /// </summary>
    [Serializable]
    [XmlRoot("dsDocument")]
    public class SerializableMetadataCollection
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("CamposVariables")]
        public List<SerializableCustomField> CustomFields { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("Secciones")]
        public List<SerializableSection> Sections { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("ElementosLista")]
        public List<SerializableListElement> ListElements { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static SerializableMetadataCollection BuildFromType(DocumentType type)
        {
            var collection = new SerializableMetadataCollection
                                 {
                                     CustomFields = new List<SerializableCustomField>(),
                                     Sections = new List<SerializableSection>(),
                                     ListElements = new List<SerializableListElement>()
                                 };

            foreach (var schema in type.Schemas)
            {
                collection.Sections.Add(SerializableSection.BuildFromSchema(schema));

                foreach (var field in schema.Fields)
                {
                    collection.CustomFields.Add(SerializableCustomField.BuildFromField(field));

                    var listField = field as ListField;

                    if (listField != null)
                    {
                        collection.ListElements.Add(SerializableListElement.BuildFromListElements(listField.ListElements));

                        continue;
                    }

                    var masterListfield = field as MasterListField;

                    if (masterListfield != null)
                    {
                        collection.ListElements.Add(SerializableListElement.BuildFromListElements(masterListfield.MasterList.ListElements));

                        continue;
                    }
                }
            }

            return collection;
        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableCustomField
        {
            private static readonly IDictionary<string, int> FieldFormatMap =
                new Dictionary<string, int>
                    {
                        {FieldType.Memo, 1},
                        {FieldType.Int, 2},
                        {FieldType.Decimal, 3},
                        {FieldType.Boolean, 4},
                        {FieldType.List, 5}, /* Se repite */
                        {FieldType.MasterList, 5},
                        {FieldType.Image, 6},
                        {FieldType.File, 7},
                        {FieldType.String, 8},
                        {FieldType.Video, 9},
                        {FieldType.Flash, 10},
                        {FieldType.Url, 11},
                        {FieldType.Email, 12},
                        {FieldType.Date, 13}
                    };

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("idseccion")]
            public string SectionId { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("idcampo")]
            public string FieldId { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("formato")]
            public int Format { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("campo")]
            public string Name { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="field"></param>
            /// <returns></returns>
            public static SerializableCustomField BuildFromField(Field field)
            {
                return new SerializableCustomField
                {
                    SectionId = field.Schema.Id.ToString(),
                    FieldId = field.Id.ToString(),
                    Format = FieldFormatMap[field.Type],
                    Name = field.Name.ToString()
                };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableSection
        {
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("idseccion")]
            public string SectionId { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("idtipo")]
            public string TypeId { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("seccion")]
            public string Name { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="schema"></param>
            /// <returns></returns>
            public static SerializableSection BuildFromSchema(Schema schema)
            {
                return new SerializableSection
                {
                    SectionId = schema.Id.ToString(),
                    // TODO :: Antes solamente había uno, por lo que devuelvo uno, no se usa este dato
                    TypeId = schema.Types[0].Id.ToString(),
                    Name = schema.Name.ToString()
                };
            }
        }

        /// <summary>
        /// Renderiza los metadatos de tipo lista
        /// </summary>
        [Serializable]
        public class SerializableListElement
        {
            /// <summary>
            /// Id del campo
            /// </summary>
            [XmlAttribute("idcampo")]
            public string FieldId { get; set; }

            /// <summary>
            /// Listado de elementos
            /// </summary>
            [XmlElement("elemento")]
            public List<SerializableListElementElement> ListElements { get; set; }

            /// <summary>
            /// Construye los metadatos a partir de la lista
            /// </summary>
            /// <param name="listElements">Lista</param>
            /// <returns></returns>
            public static SerializableListElement BuildFromListElements(IEnumerable<ListElement> listElements)
            {
                var list = new SerializableListElement
                               {
                                   ListElements = new List<SerializableListElementElement>()
                               };

                foreach (var element in listElements)
                {
                    list.ListElements.Add(SerializableListElementElement.BuldFromListElement(element));
                }

                return list;
            }

            /// <summary>
            /// Construye los metadatos a partir de la lista
            /// </summary>
            /// <param name="listElements">Lista</param>
            /// <returns></returns>
            public static SerializableListElement BuildFromListElements(IEnumerable<MasterListElement> listElements)
            {
                var list = new SerializableListElement
                {
                    ListElements = new List<SerializableListElementElement>()
                };

                foreach (var element in listElements)
                {
                    list.ListElements.Add(SerializableListElementElement.BuldFromListElement(element));
                }

                return list;
            }

            /// <summary>
            /// Serializa un metadato
            /// </summary>
            [Serializable]
            public class SerializableListElementElement
            {
                /// <summary>
                /// Id
                /// </summary>
                [XmlAttribute("id")]
                public string Id { get; set; }

                /// <summary>
                /// Valor
                /// </summary>
                [XmlText]
                public string Value { get; set; }

                /// <summary>
                /// 
                /// </summary>
                /// <param name="element"></param>
                /// <returns></returns>
                public static SerializableListElementElement BuldFromListElement(ListElement element)
                {
                    return new SerializableListElementElement
                               {
                                   Id = element.Id.ToString(),
                                   Value = element.Value.ToString()
                               };
                }

                /// <summary>
                /// 
                /// </summary>
                /// <param name="element"></param>
                /// <returns></returns>
                public static SerializableListElementElement BuldFromListElement(MasterListElement element)
                {
                    return new SerializableListElementElement
                    {
                        Id = element.Id.ToString(),
                        Value = element.Value.ToString()
                    };
                }
            }
        }
    }
}
