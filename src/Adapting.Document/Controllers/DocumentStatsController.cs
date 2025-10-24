namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.UI.DataVisualization.Charting;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models;
    using Network.Models.Contents;
    using Services;
    using Core.Web.Extensions;
    using FileResult = Network.Models.FileResult;

    [Area("Document")]
    [IsProtected]
    [ValidateInput(false)]
    public class DocumentStatsController : Controller
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }

        public ActionResult HomeStats()
        {
            var model = new DocumentStatsViewModel();

            // Documentos
            var documents = DocumentService.FindAllDocuments();

            model.Last7DaysDocuments = documents.Where(x => x.DateCreated > DateTime.Now.AddDays(-7)).Count();

            model.Last30DaysDocuments = documents.Where(x => x.DateCreated > DateTime.Now.AddDays(-30)).Count();

            model.TotalDocuments = documents.Count();

            // Expedientes
            var caseFolders = DocumentService.FindAllCaseFolders();

            model.Last7DaysCaseFolders = caseFolders.Where(x => x.DateCreated > DateTime.Now.AddDays(-7)).Count();

            model.Last30DaysCaseFolders = caseFolders.Where(x => x.DateCreated > DateTime.Now.AddDays(-30)).Count();

            model.TotalCaseFolders = caseFolders.Count();

            // Tipos documentales
            var documentTypes = DocumentService.FindAllDocumentTypes();

            model.Last7DaysDocumentTypes = documentTypes.Where(x => x.DateCreated > DateTime.Now.AddDays(-7)).Count();

            model.Last30DaysDocumentTypes = documentTypes.Where(x => x.DateCreated > DateTime.Now.AddDays(-30)).Count();

            model.TotalDocumentTypes = documentTypes.Count();

            return View("HomeStats", model);
        }



        /// <summary>
        /// Muestra una gráfica con el espacio en disco ocupado por los documentos
        /// </summary>
        /// <returns></returns>
        public FileResult HardDiskSpace()
        {
            /************** DRAW CHART *******************/
            var chart1 = new Chart
            {
                Width = 425,
                Height = 150,
                RenderType = RenderType.ImageTag,
                Palette = ChartColorPalette.BrightPastel
            };
            
            chart1.ChartAreas.Add("Default");
            chart1.ChartAreas["Default"].Area3DStyle.Enable3D = true;             

            chart1.Series.Add("Default");
            chart1.Series["Default"].ChartType = SeriesChartType.Pie;
            // Set labels style
            chart1.Series["Default"]["PieLabelStyle"] = "Outside"; // Etiquetas fuera de la tarta             
            chart1.Series["Default"]["DrawingStyle"] = "SoftEdge";            


            /*************** GET CHART DATA ******************/
            long freeSpace = 0;
            long totalSize = 0;
            long repositorySize = 0;

            var repository = RepositoryService.GetRepository(DocumentModule.DocumentRepository);

            if (!repository.IsUnc)
            {
                repositorySize = repository.RepositorySize();

                var letter = RepositoryService.GetRepository(FileRepository.DataRepository).RootPath.Substring(0, 1);

                freeSpace = HardDiskHelper.GetDiskFreeSpace(letter);
                totalSize = HardDiskHelper.GetDiskSize(letter);                 
            }


            var notFreeSpace = totalSize - freeSpace;
            
            var data = new Dictionary<string, long>()
                           {
                               {this.Resource("Document, Documents") + " (" + repositorySize.ParseFileSize() + ")", repositorySize },
                               {this.Resource("Core, Rest") + " (" + (notFreeSpace - repositorySize).ParseFileSize() + ")", notFreeSpace - repositorySize},
                               {this.Resource("Core, Free") + " (" + freeSpace.ParseFileSize() + ")", freeSpace }
                           };

            foreach (var item in data)
            {
                chart1.Series["Default"].Points.AddXY(item.Key, item.Value); 
            }

            chart1.Series["Default"].Points[0]["Exploded"] = "true";

            /*********** RENDER IMAGE ********************/
            var imageStream = new MemoryStream();
            chart1.SaveImage(imageStream, ChartImageFormat.Png);

            return new FileResult("document_stats.png", "image/png", imageStream.ToArray(), new Dictionary<string, string>() { {"Cache-Control", "no-cache"} });
        }

        protected IList<RelatedActionsGroup> GetListRelatedActions()
        {
            var relatedActions = new List<RelatedAction>
                       {
                           new RelatedAction("Core, Print", "Document, Document", "Documents", "List", string.Format("?{0}&format={1}", this.Request.QueryString, ListFormat.Print), "rel=\"external\"","print"),
                           new RelatedAction("Core, ExportPdf", "Document, Document", "Documents", "List", "?"+this.Request.QueryString +"&format="+ListFormat.Pdf,  "rel=\"external\"","exportpdf"),
                           new RelatedAction("Core, ExportXml", "Document, Document", "Documents", "List", "?"+this.Request.QueryString +"&format="+ListFormat.Xml,  "rel=\"external\"","exportxml"),
                           new RelatedAction("Core, ExportCsv", "Document, Document", "Documents", "List", "?"+this.Request.QueryString +"&format="+ListFormat.Csv,  "rel=\"external\"","exportcsv"),
                           
                       };

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };
        }

        protected IViewFilter<StaticContentLog> BindFilter()
        {
            var filter = new StaticContentStatsFilter();

            UpdateModel(filter);            

            return filter;
        }

        public ActionResult ShowStatistics(DocumentStatsListViewModel model)
        {

            model.RelatedActions = this.GetListRelatedActions();
            
            model.PageInfo = new PageInfo(){ Title = "Informes estadísticos"};
            
            model.ListInfo = new ListInfo(){ Page = 1, PageSize = GlobalSettings.Current.PageSize};

            model.Items = ContentService.FindAllContentLogs();

            model.Entities = GetEntities(model.Entity);

            model.Filter = BindFilter();

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.Items = model.Filter.Apply(model.Items);
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            return View("Statistics", model);
        }

        
        public SelectList GetEntities(string selected)
        {
            var entities = new List<string>(){ "Document" };

            var entityTranslations = new Dictionary<string, string>();
            foreach (var entity in entities)
            {
                entityTranslations.Add(entity, this.Resource("Core, " + entity));
            }

            return new SelectList(entityTranslations.OrderBy("Value"), "Key", "Value", selected);
        }
    }
}
