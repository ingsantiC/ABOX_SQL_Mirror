namespace Adapting.Document.Domain.FiscalClosure
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot("cierrefiscal", Namespace = "", IsNullable = false)]
    public class FiscalClosure
    {
        [XmlElement("info")]
        public FiscalClosureInfo Info { get; set; }

        [XmlArray("facturas")]
        [XmlArrayItem("factura", IsNullable = false)]
        public Invoice[] Invoices { get; set; }
    }

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class FiscalClosureInfo
    {
        [XmlElement("fechaCierre")]
        public DateTime ClosureDate { get; set; }

        [XmlArray("carpetas")]
        [XmlArrayItem("carpeta", IsNullable = false)]
        public string[] Folders { get; set; }

        [XmlElement("certificado")]
        public string Certificate { get; set; }

        [XmlElement("fechaInicio")]
        public DateTime PeriodStart { get; set; }

        [XmlElement("fechaFin")]
        public DateTime PeriodEnd { get; set; }
    }

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class Invoice
    {
        [XmlElement("descripcion")]
        public string Description { get; set; }

        [XmlElement("datosFiscales")]
        public FiscalData FiscalData { get; set; }

        [XmlElement("link", DataType = "anyURI")]
        public string Link { get; set; }

        [XmlElement("hash")]
        public string Hash { get; set; }

        [XmlAttribute("titulo")]
        public string Title { get; set; }

        [XmlAttribute("idDocumento")]
        public string DocumentId { get; set; }

        [XmlAttribute("codigo")]
        public string Code { get; set; }
    }

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class FiscalData
    {
        [XmlElement("numFactura")]
        public string InvoiceNumber { get; set; }

        [XmlElement("fechaExpedicion")]
        public DateTime ExpeditionDate { get; set; }

        [XmlElement("razonSocialEmisor")]
        public string IssuerName { get; set; }

        [XmlElement("razonSocialReceptor")]
        public string ReceiverName { get; set; }

        [XmlElement("nifEmisor")]
        public string IssuerId { get; set; }

        [XmlElement("nifReceptor")]
        public string ReceiverId { get; set; }

        [XmlElement("domicilioEmisor")]
        public string IssuerAddress { get; set; }

        [XmlElement("domicilioReceptor")]
        public string ReceiverAddress { get; set; }

        [XmlElement("fechaPrestacionServicio")]
        public DateTime IssueDate { get; set; }

        [XmlElement("baseImponible")]
        public decimal TaxBase { get; set; }

        [XmlElement("descripcionOperacion")]
        public string OperationDescription { get; set; }

        [XmlElement("tipoImpositivo")]
        public string TipoImpositivo { get; set; }

        [XmlElement("cuotaTributaria")]
        public decimal CuotaTributaria { get; set; }

        [XmlElement("fechaContabilizacion")]
        public DateTime AccountingDate { get; set; }
    }

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public enum TipoImpositivo
    {
        [XmlEnum("0%")]
        Nulo,

        [XmlEnum("4%")]
        Iva4,

        [XmlEnum("7%")]
        Iva7,

        [XmlEnum("8%")]
        Iva8,

        [XmlEnum("16%")]
        Iva16,

        [XmlEnum("18%")]
        Iva18
    }
}