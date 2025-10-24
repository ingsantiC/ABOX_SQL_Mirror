namespace Adapting.AboxReport.Domain
{
    using Common.Attributes;
    using System;
    using System.Collections.Generic;
    using Common;
    using Core.Contents;
    using Core.Search;
    using Document.Domain;

    [RegistryEntity(IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    public class AboxReport : PersistentObjectWithTypedId<Guid>, IReportCommon
    {
        public AboxReport()
        {
            SavedSearch = new SavedSearch();
            AboxReportType = new AboxReportType();
            RowsOrder = new List<RowOrder>();

            Columns = new Dictionary<string, string>();
            Groups = new List<string>();
            GroupColumn = null;

            GroupsList = new List<ReportGroup>();
            ObjectWithProperties = new List<ObjectWithProperties>();
            Contents = new object();
        }

        public virtual string Code { get; set; }
        public virtual string Name { get; set; }
        public virtual SavedSearch SavedSearch { get; set; }
        public virtual AboxReportType AboxReportType { get; set; }
        public virtual List<RowOrder> RowsOrder { get; set; }
        public virtual string Description { get; set; }

        //Editar búsqueda antes de mostrar informe
        public virtual bool EditSearch { get; set; }

        public virtual Dictionary<string, string> Columns { get; set; }
        public virtual List<string> Groups { get; set; }
        public virtual string GroupColumn { get; set; }

        public virtual List<ReportGroup> GroupsList { get; set; }

        public virtual DocumentType DocumentType { get; set; }

        public virtual int ContentAmount { get; set; }
        public virtual DateTime MinDate { get; set; }
        public virtual DateTime MaxDate { get; set; }

        public virtual List<ObjectWithProperties> ObjectWithProperties { get; set; }
        public virtual object Contents { get; set; }

        public virtual bool CheckPermissions { get; set; }
        public virtual bool AllowSelection { get; set; }
        public virtual bool AutomaticGenerate { get; set; }

        //dias de la semana (lunes,martes...) donde 1 es lunes y domingo 7 (automatizmo) separados por (,)
        public virtual string DayWeek { get; set; }
        //dias del mes separador por (,)
        public virtual string DayMonth { get; set; }
        //tipo de anexo al generar informe automatico
        public virtual string TypeAnnex { get; set; }

        public virtual AboxReportCategory AboxReportCategory { get; set; }

        public virtual bool ShowDocVersion { get; set; }
    }
}
