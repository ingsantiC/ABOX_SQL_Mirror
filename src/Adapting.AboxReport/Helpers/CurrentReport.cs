using Adapting.AboxReport.Models;

namespace Adapting.AboxReport.Helpers
{
    using System;
    using System.Collections.Generic;
    using Domain;

    public class CurrentReport
    {
        public List<ObjectWithProperties> Report {
            get
            {
                return Preview != null ? new List<ObjectWithProperties>(Preview.Items) : null;
            }
        }
        public ListStaticContentViewModel Preview { get; set; }
        public AboxReport AboxReport { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime LastUpdate { get; set; }
        public bool IsExecuting { get; set; }
        public int WorkTotal { get; set; }
        public int WorkCurrent { get; set; }
        public int GroupWorkCurrent { get; set; }
        public string Author { get; set; }
        public bool Automatic { get; set; }

        public bool Starting;
        public bool SearchContents;
        public bool LoadingWorkflow;
        public bool LoadingContents;
        public bool SortingContents;
        public bool LoadingWorkflowStates;
        public bool GroupingContents;
        public bool LoadingActions;
        public bool SavingReport;

        public bool IsInMemory;
        public bool IsDeleting;

        public CurrentReport()
        {
            Preview = null;
            AboxReport = new AboxReport();
            IsExecuting = false;
            DateCreated = DateTime.Now;
            LastUpdate = DateTime.Now;

            Starting = false;
            SearchContents = false;
            LoadingWorkflow = false;
            LoadingContents = false;
            SortingContents = false;
            GroupingContents = false;
            LoadingActions = false;
            SavingReport = false;
            LoadingWorkflowStates = true;

            IsInMemory = true;
            IsDeleting = false;
        }

        public CurrentReport CloneForViewList(AboxReport ar)
        {
            var aReport = ar ?? AboxReport;

            return new CurrentReport
            {
                Preview = null,
                AboxReport = aReport,
                DateCreated = DateCreated,
                LastUpdate = LastUpdate,
                IsExecuting = IsExecuting,
                WorkTotal = WorkTotal,
                WorkCurrent = WorkCurrent,
                GroupWorkCurrent = GroupWorkCurrent,
                Starting = Starting,
                SearchContents = SearchContents,
                LoadingWorkflow = LoadingWorkflow,
                LoadingContents = LoadingContents,
                SortingContents = SortingContents,
                LoadingWorkflowStates = LoadingWorkflowStates,
                GroupingContents = GroupingContents,
                LoadingActions = LoadingContents,
                SavingReport = SavingReport
            };
        }

        public string GetStateText()
        {
            if (!IsInMemory) return "Reporte no ejecutado.";
            if (!IsExecuting) return "Reporte generado el " + DateCreated.ToString("g") + ".";
            if (IsDeleting) return "Cancelando reporte...";
            if (!Starting) return "1/8 Iniciando...";
            if (!SearchContents) return "2/8 Buscando contenidos...";
            if (!LoadingWorkflow) return "3/8 Cargando estados...";
            if (!LoadingContents) return "4/8 Cargando contenidos... " + WorkCurrent + "/" + WorkTotal;
            if (!SortingContents) return "5/8 Ordenando contenidos...";
            if (!LoadingWorkflowStates) return "6/8 Agrupando por estados... " + GroupWorkCurrent + "/" + WorkTotal;
            if (!GroupingContents) return "6/8 Agrupando contenidos... Finalizando";
            if (!LoadingActions) return "7/8 Cargando acciones...";
            if (!SavingReport) return "8/8 Guardando reporte...";
            return "Indeterminado";
        }

        public void UpdateDatetime()
        {
            this.LastUpdate = DateTime.Now;
        }

        public bool IsOutOfDate()
        {
            //Lo ultimo no es correcto de hacer pero se hace para que no se borre si esta agrupando
            return IsExecuting && (DateTime.Now.Subtract(this.LastUpdate).TotalMinutes > 15);
        }
    }
}