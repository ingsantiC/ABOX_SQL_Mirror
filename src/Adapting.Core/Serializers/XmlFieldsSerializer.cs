namespace Adapting.Core.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using System.Diagnostics.CodeAnalysis;
    using System.Threading;
    using Common.Culture;
    using Metadata;

    /// <summary>
    /// Representa un conjunto de metadatos para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlFieldsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("field")]
        public List<XmlFieldSerializer> Fields { get; set; }
    }
    
    /// <summary>
    /// Representa las propiedades básicas de un metadato para importaciones
    /// </summary>
    [Serializable]
    public class XmlFieldSerializer
    {
        [XmlElement("RawDefaultValue")]
        public string RawDefaultValue { get; set; }

        [XmlElement("RawMinValue")]
        public string RawMinValue { get; set; }

        [XmlElement("RawMaxValue")]
        public string RawMaxValue { get; set; }

        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("Type")]
        public string Type { get; set; }

        [XmlElement("Compulsory")]
        public string Compulsory { get; set; }

        [XmlElement("Searchable")]
        public string Searchable { get; set; }

        [XmlElement("Featured")]
        public string Featured { get; set; }

        [XmlElement("Compressible")]
        public string Compressible { get; set; }

        [XmlElement("Position")]
        public int Position { get; set; }

        [XmlElement("Schema")]
        public string Schema { get; set; }

        [XmlElement("ViewRoles")]
        public string ViewRoles { get; set; }

        [XmlElement("EditRoles")]
        public string EditRoles { get; set; }

        [XmlElement("ShowChildLists")]
        public string ShowChildLists { get; set; }

        [XmlElement("DateCreated")]
        public string DateCreated { get; set; }

        [XmlElement("DateModified")]
        public string DateModified { get; set; }

        [XmlElement("MasterList")]
        public string MasterList { get; set; }

        [XmlElement("ListElements")]
        public string ListElements { get; set; }

        /// <summary>
        /// Obtiene un metadato a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public Field GetField(Field field)
        {
            field.Code = Code.Replace(" ", "");
            field.Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, Name ?? string.Empty);
            field.Description = new CultureString(Thread.CurrentThread.CurrentCulture.Name, Description);
            field.Position = Position;
            field.DateCreated = DateTime.Now;
            field.Compulsory = false;
            field.Searchable = false;
            field.Featured = false;
            field.ShowChildLists = false;

            return field;
        }
    }

}
