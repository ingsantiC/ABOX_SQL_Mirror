namespace Adapting.AboxReport.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Text;
    using System.Xml.Serialization;
    using Adapting.AboxReport.Domain;
    /// <summary>
    /// Representa un conjunto de informes para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlAboxReportSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("aboxreport")]
        public List<XmlReportSerializer> AboxReport { get; set; }
    }

    /// <summary>
    /// Representa las propiedades de un informe para importaciones
    /// </summary>
    [Serializable]
    public class XmlReportSerializer
    {
        [XmlElement("Id")]
        public string Id { get; set; }

        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("CheckPermissions")]
        public bool CheckPermissions { get; set; }

        [XmlElement("AllowSelection")]
        public bool AllowSelection { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("SavedSearch")]
        public string SavedSearch { get; set; }

        [XmlElement("AboxReportType")]
        public string AboxReportType { get; set; }

        [XmlElement("DocumentType")]
        public string DocumentType { get; set; }

        [XmlElement("AboxReportCategory")]
        public string AboxReportCategory { get; set; }

        [XmlElement("AutomaticGenerate")]
        public bool AutomaticGenerate { get; set; }

        [XmlElement("DayWeek")]
        public string DayWeek { get; set; }

        [XmlElement("DayMonth")]
        public string DayMonth { get; set; }

        [XmlElement("TypeAnnex")]
        public string TypeAnnex { get; set; }

        [XmlElement("EditSearch")]
        public bool EditSearch { get; set; }
    }
}
