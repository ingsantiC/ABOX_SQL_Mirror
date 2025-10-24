using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Archivo.Services.PdfGenerators;
using Adapting.Archivo.Workflow;
using Adapting.Common.Attributes;
using Adapting.Common.Culture;
using Adapting.Common.Exceptions;
using Adapting.Common.Interfaces;
using Adapting.Common.Serializers;
using Adapting.Common.Util;
using Adapting.Core.Application;
using Adapting.Core.Contents;
using Adapting.Core.Creators;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.ActionResults;
using Adapting.Core.Web.Attributes;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Helpers;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Settings;
using Adapting.Core.Workflow;
using Adapting.Document.Services;
using Adapting.Network.Controllers;
using Adapting.Network.Helpers.Parsers;
using Adapting.Network.Models;
using Microsoft.AspNet.SignalR;
using Microsoft.Practices.ServiceLocation;
using MvcContrib.Pagination;
using NHibernate;
using Newtonsoft.Json;

namespace Adapting.Archivo.Controllers
{
    using Adapting.Common.NH;
    using Adapting.Document.Domain;
    using Adapting.Document.Domain.Compress;
    using Adapting.Document.Models;
    using Adapting.Network.Services;
    using NHibernate.Criterion;
    using Syncfusion.JavaScript;
    using Syncfusion.JavaScript.DataSources;
    using System.Configuration;
    using System.Text;
    using System.Xml;
    using System.Xml.Serialization;
    using static Adapting.Document.Controllers.CompressController;

    [Area("Archivo")]
    [ManagesEntity("Container")]
    [HandlePathTooLong("Error", Order = 3)]
    public class ContainersController :
        CommonController<Container, Guid, ContainerListViewModel, ContainerFormViewModel>
    {
        public IServiceService ServiceService { get; set; }
        public IArchivoService Archivoservice { get; set; }
        public IAuditService AuditService { get; set; }
        public IContentService ContentService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentsService { get; set; }
        public IAuthorizationService authorizationService { get; set; }
        public ISearchService searchService { get; set; }

        private ICompressService _CompressService;
        private ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        private ICustomFieldService _FieldService;

        private ICustomFieldService FieldService
        {
            get { return _FieldService ?? (_FieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); }
        }

        private IDocumentStatisticsService _DocumentsStatsService;
        private IDocumentStatisticsService DocumentsStatsService
        {
            get { return _DocumentsStatsService ?? (_DocumentsStatsService = ServiceLocator.Current.GetInstance<IDocumentStatisticsService>()); }
        }

        private static readonly string DATADASHBOARD = @"data\config\Dashboard";
        private static readonly string ROUTDASHBOARD = AppDomain.CurrentDomain.BaseDirectory + DATADASHBOARD;
        private static readonly string FILEACCESSLOG = ROUTDASHBOARD + "/AccessLog.config";
        private static readonly string FILECONTAINER = ROUTDASHBOARD + "/Containers.config";

        private XmlDocument XmlConfig { get; set; }


        /// <summary>
        /// Destruir Contenedor
        /// </summary>
        /// <param name="model">El Id del Contenedor a borrar definitivamente</param>
        /// <param name="message"></param>
        /// <param name="messageType"></param>
        /// <returns>El explorador con los contenedores actuales</returns>
        protected override bool OnMultipleDelete(ContainerListViewModel model, ref string message, ref string messageType)
        {
            var containers = model.Items;
            foreach (var container in containers)
            {
                try
                {
                    if(((ContainerType)container.EntityType).Name.SingleString.ToLower() == "caja")
                    {
                        container.Parent.OcupationML -= container.CapacityML;
                        container.Parent.AvailableML += container.CapacityML;
                        container.Parent.OcupationElem -= 1;
                        container.Parent.AvailableElem += 1;
                    }
                    else if(((ContainerType)container.EntityType).LinearMeters)
                    {
                        if (((ContainerType)container.Parent.EntityType).LinearMeters)
                        {
                            container.Parent.OcupationML -= container.CapacityML;
                            container.Parent.AvailableML += container.CapacityML;
                        }
                        else
                        {
                            container.Parent.OcupationElem-= 1;
                            container.Parent.AvailableElem += 1;
                        }
                        container.Parent.RegistrationDate = DateTime.Now.ToString();
                    }
                    else
                    {
                        container.Parent.OcupationElem -= 1;
                        container.Parent.AvailableElem += 1;
                        container.Parent.RegistrationDate = DateTime.Now.ToString();
                    }
                    Archivoservice.DeleteContainerWithChildren(container);
                }
                catch (OperationNotPossibleException ex)
                {
                    TempData[MessageType.Error] = ex.Message;
                }
            }
            return false;
        }

        /// <summary>
        /// Desasociar documentos que se encuentren en un contenedor,
        /// se pueden seleccionar varios documentos
        /// </summary>
        /// <param name="model">El Contenedor al que se le van a desasociar los documentos</param>
        /// <returns>El contenedor actualizado</returns>
        [RequiresPermission("View")]
        public ActionResult RemoveDocument(ContainerListViewModel model)
        {
            var Documentselected = new List<Document>();

            Documentselected.BindCheckBoxList("ids_check", this.ValueProvider, x => this.DocumentService.GetDocument(x), this);
            var currentcontainer = (Container)model.CurrentContainer;
            var cantActualDocs = currentcontainer.Documents.Count();
            currentcontainer = Archivoservice.DeleteRelationsContainer(currentcontainer, Documentselected, true);
            if (currentcontainer.Documents.Count() == cantActualDocs - Documentselected.Count())
                TempData[MessageType.Success] = "Los documentos han sido borrados del contenedor";
            else
            {
                var noBorrados = currentcontainer.Documents.Intersect(Documentselected).ToList();
                var names = noBorrados.Aggregate("", (current, noBorrado) => current + (noBorrado.Name + ", "));
                TempData[MessageType.Warning] = "Los sgtes documentos no fueron borrados por estar prestados: " + names;
            }


            return RedirectToAction("Explore", "Containers", new { area = "Archivo", Id = currentcontainer.Code });
        }

        [RequiresPermission("View")]
        public ActionResult RemoveCaseFolder(ContainerListViewModel model)
        {
            var caseFoldersSelected = new List<ArchiveViewerEntity>();
            var currentcontainer = (Container)model.CurrentContainer;

            var sourceCaseFolders = this.GetCaseFolderActiveAndInactive(currentcontainer.CaseFolders, currentcontainer.FoldersCompressed);

            caseFoldersSelected.BindCheckBoxList("ids_check", this.ValueProvider, x => sourceCaseFolders.FirstOrDefault(f => f.Id == x), this);

            var cantActualExps = sourceCaseFolders.Count();
            // update object
            currentcontainer = Archivoservice.DeleteRelationsContainer(currentcontainer, caseFoldersSelected, true);

            foreach (var item in caseFoldersSelected.Where(x => x.IsInactive))
            {
                var fInactive = CompressService.GetFolderCompressed(item.Id);
                currentcontainer.FoldersCompressed.Remove(fInactive);
            }

            sourceCaseFolders = this.GetCaseFolderActiveAndInactive(currentcontainer.CaseFolders, currentcontainer.FoldersCompressed);

            if (sourceCaseFolders.Count() == cantActualExps - caseFoldersSelected.Count())
                TempData[MessageType.Success] = "Los expedientes han sido borrados del contenedor";
            else
            {
                var noBorrados = currentcontainer.CaseFolders.Intersect(caseFoldersSelected.Where(x => !x.IsInactive).Select(x => DocumentService.GetCaseFolder(x.Id))).ToList();
                var noBorradosInactive = currentcontainer.FoldersCompressed.Intersect(caseFoldersSelected.Where(x => x.IsInactive).Select(x => CompressService.GetFolderCompressed(x.Id))).ToList();

                var names = noBorrados.Aggregate("", (current, noBorrado) => current + (noBorrado.Name + ", "));
                names += noBorradosInactive.Aggregate("", (current, noBorrado) => current + (noBorrado.Name + ", "));

                TempData[MessageType.Warning] = "Los sgtes expedientes no fueron borrados por estar prestados: " + names;
            }


            return RedirectToAction("ListCaseFolders", "Containers", new { area = "Archivo", Id = currentcontainer.Code });
        }

        /// <summary>
        /// Desasociar todos los documentos que se encuentren en un contenedor, es decir
        /// dejar el contedor completamente vacio.
        /// </summary>
        /// <param name="model">el Id del Contenedor que se desea vaciar </param>
        /// <param name="message"></param>
        /// <returns>La vista donde muestra el explorador vacio</returns>
        [RequiresPermission("View")]
        public ActionResult ClearContainer(ContainerListViewModel model)
        {
            var containers = model.Items;
            var mensajeExito = "";
            var mensajeWarn = "";
            foreach (var container in containers)
            {
                var emptyContainer = Archivoservice.DeleteRelationsContainer(container, container.Documents.ToList(), true);
                Archivoservice.SaveContainer(emptyContainer, false);

                if (container.Documents.Count() == 0)
                    mensajeExito += "EL Contenedor " + container.Name + " ha sido vaciado";
                else
                {
                    var noBorrados = container.Documents.ToList();
                    var names = noBorrados.Aggregate("", (current, noBorrado) => current + (noBorrado.Name + ", "));
                    mensajeWarn += "Los sgtes documentos del contenedor <b>" + container.Name + "</b> no fueron borrados por estar prestados: " + names + "</br>";
                }


            }
            if (!mensajeExito.Equals("") && mensajeWarn.Equals("")) TempData[MessageType.Success] = mensajeExito;
            if (!mensajeWarn.Equals("")) TempData[MessageType.Warning] = mensajeWarn;

            return RedirectToAction("Explore", "Containers", new { area = "Archivo", Id = containers.FirstOrDefault().Parent.Code });
        }

        [RequiresPermission("View")]
        public ActionResult MoverA(ContainerListViewModel model)
        {
            if (model.DestinationContainer != null)
            {
                var capacidadRestantePadre =
                    Archivoservice.GetCapacidadContenedoresRestante((Container)model.DestinationContainer);

                if (capacidadRestantePadre >= model.Items.Count())
                {
                    //Comprobamos que el contenedor destino no esté cerrado
                    bool isClosed = ((Container)model.DestinationContainer).IsClosed;

                    //Comprobamos que el contenedor destino no esté prestado.
                    var isBorrowed = ServiceService.IsContainerBorrowed((Container)model.DestinationContainer);

                    var codeDestino = model.DestinationContainer == Archivoservice.GetRootContainer()
                                          ? "0"
                                          : ((Container)model.DestinationContainer).EntityType.Code;
                    var organizacionPadre = ((Container)model.DestinationContainer).Organizations;
                    var almacenDestinationContainer = model.DestinationContainer.GetFieldValue("Cod.Archivo.Almacen");
                    var message = "";
                    if (!isClosed && !isBorrowed)
                    {
                        int numCajas = 0, numFolders = 0, numDocs = 0, numFolios = 0;
                        foreach (var container in model.Items)
                        {

                            var resultado = Archivoservice.MoveContainerToContainer(container,
                                                                                    (Container)
                                                                                    model.DestinationContainer,
                                                                                    codeDestino, organizacionPadre,
                                                                                    almacenDestinationContainer, false,
                                                                                    this, true);

                            if (!resultado.IsNullOrEmpty())
                            {
                                message = message + resultado + ";";
                            }
                            else
                            {
                                switch (container.EntityType.Code)
                                {
                                    case "05":
                                        numCajas++;
                                        numFolders += container.NFolders;
                                        numDocs += container.NDocs;
                                        numFolios += container.NFolios;
                                        break;
                                    case "06":
                                        numFolders++;
                                        numDocs += container.NDocs;
                                        numFolios += container.NFolios;
                                        break;
                                    default:
                                        numCajas += container.NCajas;
                                        numFolders += container.NFolders;
                                        numDocs += container.NDocs;
                                        numFolios += container.NFolios;
                                        break;
                                }
                            }

                        }

                        Archivoservice.RestarJerarquia(model.Items.First().Parent, numDocs, numFolios, numCajas,
                                                       numFolders);
                        Archivoservice.SumarJerarquia((Container)model.DestinationContainer, numDocs, numFolios,
                                                      numCajas, numFolders);

                        if (!message.IsNullOrEmpty()) TempData[MessageType.Error] = message;
                    }
                    if (isClosed)
                    {
                        TempData[MessageType.Error] = this.Resource("Messages, ClosedDestinationContainer",
                                                                    this.Resource("Archivo, Mover").ToLower(),
                                                                    model.DestinationContainer.Name);
                    }
                    if (isBorrowed)
                    {
                        TempData[MessageType.Error] = this.Resource("Archivo, InvalidDestContainerBorrowed",
                                                                    this.Resource("Archivo, Mover").ToLower());
                    }

                }
                else
                {
                    TempData[MessageType.Error] =
                        "Los contenedores no fueron movidos, el contenedor no tiene espacio para guardar los " +
                        model.Items.Count() + " contenedores seleccionados, actualmente solo tiene capacidad para " +
                        (capacidadRestantePadre) + " contenedores";

                }
            }
            else
            {
                TempData[MessageType.Error] = "Contenedor destino nulo. Debe seleccionar un contenedor.";
            }
            if (TempData[MessageType.Error] == null)
            {
                TempData[MessageType.Success] = this.Resource("Messages, MoveOK");
                return RedirectToAction("Explore", "Containers",
                                        new { area = "Archivo", Id = model.DestinationContainer.Code });
            }
            else
            {
                if (model.CurrentContainer != null) return RedirectToAction("Explore", "Containers", new { Id = model.CurrentContainer.Code });
                return RedirectToAction("List", "Containers");
            }
        }

        protected override void OnList(ContainerListViewModel model)
        {

            UpdateModel(model);
            model.RootContainer = Archivoservice.FindAllRootContainers();
            model.ListInfo.SetDefaults("DateCreated", true);



            if (model.ExternalGuids != null && model.ExternalGuids.Count() > 0)
            {
                model.Items = this.Archivoservice.FindAllContainers(model.ExternalGuids).List<Container>();
            }
            else
            {
                model.Items = Archivoservice.FindAllRootContainers();
            }

            if (model.Items == null)
            {
                model.Items = new List<Container>();
            }

            model.DropDownActions = GetDropDownActions();
            model.ButtonActions = GetButtonActions();
            model.PagedItems = new CustomPagination<Container>(model.Items, model.ListInfo.Page, model.ListInfo.PageSize, model.Items.Count());
        }

        protected override PageInfo GetListPageInfo(ContainerListViewModel model)
        {
            return new PageInfo
            {

                Title = string.Format("{0},{1}",
                                      this.Resource("Core, List"), "Container")

            };
        }

        protected override ActionResult GetListResult(ContainerListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "Documents", "DocumentName", "Reference", "Reason", "Children", "FieldValues", "Schemas", "Parent", "ParentContainer", "Contents", "ActionNames", "IsDraft", "Name", "AclEntries", "AclCacheHierarchies", "NDocs", "NFolders", "NCajas", "NFolios", "capacidadContenedores", "PorcetajeUso", "IsLabeled", "LabeledDate", "Language", "NoInheritPermissions", "Comments", "MetaTitle", "MetaDescription", "MetaKeyWords", "HasCachedAcl" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id", "Documents", "DocumentName", "Reference", "Reason", "Children", "FieldValues", "Schemas", "Parent", "ParentContainer", "Contents", "ActionNames", "IsDraft", "Name", "AclEntries", "AclCacheHierarchies", "NDocs", "NFolders", "NCajas", "NFolios", "capacidadContenedores", "PorcetajeUso", "IsLabeled", "LabeledDate", "Language", "NoInheritPermissions", "Comments", "MetaTitle", "MetaDescription", "MetaKeyWords", "HasCachedAcl" };

                return new XmlResult<Container>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, this.Resource("Archivo, Containers"), properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {

                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Archivo, Containers"), printProperties);
            }
            else
            {
                //ningun caso
            }

            return View("List", model);
        }

        protected override IViewFilter<Container> BindFilter()
        {
            var filter = new ContainerFilter();

            return filter;
        }

        public CatalogFilter BindFilterCatalogo()
        {
            var filter = new CatalogFilter();

            UpdateModel(filter);

            if (filter.DocumentFilter != null)
            {
                UpdateModel(filter.DocumentFilter);
                filter.DocumentFilter.AllTraslatedStates = WorkflowController.TraslateWorkflowStates(this, filter.DocumentFilter.AllStates);
            }

            if (filter.ContainerFilter != null)
            {
                UpdateModel(filter.ContainerFilter);
                filter.ContainerFilter.AllContainerTypes = Archivoservice.FindAllContainerTypes();

            }


            var states = new Dictionary<string, string>
                             {
                                 {"all", this.Resource("Core, AllStates")},
                                 {"documents", this.Resource("Document, Documents")},
                                 {"draft", this.Resource("Document, Draft")},
                                 {"record", this.Resource("Document, Record")},
                             };

            filter.States = new SelectList(states, "key", "value", filter.DocumentState);

            return filter;

        }
        [RequiresPermission("View")]
        public ActionResult ResetFilterCatalogo(string itemId, string searchIn, string actionToReturn)
        {
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            if (actionToReturn == "Explore")
            {
                var sessionFilterName = typeof(CatalogFilter).Name;

                session.SetValue(sessionFilterName, null);
            }


            return RedirectToAction(actionToReturn, new { Id = itemId, searchIn = searchIn });
        }


        public InformeFilter BindFilterInforme()
        {
            var filter = new InformeFilter();

            UpdateModel(filter);


            var bodegas = Archivoservice.FindAllContainers("01");
            filter.Bodegas = new Dictionary<string, string>();
            foreach (var bodega in bodegas)
            {
                filter.Bodegas.Add(bodega.Name, bodega.Code);
            }

            if (string.IsNullOrEmpty(filter.FechaInicial.ToString())) filter.FechaInicial = new DateTime(DateTime.Now.Year, 1, 1);
            if (string.IsNullOrEmpty(filter.FechaFinal.ToString())) filter.FechaFinal = DateTime.Now;

            return filter;

        }
        [RequiresPermission("View")]
        public ActionResult ResetFilterInforme(string itemId, string searchIn, string actionToReturn)
        {
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            if (actionToReturn == "Informe")
            {
                var sessionFilterName = typeof(InformeFilter).Name;

                session.SetValue(sessionFilterName, null);
            }


            return RedirectToAction(actionToReturn);
        }



        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>() { new ListAction("MultipleDelete", "Destruir", "Esta seguro de querer borrar?", new { Controller = "Containers" }) };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>
                                                        {
                                                            new ListAction("ClearContainer", "Vaciar",
                                                                        "Esta seguro de vaciar este contenedor?",
                                                                        new {Controller = "Containers"}),

                                                            new ListAction("MoverA", "Mover a",
                                                                        "Esta seguro de mover los elementos seleccionados?",
                                                                        new {Controller = "Containers"})
                                                        };
        }

        protected override IList<RelatedAction> GetListRightTabs(ContainerListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ContainerListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Container LoadItem(ContainerFormViewModel model)
        {
            if (!string.IsNullOrEmpty(model.Code) && model.Code != Guid.Empty.ToString())
            {
                var container = Archivoservice.GetContainer(model.Code);

                if (container == null)
                {
                    return null;
                }

                model.Id = container.Id;

                ModelState.SetModelValue("Id",
                                         new ValueProviderResult(container.Id, container.Id.ToString(),
                                                                 CultureInfo.CurrentCulture));

                return container;
            }
            return Archivoservice.GetContainer(model.Id);
        }

        protected override void LoadFormModelData(ContainerFormViewModel model)
        {
            var container = Archivoservice.GetContainer(model.Id);
            if (container != null)
            {
                if (!((ContainerType)container.EntityType).LinearMeters && ((ContainerType)container.EntityType).Name.SingleString.ToLower()!="caja")
                {
                    var Childrens = Archivoservice.GetChildren(container, typeof(Container));
                    double CapacityML = 0;
                    double OcupationML = 0;
                    double availableML = 0;
                    foreach (var children in Childrens)
                    {
                        if (((ContainerType)children.EntityType).LinearMeters)
                        {
                            CapacityML += children.CapacityML;
                            OcupationML += children.OcupationML;
                        }
                    }
                    availableML = CapacityML - OcupationML;
                    model.OcupationML = OcupationML.ToString();
                    model.CapacityML = CapacityML.ToString();
                    model.AvailableML = availableML.ToString();
                    if (container.EntityType.Name.SingleString.ToLower().Contains("raíz"))
                    {
                        model.OcupationElem = Childrens.Count.ToString();
                        model.CapacityElem= Childrens.Count.ToString();

                    }
                }
            }
            if (model.Item.Parent != null)
                model.AllContainerTypes = Archivoservice.FindContainerTypeHierchice(model.Item.Parent.EntityType.Code, "down", "");
            else
            {
                model.AllContainerTypes =
                    Archivoservice.FindAllContainerTypes().Where(x => x.Code != "RootContainerType").ToList();
            }

            var tipocontenedoresvalues = ArchivoSettings.Current.TipoArchivo;
            if (tipocontenedoresvalues != null)
            {
                var values = tipocontenedoresvalues.Split(',');
                if (values.Count() > 3)
                {
                    model.AllAlmacenes = new Dictionary<string, string>
                                     {
                                         {values[1], "AG (Archivo de Gestión)"},
                                         {values[2], "AC (Archivo Central)"},
                                         {values[3], "AH (Archivo Histórico)"},
                                         {values[0],"Otro"},

                                    };
                }

            }

            model.TypeBox = MasterListTypeofBox();

            model.Digitos = new Dictionary<int, string>()
                                {
                                    {2, "2"}, {3, "3"}, {4, "4"},
                                    {5, "5"}, {6, "6"}, {7, "7"},
                                    {8, "8"}, {9, "9"}, {10, "10"}
                                };


            if (model.AllContainerTypes.Count == 1 && model.Item.EntityType == null)
            {
                model.Item.EntityType = model.AllContainerTypes[0];
            }

            var result = ValueProvider.GetValue("parentId");

            if (result != null)
            {
                if (result.AttemptedValue.IsGuid())
                {
                    var parentTypeId = new Guid(result.AttemptedValue);

                    model.Item.Parent = Archivoservice.GetContainer(parentTypeId);
                    model.Item.ParentContainer = model.Item.Parent;

                    var codigoPadre = model.Item.Parent.Code.Replace(" ", "");
                    if (model.Item.SignaturaTopografica.Equals(">"))
                    {
                        model.Item.SignaturaTopografica = "";
                    }

                }
            }
            if (model.Item.EntityType != null && !model.IsNew())
            {

                if (model.Item.Code.Equals("RootContainer") || (model.Item.Parent.EntityType.Code.CompareTo(model.Item.EntityType.Code) < 0 || model.Item.Parent.EntityType.Code.Equals("RootContainerType")))
                {
                    if (model.Item.Code != null && model.Id == model.Item.Id)
                        model.Item.capacidadContenedores = Archivoservice.GetCapacidadContenedoresRestante(model.Item);
                }
                model.Item.PorcetajeUso = Archivoservice.GetCapacityContainerToArchive(model.Item, 0);
                Archivoservice.UpdateMetadataRessume(model.Item);
            }
            model.Cultures = GlobalSettings.Current.AvailableCultures;

            if (model.Item.Documents == null)
            {
                model.Item.Documents = new List<Document>();
            }
        }
        /// <summary>
        /// Total de documentos en el repositorio Document que no tienen un Documento relacionado
        /// </summary>
        /// <returns></returns>

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult ContainerbyTrayCount(string id,bool recicle)
        {
            try
            {
                var sb = new StringBuilder();
                Container item = Archivoservice.GetContainer(Guid.Parse(id));
                if (item!=null)
                {
                    if (!((ContainerType)item.EntityType).LinearMeters && ((ContainerType)item.EntityType).Name.SingleString.ToLower() != "caja")
                    {
                        double capacity = 0;
                        double ocupation = 0;
                        if (recicle)
                        {
                            item.RegistrationDate = DateTime.Now.ToString();
                            Archivoservice.SaveContainer(item, false);
                        }
                        ocupation = UpdateOcupationChindrensContainer(item);
                        capacity = UpdateCapacityChindrensContainer(item);
                        ocupation = Math.Round(ocupation, 2);
                        capacity = Math.Round(capacity, 2);
                        var avaliable = capacity - ocupation;
                        sb.Append("<td class=\"tcolumna2\" >" + ocupation + "/" + capacity + " M/L (Disponibles: " + avaliable + "M / L) " + item.RegistrationDate + "</td>");
                        sb.Append("<script type=\"text/javascript\"> " +
                             "disponibility('myBar','" + ocupation.ToString().Replace(',', '.') + "','" + capacity.ToString().Replace(',', '.') + "');" +
                             "</script>");

                        return Json(sb.ToString());
                    }
                    else
                    {
                        if (recicle)
                        {
                            item.RegistrationDate = DateTime.Now.ToString();
                            Archivoservice.SaveContainer(item, false);
                        }
                        sb.Append("<td class=\"tcolumna2\" >" + Math.Round(item.OcupationML, 2) + "/" + Math.Round(item.CapacityML, 2) + " M/L (Disponibles: " + Math.Round(item.AvailableML, 2) + "M / L) " + item.RegistrationDate + "</td>");
                        sb.Append("<script type=\"text/javascript\"> " +
                             "disponibility('myBar','" + Math.Round(item.OcupationML, 2).ToString().Replace(',', '.') + "','" + Math.Round(item.CapacityML, 2).ToString().Replace(',', '.') + "');" +
                             "</script>");
                        return Json(sb.ToString());
                    }

                }
                return Json("");
            }
            catch (Exception e)
            {
                return Json(e.Message);
            }
            
        }

        private double UpdateOcupationChindrensContainer(Container item)
        {
            var hijos = Archivoservice.GetChildren(item, typeof(Container));
            double Ocupation = 0;
            foreach (var hijo in hijos)
            {
                Ocupation += UpdateOcupationChindrensContainer(hijo);
                if (((ContainerType)hijo.EntityType).LinearMeters && ((ContainerType)hijo.EntityType).Name.SingleString.ToLower() != "caja")
                {
                    Ocupation += hijo.OcupationML;
                }
            }
            return Ocupation;
        }

        private double UpdateCapacityChindrensContainer(Container item)
        {
            var hijos = Archivoservice.GetChildren(item, typeof(Container));
            double Capacity = 0;
            foreach (var hijo in hijos)
            {

                Capacity += UpdateCapacityChindrensContainer(hijo);
                if (((ContainerType)hijo.EntityType).LinearMeters && ((ContainerType)hijo.EntityType).Name.SingleString.ToLower() != "caja")
                {
                    Capacity += hijo.CapacityML;
                }
            }
            return Capacity;
        }



        protected override void OnNew(ContainerFormViewModel model)
        {

            if (model.Item.Parent == null)
            {
                model.Item.Parent = Archivoservice.GetContainer(Container.RootCode);
            }

            model.Item.IsClosed = false;




            if (model.Item.EntityType == null)
            {
                model.ActionToRedirect = Url.Action("New_Step1",
                                                    new
                                                    {
                                                        parentId =
                                                    model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty,

                                                    });
            }
            model.Item.Code = Archivoservice.GenerateXmlContainerCode(model.Item.EntityType, model.Item.Parent, false);
        }

        protected override void OnEdit(ContainerFormViewModel model)
        {

        }

        protected override void OnSave(ContainerFormViewModel model, Container item)
        {

            if (model.Item.Organizations != null)
            {
                if (item.Organizations == null)
                {
                    item.Organizations = model.Item.Organizations;
                }
                else
                {

                    if (!item.Organizations.Equals(model.Item.Organizations))
                    {
                        item.Organizations = model.Item.Organizations;
                        Archivoservice.ActualizarOrganizacionHijos(item);
                    }
                }

            }

            if (item.Id == Guid.Empty)
            {
                if (string.IsNullOrEmpty(model.GeneratedCode) || item.Code == model.GeneratedCode)
                    item.Code = Archivoservice.GenerateXmlContainerCode(item.EntityType, item.Parent, true);

                if (item.EntityType.Code == "05")
                    Archivoservice.SumarJerarquia(item.Parent, 0, 0, 1, 0);
                if (item.EntityType.Code == "06")
                    Archivoservice.SumarJerarquia(item.Parent, 0, 0, 0, 1);
            }

            Archivoservice.SaveContainer(item, false);
            //Si el contenedor esta relacionado a un expediente, entonces se actualiza en este el metadado caja
            if (item.Code.StartsWith("F."))
            {
                var expediente = DocumentService.GetCaseFolder(item.Code.Substring(2));
                if (expediente != null)
                {
                    expediente.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"), item.Parent.Code);
                    DocumentService.SaveCaseFolder(expediente, false);
                }
            }

            CustomFieldHelper.SaveCustomFields(item, Request, model.Files, CustomFieldService);

            if (!model.SaveAndContinue)
            {
                if (item.Parent != null)
                {
                    model.ActionToRedirect = Url.Action("Explore", "Containers",
                                                   new
                                                   {
                                                       Id = item.Parent.Code + ""
                                                   });
                }
                else
                {
                    model.ActionToRedirect = Url.Action("Explore", "Containers",
                                                   new
                                                   {
                                                       Id = item.Code + ""
                                                   });
                }

            }
            else
            {
                model.ActionToRedirect = Url.Action("Edit", "Containers",
                                                    new { Id = item.Code });
            }
        }

        protected override void OnDelete(ContainerFormViewModel model, Container item)
        {
            model.ActionToRedirect = Url.Action("Explore", "Containers",
                                                new { Id = item.Parent != null ? item.Parent.Code : string.Empty });

            try
            {
                if (((ContainerType)item.EntityType).Name.SingleString.ToLower() == "caja")
                {
                    item.Parent.OcupationML -= item.CapacityML;
                    item.Parent.AvailableML += item.CapacityML;
                }
                else if (((ContainerType)item.EntityType).LinearMeters)
                {
                    if (((ContainerType)item.Parent.EntityType).LinearMeters)
                    {
                        item.Parent.OcupationML -= item.CapacityML;
                        item.Parent.AvailableML += item.CapacityML;
                    }
                    else
                    {
                        item.Parent.OcupationElem -= 1;
                        item.Parent.AvailableElem += 1;
                    }
                    item.Parent.RegistrationDate = DateTime.Now.ToString();
                }
                else
                {
                    item.Parent.OcupationElem -= 1;
                    item.Parent.AvailableElem += 1;
                    item.Parent.RegistrationDate = DateTime.Now.ToString();
                }
                Archivoservice.DeleteContainerWithChildren(item);
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }


        }

        protected override void OnShow(ContainerFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(ContainerFormViewModel model)
        {
            LoadItem(model);
            var actions = new List<ListAction>();


            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) ||
                (!model.Item.IsProtected && !model.Item.IsClosed))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code }));
            }

            if (!model.Item.IsProtected)
            {
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"),
                                           this.Resource("Core, AlertDelete"), new { Id = model.Item.Code }));
            }


            // TODO :: implementar entrada de configuración de cerrar carpetas
            if (!model.Item.IsProtected)
            {
                if (!model.Item.IsClosed)
                {
                    actions.Add(new ListAction("CloseContainer", this.Resource("Archivo, CloseContainer"),
                                               this.Resource("Archivo, AlertCloseContainer"),
                                               new { Id = model.Item.Id }));
                }

                if (model.Item.IsClosed)
                {
                    actions.Add(new ListAction("AvoidClousure", this.Resource("Archivo, AvoidClousure"),
                                               new { Id = model.Item.Id }));
                }
            }


            return actions;
        }

        protected override ListAction GetCancelAction(ContainerFormViewModel model)
        {
            return new ListAction("Explore", this.Resource("Core, BackTo", this.Resource("Archivo, Browser").ToLower()),
                                  new
                                  {
                                      controller = "Containers",
                                      Id = model.Item.Parent != null ? model.Item.Parent.Code : model.Item.Code
                                  });
        }

        protected override IList<RelatedAction> GetFormRightTabs(ContainerFormViewModel model)
        {

            return GetContainerFormRightTabs(this, model.Item, model.SelectedTab);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ContainerFormViewModel model)
        {
            return GetContainerFormLeftTabs(model);
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ContainerFormViewModel model)
        {
            model.Item = LoadItem(model);
            return GetContainersCommonOperations(this, model.Item);
        }

        /// <summary>
        /// Imprimir etiqueta
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [IsVisible]
        [RequiresPermission("New")]
        public virtual ActionResult New_Step1(ContainerFormViewModel model)
        {
            LoadFormModelData(model);
            if (Archivoservice.GetCapacidadContenedoresRestante(model.Item.Parent) > 0)
            {
                if (model.Item == null || model.Item.EntityType == null)
                {
                    model.PageInfo = new PageInfo
                    {
                        Title = model.IsNew()
                       ? string.Format("{0},{1}", this.Resource("Core, New"), this.Resource("Core, Step1"))
                       : this.Resource("Archivo, Container") + "," + model.Item.Name,
                        Header = this.Resource("Core, Network"),
                        //Header = this.Resource("Document, Folder"),
                        SubHeader = this.Resource("Core, New")
                    };
                    model.Item.Code = "";
                    return View("Step1", model);
                }

                model.Item.Code = Archivoservice.GenerateXmlContainerCode(model.Item.EntityType, model.Item.Parent, false);
                model.PageInfo = new PageInfo
                {
                    Title = this.Resource("Core, Step2"),
                    Header = this.Resource("Archivo, Container"),
                    SubHeader = this.Resource("Core, New")
                };

                return View("Edit", model);
            }
            TempData[MessageType.Error] = "La capacidad del contenedor donde se desea guardar ha llegado a su límite: " + ((ContainerType)model.Item.Parent.EntityType).CapacityContainer + " contenedores.";
            return RedirectToAction("Explore", "Containers", new { area = "Archivo", Id = model.Item.Parent.Code });
        }

        protected override PageInfo GetPageInfo(ContainerFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew()
                       ? string.Format("{0},{1}", this.Resource("Core, New"), this.Resource("Core, Step1"))
                       : this.Resource("Archivo, Container") + "," + model.Item.Name,
                Header = this.Resource("Archivo, Container"),
                SubHeader = this.Resource("Archivo, Container")
            };
        }


        [RequiresPermission("ToLabel")]
        public ActionResult CreateLabels(string tempFile, object entities)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();

            var containers = entities as IEnumerable<Container>;

            if (containers == null)
            {
                throw new ArgumentNullException("documents");
            }

            new BarcodeCreator().CreateBarcodePdf(tempFile, containers);

            foreach (var container in containers)
            {
                archivoService.LabelContainer(container);

            }
            return File(tempFile, MimeHelper.MimeType("sample.pdf"), "barcode_" + DateTime.Now.ToUniversalTime().ToString() + ".pdf");
        }

        /// <summary>
        /// Etiquetar contededor
        /// </summary>
        /// <param name="code">codigo del contenedor</param>
        /// <returns>Un archivo Pdf con el código de barras del código 
        /// y la signatura topográfica del contenedor</returns>

        [RequiresPermission("ToLabel")]
        public virtual ActionResult CreateLabel(string code)
        {
            var container = Archivoservice.GetContainer(code);

            if (container == null)
            {
                throw new ResourceNotFoundException(string.Format("No se ecuentra el contenedor {0}", code));
            }

            var title = new StringParser().Parse(container.Title.SingleString, 110);
            Archivoservice.LabelContainer(container);
            var tempFile = Path.GetTempFileName();
            var tagModel = new TagModel();
            tagModel.CreateLabel(tempFile);
            new BarcodeCreator().CreateBarcodePdf(tempFile, container.Code, title);

            return File(tempFile, MimeHelper.MimeType("sample.pdf"), "barcode_" + DateTime.Now.ToUniversalTime().ToString() + ".pdf");
        }

        /// <summary>
        /// Obtiene las acciones relacionadas comunes a mostrar en la derecha de la ficha del contenedor
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="container"></param>
        /// <returns></returns>
        public static IList<RelatedActionsGroup> GetContainersCommonOperations(Controller controller, Container container)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            var relatedActions = new List<RelatedAction>();

            if (authorizationService.CheckAccess(controller.User, new[] { "Tag_ToLabel" }))
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Document, GenerateTag"),
                                                     controller.Url.Action("CreateLabel", "Containers",
                                                                          new { area = "Archivo", code = container.Code, entity = "container" }), "exportpdf"));
            }

            if (authorizationService.CheckAccess(controller.User, new[] { "Permission_Edit" }))
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Core, AssignPermissions"),
                                                     controller.Url.Action("Step1", "StaticPermissions",
                                                                           new
                                                                           {
                                                                               area = "Network",
                                                                               staticId = container.Code
                                                                           }), "assign"));
                if (!container.Code.Equals("RootContainer"))
                    relatedActions.Add(new RelatedAction(controller.Resource("Document, ChangeCaseFolderType"), controller.Url.Action("EditContainerType", "Containers", new { area = "Archivo", Id = container.Id }), "containerType"));
            }

            relatedActions.Add(new RelatedAction(controller.Resource("Core, ViewContents"),
                                                 controller.Url.Action("Explore", "Containers",
                                                                       new { Id = container.Code, area = "Archivo" }),
                                                 "folder_small"));

            relatedActions.Add(new RelatedAction(controller.Resource("Core, Print"), "javascript:print();", "print"));

            if (authorizationService.CheckAccess(controller.User, new[] { "Container_New" }))
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Archivo, MoveTo"),
                                                     controller.Url.Action("MoverA", "Containers",
                                                                           new
                                                                           {
                                                                               area = "Archivo",
                                                                               hcontainerId = container.Code
                                                                           }),
                                                     new { Class = "actionClass" }, "MoverA"));
            }

            if (authorizationService.CheckAccess(controller.User, new[] { "Service_New" }) && (container.EntityType.Code == "05" || container.EntityType.Code == "06"))
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Archivo, CreateBorrowFromContainers"),
                                                     controller.Url.Action("CreateBorrowFromContainers", "Containers",
                                                                           new
                                                                           {
                                                                               area = "Archivo",
                                                                               hcontainerId = container.Code
                                                                           }), "DeliverLoan"));

                relatedActions.Add(new RelatedAction(controller.Resource("Archivo, IncludeContainersInBorrow"),
                                                     controller.Url.Action("IncludeContainersInBorrow", "Containers",
                                                                           new
                                                                           {
                                                                               area = "Archivo",
                                                                               hcontainerId = container.Code
                                                                           }), new { Class = "actionClass" }, "DeliverLoan"));
            }

            relatedActions.Add(new RelatedAction(controller.Resource("Document, CopyLink"),
                                                 controller.Url.Action("Show", "Containers",
                                                                       new { area = "Archivo", Id = container.Code }),
                                                 new
                                                 {
                                                     Class = "linklink",
                                                     onclick = "javascript:openPopupLink();return false;"
                                                 }, "copylink"));

            return new List<RelatedActionsGroup>
                       {
                           new RelatedActionsGroup
                               {RelatedActions = relatedActions, Title = controller.Resource("Core, Actions")}
                       };
        }



        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult Explore(ContainerViewModel model)
        {
            model.PageInfo = new PageInfo();
            model.PageInfo.Title = "Catálogo";
            model.PageInfo.Header = "Cátalogo";

            model.ListInfo = new ListInfo();
            model.ListInfo.SetDefaults("Name", true);
            model.SubContainersListInfo.SetDefaults("Code", false);

            //Buscar los hijos que tenga el contenedor actual
            model.Childrens = Archivoservice.FindChildContainers(model.Item);

            if (model.Item != null)
            {
                model.ButtonActions = GetButtonActions();

                model.DropDownActions = GetContainerDropDownActions();
                model.ClearContainerActionButtons = new List<ListAction>
                                                        {
                                                            new ListAction("ClearContainer", "Vaciar",
                                                                        "Esta seguro de vaciar este contenedor?",
                                                                        new {Controller = "Containers"}),

                                                            new ListAction("MoverA", "Mover a",
                                                                        "Esta seguro de mover los elementos seleccionados?",
                                                                        new {Controller = "Containers"}),
                                                            new ListAction("CreateBorrowFromContainers", "Crear Prestamo",
                                                                        "Esta seguro de los elementos seleccionados?",
                                                                        new {Controller = "Containers"}),
                                                            new ListAction("IncludeContainersInBorrow", "Incluir en Préstamo",
                                                                        "Esta seguro de los elementos seleccionados?",
                                                                        new {Controller = "Containers"})
                                                        };

                var allSubContainers = Archivoservice.FindAllowedChildContainers(model.Item, this.HttpContext.User, "View");
                model.SubContainersQuery = Archivoservice.FindAllowedChildContainers(model.Item, this.HttpContext.User, "View");
                model.RootContainers = Archivoservice.FindAllRootContainers();

                //Obtenemos la ruta de la carpeta, para que salga en el explorador desplegada
                if (model.Item != null)
                {
                    model.SelectedPathContainer = Archivoservice.CalculateAllParentContainer(model.Item);
                    model.SelectedPathContainer.Add(model.Item);
                }
                else
                {
                    model.SelectedPathContainer = new List<Container> { Archivoservice.GetContainer(Container.RootCode) };
                }
                model.ResultContents = this.GetCaseFolderActiveAndInactive(model.Item.CaseFolders, model.Item.FoldersCompressed);
                model.TotalCaseFolders = model.ResultContents.Count;


                model.Filter = BindFilterCatalogo();

                if (model.Filter != null)
                {
                    model.Filter.Validate();

                    if (ModelState.IsValid)
                    {
                        if (model.Filter.IsActive)
                        {
                            switch (model.Filter.SearchIn)
                            {
                                case "containers":
                                    model.Childrens = model.Filter.ContainerFilter.Apply(model.Childrens);

                                    break;

                                default: 
                                    break;
                            }
                        }
                    }
                    else
                    {
                        TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                    }
                }

                // si el filtro no esta activo, ocultamos por defecto los documentos y carpetas archivados))
                if (!model.Filter.IsActive)
                {
                    model.Childrens = model.Childrens;
                }

            }
            if (model.PopupMultiDocumentResult)
            {
                if (model.Item != null && model.Item.Documents.Count > 0)
                    model.Documents = ServiceService.GetDocumentsAvaibleToBorrow(model.Item, model.Service);

                // Browser en popup para selección múltiple de documentos
                return View("CatalogWithMultipleSelector", model);
            }

            if (model.PopupMultiContainerResult)
            {

                // Browser en popup para selección múltiple de contenedores

                return View("CatalogWithMultipleContainerSelector", model);
            }

            return View("Catalogo", model);
        }

        private static IList<ListAction> GetContainerDropDownActions(bool isCasefolder = false)
        {
            if (!isCasefolder)
            {
                return new List<ListAction>()
                    {

                        new ListAction("RemoveDocument", "Quitar del contenedor", "Esta seguro que desea quitar del contenedor?",new {controller = "Containers"}),
                        new ListAction("MoveDocumentTo", "Mover...", "Seguro que quiere mover los documentos de contenedor",new {controller = "Containers"}),
                    };
            }
            else
            {
                return new List<ListAction>()
                    {

                        new ListAction("RemoveCaseFolder", "Quitar del contenedor", "Esta seguro que desea quitar del contenedor?",new {controller = "Containers"}),
                        new ListAction("MoveCaseFolderTo", "Mover...", "Seguro que quiere mover los expedientes de contenedor",new {controller = "Containers"}),
                    };
            }
        }

        [RequiresPermission("Edit")]
        public ActionResult CreateBorrowFromContainers(ContainerListViewModel model)
        {
            if (model.Items.Any(x => !(x.EntityType.Code.ToLower() == "05" || x.EntityType.Code.ToLower() == "06")))
            {
                TempData[MessageType.Error] = "Solo se admiten cajas y/o folder's";
                return RedirectToAction("Explore",new {Id = model.CurrentContainer.Id});
            }
            var contentParent = Archivoservice.GetContainer(model.CurrentContainer.Id);
           
            if (!model.Items.Any())
            {
                if (!(contentParent.EntityType.Code.ToLower() == "05" || contentParent.EntityType.Code.ToLower() == "06"))
                {
                    TempData[MessageType.Error] = "Solo se admiten cajas y/o folder's";
                    return RedirectToAction("Explore", new { Id = model.CurrentContainer.Id });
                }
            }

            
            var borrow = new Service();
            var borrowType = ServiceService.GetServiceType("p");
            borrow.Code = ServiceService.GenerateServiceCode(borrowType);
            borrow.EntityType = borrowType;
            borrow.Autor = this.HttpContext.User.Identity.Name;
            borrow.FechaInicioServicio = DateTime.Now.ToUniversalTime();
            borrow.DateCreated = DateTime.Now.ToUniversalTime();
            borrow.DateModified = DateTime.Now.ToUniversalTime();
            borrow.FechaFin = DateTime.Now.ToUniversalTime().AddDays(1);
            borrow.WorkflowStateDate = DateTime.Now.ToUniversalTime();
            borrow.Parent = ServiceService.GetService(Service.RootCode);
            borrow.Name = "Prestamo desde: " + contentParent.Name;

            ServiceService.SaveServiceOnly(borrow);
            
            var firstOrDefault = WorkflowService.GetAllPossibleInitialStates(borrow).FirstOrDefault();
            if (firstOrDefault != null)
                borrow.WorkflowState = firstOrDefault.StateName;

            if (!string.IsNullOrEmpty(borrow.WorkflowState))
            {
                var context = new ServiceWorkflowContext(borrow, HttpContext.User)
                {
                    Comments =
                        new CultureString(
                        "<string default=\"es\"><value lang=\"es\"></value></string>")
                };

                var contextResult = WorkflowService.OnCreateItemWithWorkflow(borrow, context);

                if (contextResult.IsSuccess && !string.IsNullOrEmpty(contextResult.Message))
                {
                    TempData[MessageType.Success] = contextResult.Message;
                }
            }

            foreach (var container in model.Items)
            {
                if (container.EntityType.Code == "05" || container.EntityType.Code == "06")
                {
                    borrow.AddContainer(container,"Solicitado");
                    ServiceService.SolicitarPrestamoHijos(borrow, container);
                }
            }
            if(!model.Items.Any())
            {
                if (contentParent.EntityType.Code == "05" || contentParent.EntityType.Code == "06")
                {
                    borrow.AddContainer(contentParent, "Solicitado");
                    ServiceService.SolicitarPrestamoHijos(borrow, contentParent);
                }
            }

            ServiceService.SaveService(borrow);

            return RedirectToAction("Show", "Services", new { Id = borrow.Code });
        }

        [RequiresPermission("Edit")]
        public ActionResult IncludeContainersInBorrow(ContainerListViewModel model)
        {
            var error = "";
            var borrow = ServiceService.GetService(model.CodeBorrow);
            if (borrow == null)
            {
                TempData[MessageType.Error] = "El codigo ingresado no existe";
                return RedirectToAction("Explore", new { Id = model.CurrentContainer.Code });
            }
            
            foreach (var container in model.Items)
            {
                if ((container.EntityType.Code == "05" || container.EntityType.Code == "06") && ServiceService.GetServiceContainerState(borrow,container) == null)
                {
                    borrow.AddContainer(container, "Solicitado");
                    ServiceService.SolicitarPrestamoHijos(borrow, container);
                }
                else
                {
                    error += container.Code + ", ";
                }
            }
            if (!string.IsNullOrEmpty(error))
            {
                TempData[MessageType.Info] = "Elementos no agregados al servicio: "+error.Substring(0,error.Length - 2);
            }
            ServiceService.SaveService(borrow);

            return RedirectToAction("Show", "Services", new { Id = borrow.Code });
        }

        [RequiresPermission("View")]
        public JsonResult GetChildConteinersBrowser(string root, string containerId, bool browserHasCaseFolders, bool browserSpecialRenderActual, bool copyMode, bool showArchive, bool ispopup, string mode)
        {
            Guid id = new Guid();
            string idString = "";
            var result = new List<object>();
            var currentFolder = new Container();

            if (containerId.IsGuid())
            {
                currentFolder = Archivoservice.GetContainer(new Guid(containerId));
            }
            else
            {
                currentFolder = Archivoservice.GetContainer(containerId);
            }
            if (root.IsGuid())
            {
                id = new Guid(root);
            }
            else
            {
                idString = root;
            }




            if (id != Guid.Empty || !idString.IsNullOrEmpty())
            {
                IList<Container> subcontainers;

                var container = Archivoservice.GetContainer(id);
                if (container == null)
                    container = Archivoservice.GetContainer(idString);


                subcontainers = Archivoservice.GetChildren(container, typeof(Container));

                if (!browserHasCaseFolders)
                    subcontainers = subcontainers.Where(x => !((ContainerType)x.EntityType).AllowsDocuments).ToList();

                foreach (var childContent in subcontainers)
                {

                    if (childContent != null)
                    {
                        if (!AuthorizationService.CheckStaticAccess("Edit", User, childContent))
                        {
                            continue;
                        }
                    }

                    var childFolder = childContent;


                    if (!(!showArchive && childFolder.IsArchived && childFolder.IsClosed))
                    {
                        int numChildren = Archivoservice.CountChildren(childFolder, typeof(Container));
                        result.Add(new
                                        {
                                            text = Archivoservice.CrearNombreEnPopUps(childFolder, mode, ispopup),
                                            href = Url.Action("Explore", "Containers", new { Id = childFolder.Code }),
                                            expanded = false,
                                            hasChildren = numChildren > 0,
                                            id = childFolder.Code,
                                            classes =
                                        string.Format("{0} {1}",
                                                        "container",
                                                        childFolder == currentFolder ? "selected" : ""),
                                            actual =
                                        browserSpecialRenderActual && (childContent == currentFolder ? true : false),

                                            linked =
                                        !ispopup &&
                                        (!browserSpecialRenderActual ||
                                        !((!copyMode && childContent == currentFolder) ||
                                            (childContent).IsClosed))
                                        }
                                    );
                    }
                }


            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [RequiresPermission("Edit")]
        public JsonResult AllowDocuments(string containerId, string entityType)
        {
            if (containerId.IsGuid() && entityType.IsGuid())
            {
                var containerType = Archivoservice.GetContainerType(new Guid(entityType));
                var container = Archivoservice.GetContainer(new Guid(containerId));
                var parent = container.Parent;
                var containerTypeParent = Archivoservice.GetContainerType(parent.EntityType.Id);

                if (containerType != null && containerType.AllowsDocuments)
                {
                    if (containerTypeParent.AllowsDocuments)
                    {
                        return Json(false);
                    }

                    return Json(true);

                }
            }

            return Json(false);
        }

        private List<INode> GetLocationPath(INode current)
        {
            var path = new List<INode>() { current };

            if (current.Parent != null)
            {
                var isRoot = false;
                var parentContainer = current.Parent;

                do
                {
                    path.Add(parentContainer);

                    if (parentContainer.Parent == null)
                    {
                        isRoot = true;
                    }
                    else
                    {
                        parentContainer = parentContainer.Parent;
                    }

                } while (isRoot == false);


            }

            path.Reverse();

            return path;
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            var result = new List<object>();
            var folder = Archivoservice.GetContainer(code);
            var containerOld = Archivoservice.GetContainer(oldCode);
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {

                    result.Add(true);
                    result.Add("");
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }

            if (folder == null)
            {
                result.Add(true);
                result.Add("");


            }
            else
            {
                result.Add(false);
                if (containerOld == null)
                    result.Add(oldCode);
                else
                {
                    result.Add(containerOld.Parent.Code);
                }

            }
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailableWithId(string code, Guid idActual)
        {
            var containers = Archivoservice.FindContainerCodeExceptActual(code, idActual);

            return Json(containers.Count == 0);

        }

        [RequiresPermission("Edit")]
        public ActionResult GetContainerId(string code)
        {
            var result = new List<object>();
            var containerId = Archivoservice.GetContainer(code).Id;
            result.Add(containerId);
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        [RequiresPermission("Edit")]
        public ActionResult GetContainerJson(string code)
        {
            var container = Archivoservice.GetContainer(code);
            string json = JsonConvert.SerializeObject(container);
            return Json(json, JsonRequestBehavior.AllowGet);

        }

        [IsVisible]
        [RequiresPermission("Edit")]
        public ActionResult GetContainer(Guid id)
        {
            var container = Archivoservice.GetContainer(id);
            string json = JsonConvert.SerializeObject(container);
            return Json(json, JsonRequestBehavior.AllowGet);

        }

        [RequiresPermission("Edit")]
        public ActionResult IsContainerAvalible(string id, string parentId, string code, string codeType, bool isEdit)
        {
            var result = new List<object>();
            Guid guid;
            Container containerParent;
            if (Guid.TryParse(parentId, out guid))
            {
                containerParent = Archivoservice.GetContainer(new Guid(parentId));
            }
            else
            {
                containerParent = Archivoservice.GetContainer(parentId);
            }

            var entityParentCode = containerParent.EntityType.Code;
            var container = Archivoservice.GetContainer(new Guid(id));
            if (entityParentCode.Equals("RootContainerType"))
                entityParentCode = "00";


            if (container != null)
            {
                var entityCode = string.IsNullOrEmpty(codeType)? container.EntityType.Code: codeType;

                if (entityCode.IsNullOrEmpty() && entityParentCode.IsNullOrEmpty())
                {
                    result.Add("");
                    result.Add(false);
                }
                else
                {
                    if (entityParentCode.CompareTo(entityCode) >= 0)
                    {
                        result.Add("");
                        result.Add(false);
                    }
                    else
                    {
                        var signatura = Archivoservice.GetSignaturaTopografica(container);
                        result.Add(signatura);
                        if (!isEdit)
                        {
                            var tipo = Archivoservice.GetContainerType(codeType);
                            code = Archivoservice.GenerateXmlContainerCode(tipo, containerParent, false);
                        }
                        result.Add(code);
                        result.Add(true);

                    }
                }

            }
            else
            {
                if (entityParentCode.CompareTo(codeType) >= 0)
                {
                    result.Add("");
                    result.Add(false);

                }
                else
                {
                    if (!code.Equals("undefined"))
                    {
                        var signatura = containerParent.Code;
                        result.Add(signatura);
                        var tipo = Archivoservice.GetContainerType(codeType);
                        var codigo = Archivoservice.GenerateXmlContainerCode(tipo, containerParent, false);
                        result.Add(codigo);
                    }
                    result.Add(true);
                }

            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }



        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupContainerSelection(ContainerFormViewModel model)
        {
            var containers = new List<Container>();

            var rootContainers = Archivoservice.FindAllRootContainers();

            model.Item = LoadItem(model);
            if (model.Item != null)
            {
                model.SelectedPathContainer = Archivoservice.CalculateAllParentContainer(model.Item);
                model.SelectedPathContainer.Add(model.Item);
            }
            else
            {
                model.SelectedPathContainer = new List<Container> { Archivoservice.GetContainer(Container.RootCode) };
            }
            if (rootContainers.Any())
            {
                containers.AddRange(rootContainers);
            }

            model.RootContainer = containers;
            if (model.MoveMode)
            {
                return View("PopupDestinationContainerSelection", model);
            }
            else
            {
                if (model.ArchiveMode || model.LoadFullMode)
                {
                    return View("PopupArchiveContainerSelection", model);
                }
                if (model.IsMetadato)
                {
                    return View("PopupContainerField", model);
                }
                return View("PopupContainerSelection", model);
            }
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult ShowContainerTree(ContainerFormViewModel model)
        {
            var containers = new List<Container>();

            var rootContainers = Archivoservice.FindAllRootContainers();

            model.Item = LoadItem(model);
            if (model.Item != null)
            {
                model.SelectedPathContainer = Archivoservice.CalculateAllParentContainer(model.Item);
                model.SelectedPathContainer.Add(model.Item);
            }
            else
            {
                model.SelectedPathContainer = new List<Container> { Archivoservice.GetContainer(Container.RootCode) };
            }

            foreach (var f in rootContainers)
            {
                containers.Add(f);
            }

            model.RootContainer = containers;

            return View("ContainerTree", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult SearchContainer(string search)
        {
            IList<Container> result = new List<Container>();
            var containers = Archivoservice.FindAllContainerQueryOver();

            if (!string.IsNullOrEmpty(search))
            {
                search = string.Format("%{0}%", search);
                var filter = containers.Where(Restrictions.Disjunction()
                    .Add(Restrictions.InsensitiveLike("Name", search))
                    .Add(Restrictions.InsensitiveLike("Code", search)));

                result = filter.List();
            }

            return Json(result.Select(x => new { value=x.Name, code=x.Code }));
        }

        [IsVisible]
        [RequiresPermission("Edit")]
        public ActionResult AssignFolderCompressedToContainer(Guid folderCompressedId, string codeContainer)
        {
            var compressService = ServiceLocator.Current.GetInstance<ICompressService>();
            if (folderCompressedId != Guid.Empty && !string.IsNullOrEmpty(codeContainer))
            {
                var container = Archivoservice.GetContainer(codeContainer);
                var folderCompressed = compressService.GetFolderCompressed(folderCompressedId);

                if (folderCompressed != null && (container != null && !container.FoldersCompressed.Contains(folderCompressed)))
                {
                    var sourceCaseFolders = this.GetCaseFolderActiveAndInactive(new List<CaseFolder>(), new List<FolderCompressed>() { folderCompressed });
                    var currentContainer = Archivoservice.GetContainerByFolderCompressed(folderCompressedId);

                    if (currentContainer != null)
                    {
                        Archivoservice.DeleteRelationsContainer(currentContainer, sourceCaseFolders, false);
                    }

                    container.FoldersCompressed.Add(folderCompressed);

                    return Json(true);
                }
            }

            return Json(false);
        }

        public static HtmlHelper GetHtmlHelper(Controller controller)
        {
            var viewContext = new ViewContext(controller.ControllerContext, new FakeView(), controller.ViewData, controller.TempData, TextWriter.Null);
            return new HtmlHelper(viewContext, new ViewPage());
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupContainerSelectionWithFilter(ContainerViewModel model)
        {
            model.PageInfo = new PageInfo();
            model.PageInfo.Title = "Catálogo";
            model.PageInfo.Header = "Cátalogo";

            model.ListInfo = new ListInfo();
            model.ListInfo.SetDefaults("Name", true);
            model.SubContainersListInfo.SetDefaults("Code", false);

            //Buscar los hijos que tenga el contenedor actual
            model.Childrens = Archivoservice.FindChildContainers(model.Item);

            if (model.Item != null)
            {
                model.SubContainersQuery = Archivoservice.FindAllowedChildContainers(model.Item, this.HttpContext.User, "View");
                model.RootContainers = Archivoservice.FindAllRootContainers();

                //Obtenemos la ruta de la carpeta, para que salga en el explorador desplegada
                if (model.Item != null)
                {
                    model.SelectedPathContainer = Archivoservice.CalculateAllParentContainer(model.Item);
                    model.SelectedPathContainer.Add(model.Item);
                }
                else
                {
                    model.SelectedPathContainer = new List<Container> { Archivoservice.GetContainer(Container.RootCode) };
                }
               
            }

            return View("CatalogWithUniqueContainerSelector", model);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupBorrowSingleSelection()
        {
            return View("PopupBorrowSingleSelection");
        }

        [RequiresPermission("View")]
        public ActionResult GetSimpleDocumentInContainer(string code)
        {
            object data = (object)"";
            if (!string.IsNullOrEmpty(code))
            {
                Document document = this.DocumentService.GetDocument(code);
                if (document != null && Archivoservice.GetContainer(document) != null)
                    data = (object)new
                    {
                        id = document.Id,
                        code = document.Code,
                        name = document.Name
                    };
            }
            return (ActionResult)this.Json(data);
        }

        [RequiresPermission("View")]
        public JsonResult GetSimpleContainer(string containerCode, string serviceCode)
        {
            object data = (object)"";
            if (!string.IsNullOrEmpty(containerCode))
            {
                Container container = this.Archivoservice.GetContainer(containerCode);
                Service service = ServiceService.GetService(serviceCode);
                if (container != null)
                {
                    var message = ServiceService.IsContainerAvailableToBorrowWithMessage(container, service);
                    if (message.IsNullOrEmpty())
                    {
                        data = (object)new
                                            {
                                                id = container.Id,
                                                code = container.Code,
                                                name = container.Name
                                            };
                    }
                    else
                    {
                        data = (object)new
                        {
                            id = container.Id,
                            code = "NoOk",
                            name = message
                        };
                    }
                }
                else
                {
                    var caseFolder = GetCaseFolder(containerCode);

                    if (caseFolder != null)
                    {
                        var message = ServiceService.IsCaseFolderAvailableToBorrowWithMessage(caseFolder.Id, service);
                        if (message.IsNullOrEmpty())
                        {
                            data = (object)new
                            {
                                id = caseFolder.Id,
                                code = caseFolder.Code,
                                name = caseFolder.Title
                            };
                        }
                        else
                        {
                            data = (object)new
                            {
                                id = caseFolder.Id,
                                code = "NoOk",
                                name = message
                            };
                        }
                    }
                }
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        private ArchiveViewerEntity GetCaseFolder(string folderCode)
        {
            var caseFolder = DocumentService.GetCaseFolder(folderCode);

            if (caseFolder != null)
            {
                return new ArchiveViewerEntity() { Id = caseFolder.Id, Code = caseFolder.Code, Title= caseFolder.Name };
            }
            else
            {
                var caseFolderI = CompressService.GetFolderCompressed(folderCode);

                return caseFolderI != null ? new ArchiveViewerEntity() { Id = caseFolderI.Id, Code = caseFolderI.Code, Title = caseFolderI.Name } : null;
            }
        }

        [RequiresPermission("View")]
        public JsonResult GetSimpleContainerP(string containerCode)
        {
            object data = (object)"";
            if (!string.IsNullOrEmpty(containerCode))
            {
                Guid idContainer;
                Container container;
                var copyContainerCode = containerCode;
                if (containerCode.StartsWith("_") || containerCode.StartsWith("ContainerMultipleSelection_")) copyContainerCode = copyContainerCode.Split('_')[1];
                if (Guid.TryParse(copyContainerCode, out idContainer))
                {
                    container = this.Archivoservice.GetContainer(idContainer);
                }
                else
                {
                    container = this.Archivoservice.GetContainer(containerCode);
                }
                 
               
                if (container != null)
                {
                    data = (object)new
                        {
                            id = container.Id,
                            code = container.Code,
                            name = container.Name
                        };
                    
                    
                }
                else
                {
                    data = (object)new
                    {
                        id = Guid.Empty,
                        code = "NoOk",
                        name = ""
                    };
                }
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [IsVisible]
        [RequiresPermission("New")]
        public ActionResult NewMultipleAddContainer(ContainerFormViewModel model)
        {
            LoadFormModelData(model);
            if (model.Item.Parent == null)
            {
                model.Item.Parent = Archivoservice.GetContainer(Container.RootCode);
            }
            var entityType = model.EntityType;
            var hijosActivos = model.Item.Parent.Children.Where(x => x.IsArchived == false).ToList();
            if (entityType.CapacityContainer == hijosActivos.Count())
            {
                TempData[MessageType.Error] = "No se permite incluir otro contenedor, verifique que la capacidad del mismo no esté sobrepasada.";
                return RedirectToAction("Explore", "Containers", new { area = "Archivo", Id = model.Item.Parent.Code });

            }
            if (model.Item == null || model.Item.EntityType == null)
            {
                model.PageInfo = new PageInfo
                {
                    Title = this.Resource("Archivo, AltaMasiva"),
                    Header = this.Resource("Archivo, AltaMasiva"),
                    SubHeader = this.Resource("Core, New")
                };
               
                return View("Step1_MultiAdd", model);
            }

            model.PrefixCode = Archivoservice.GenerateXmlContainerCode(model.Item.EntityType, model.Item.Parent, false);
            model.Capacity = model.Capacity - hijosActivos.Count;
            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Core, Step2"),
                Header = this.Resource("Archivo, Container"),
                SubHeader = this.Resource("Core, New")
            };

            return View("MultiAdd", model);
        }

        [RequiresPermission("View")]
        public ActionResult Archive(ContainerListViewModel model, Guid workflow, string almacen)
        {
            var tipoArchivo = "";
            var almacenValues = ArchivoSettings.Current.TipoArchivo;
            if (almacenValues != null)
            {
                var values = almacenValues.Split(',');
                if (values.Count() > 3)
                {
                    switch (almacen)
                    {
                        case "ArchivedOnAG":
                            tipoArchivo = values[1];
                            break;
                        case "ArchivedOnAC":
                            tipoArchivo = values[2];
                            break;
                        case "ConservedInAH":
                            tipoArchivo = values[3];
                            break;
                    }
                }
            }
            var documentselected = new List<Document>();
            documentselected.BindCheckBoxList("ids_check", this.ValueProvider, x => this.DocumentService.GetDocument(x), this);
            int contDocument = 0, contOrganization = 0;
            bool swOrganization = false, swDocument = false;
            var container = (Container)model.CurrentContainer;
            var entitytype = (ContainerType)container.EntityType;

            var isBorrowed = ServiceService.IsContainerBorrowed(container);

            if (!isBorrowed)
            {
                if (entitytype != null && entitytype.AllowsDocuments)
                {
                    var almacenContainerValue = "";
                    var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen");
                    if (almacenValues != null)
                    {
                        var values = almacenValues.Split(',');
                        if (values.Count() > 3)
                            almacenContainerValue = values[0];
                    }

                    if (almacenContainer != null &&
                        (almacenContainer.Value.Equals(tipoArchivo) || almacenContainer.Value.Equals(almacenContainerValue)))
                    {
                        int numDocs = 0, numFolios = 0;
                        foreach (var document in documentselected)
                        {
                            var organization = Archivoservice.GetOrganization(document);
                            var validarOrganizacion = ArchivoSettings.Current.ValidateOrganizationInArchive;
                            if (validarOrganizacion == false || (organization != null && container.Organizations == organization))
                            {
                                var folios = Archivoservice.GetFolioNumber(document);
                                var archive = Archivoservice.GetCapacityContainerToArchive(container, folios);
                                if (archive <= ((ContainerType)container.EntityType).CapacityDocument)
                                {
                                    var doc =
                                        DocumentService.SaveDocument(Archivoservice.SetDocumentArchivo(document,
                                                                                                       container,
                                                                                                       almacenContainer.
                                                                                                           Value), true);
                                    var currentContainer = Archivoservice.GetContainer(doc);

                                    if (currentContainer != null)
                                    {
                                        currentContainer = Archivoservice.DeleteRelationsContainer(currentContainer,
                                                                                                new List<Document> { document }, false);
                                        Archivoservice.SaveContainer(currentContainer, false);
                                    }

                                    container.Documents.Add(doc);
                                    container.PorcetajeUso = container.PorcetajeUso + folios;
                                    numDocs++;
                                    numFolios += folios;

                                }
                                else
                                {

                                    swDocument = true;
                                    contDocument++;
                                }
                            }
                            else
                            {
                                swOrganization = true;
                                contOrganization++;
                            }

                        }

                        if ((swOrganization) || (swDocument))
                        {
                            Archivoservice.SaveContainer(container, false);
                            Archivoservice.SumarJerarquia(container, numDocs, numFolios, 0, 0);
                            var messageWarning = "";
                            if (contOrganization != 0 || contDocument != 0)
                            {
                                if ((contOrganization < documentselected.Count && contOrganization != 0 &&
                                     swOrganization) ||
                                    (contDocument < documentselected.Count && contDocument != 0 && swDocument))
                                {
                                    messageWarning = "Se archivaron " +
                                                     (documentselected.Count - contOrganization - contDocument) +
                                                     " documentos con exito, ";
                                    if (contOrganization < documentselected.Count && contOrganization != 0 &&
                                        swOrganization)
                                        messageWarning = messageWarning +
                                                         "pero (" + contOrganization +
                                                         ")documento(s)  no se pudieron archivar por pertencer a Entidades productoras distintas a la del contenedor destino.";


                                    if (contDocument < documentselected.Count && contDocument != 0 && swDocument)
                                        messageWarning = messageWarning + "pero (" + contDocument +
                                                         ")documento(s)  no se pudieron archivar por que el contenedor no tiene espacio para guardar";

                                    TempData[MessageType.Warning] = messageWarning;
                                }
                                else
                                {
                                    if (contOrganization == documentselected.Count)
                                        TempData[MessageType.Error] =
                                            "Los documentos no fueron agregados, verifique que los documentos pertenezcan a la entidad productora " +
                                            container.Organizations.Name;
                                    else
                                    {
                                        if (contDocument == documentselected.Count)
                                            TempData[MessageType.Error] =
                                                "Los documentos no fueron agregados, el contenedor " + container.Name +
                                                " ha llegado a su límete o alguno de los documentos que está intentado guardar supera el límite de este contenedor";
                                    }
                                }
                            }
                        }
                        else
                        {
                            TempData[MessageType.Success] = "Se archivaron (" + documentselected.Count +
                                                            ") documento(s) con exito";

                        }
                    }
                    else
                    {
                        var nombreAlmacen = Archivoservice.GetNombreAlmacen(almacen);

                        TempData[MessageType.Error] =
                            "Está intentando guardar datos del " + nombreAlmacen +
                            " en un contenedor que no pertenece a este almacen, por favor verifique su información";
                    }
                }
                else
                {
                    TempData[MessageType.Error] =
                        "El Contenedor " + model.CurrentContainer.Name +
                        " no permite archivar documentos, intente con otro contenedor que sí lo permita  (ej: Caja)";
                }

            }
            else
            {
                TempData[MessageType.Error] =
                       "El Contenedor " + model.CurrentContainer.Name +
                       " se encuentra prestado, seleccione otro";
            }
            return RedirectToAction("List", "PendingDocuments", new { workflow = workflow, workflowState = almacen }
                );

        }

        [RequiresPermission("New")]
        public ActionResult SaveMultipleAddContainer(ContainerFormViewModel model)
        {
            const int prefix = 0;
            bool sw = false;
            LoadFormModelData(model);
            model.PageInfo = new PageInfo
            {
                Title = model.IsNew()
               ? this.Resource("Core, Step2")
               : this.Resource("Archivo, Container") + "," + model.Item.Name,
                Header = this.Resource("Core, Network"),
                SubHeader = this.Resource("Core, New")
            };
            var entityTypeParent = (ContainerType)model.Item.Parent.EntityType;
            var entityType = (ContainerType)model.Item.EntityType;

            if (entityTypeParent.Code.CompareTo(entityType.Code) >= 0 && !entityTypeParent.Code.Equals("RootContainerType"))
            {
                this.ModelState.AddModelError("hContainerId", "Jerarquía Inválida");
            }

            var metadata = model.Item.GetFieldValue("Cod.Archivo.Almacen");
            if (entityType.AllowsDocuments)
            {
                if (model.Item.Organizations == null)
                {
                    this.ModelState.AddModelError("hOrganizations", this.Resource("Archivo, organizationNull"));
                }


                if (metadata.Value.IsNullOrEmpty() && entityType.AllowsDocuments && !entityTypeParent.AllowsDocuments)
                {
                    var schema = entityType.Schemas.Where(x => x.Code == "Schema.Almacen");
                    this.ModelState.AddModelError("field" + metadata.Field.Id + "_" + schema.FirstOrDefault().Id.ToString(), this.Resource("Archivo, fieldNull"));
                }

            }

            if (!ModelState.IsValid)
            {
                TempData[MessageType.Error] = this.Resource("Por favor verifique los valores ingresados");
                return View("MultiAdd", model);
            }

            int capacityEnabled = Archivoservice.GetCapacidadContenedoresRestante(model.Item.Parent) - model.Capacity;

            if (capacityEnabled >= 0)
            {
                for (int i = prefix; i < model.Capacity + prefix; i++)
                {
                    var codeGenerated = Archivoservice.GenerateXmlContainerCode(model.Item.EntityType, model.Item.Parent, true);
                    var container = new Container
                                        {
                                            Name = model.Prefix + codeGenerated,
                                            Code = codeGenerated,
                                            Title = new CultureString("es-ES", model.Prefix + codeGenerated),

                                            IsArchived = false,
                                            IsClosed = false,
                                            Parent = model.Item.Parent,
                                            ParentContainer = model.Item.Parent,
                                            EntityType = model.Item.EntityType,

                                            Organizations = model.Item.Organizations,
                                            Description = model.Item.Description
                                        };


                    CustomFieldHelper.BindCustomFields(container, this, model.Files, CustomFieldService);

                    if (entityTypeParent.AllowsDocuments && entityType.AllowsDocuments)
                    {
                        container.SetFieldValue(metadata.Field, container.Parent.GetFieldValue("Cod.Archivo.Almacen").Value);
                    }


                    Archivoservice.SaveContainer(container, false);
                }
                if (model.Item.EntityType.Code == "05")
                    Archivoservice.SumarJerarquia(model.Item.Parent, 0, 0, model.Capacity, 0);
                if (model.Item.EntityType.Code == "06")
                    Archivoservice.SumarJerarquia(model.Item.Parent, 0, 0, 0, model.Capacity);
            }

            else
            {
                sw = true;

            }
            if (sw)
            {
                TempData[MessageType.Error] =
                    "No se permite incluir otro contenedor, verifique que la capacidad del mismo no esté sobrepasada.";
                return View("MultiAdd", model);
            }



            TempData[MessageType.Success] = "Contenedores agregados con exito";
            return RedirectToAction("Explore", "Containers", new { area = "Archivo", Id = model.Item.Parent.Code });

        }


        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MoveDocumentTo(ContainerListViewModel model)
        {

            var Documentselected = new List<Document>();
            Documentselected.BindCheckBoxList("ids_check", this.ValueProvider, x => this.DocumentService.GetDocument(x), this);
            int contDocument = 0, contOrganization = 0;

            bool swOrganization = false, swDocument = false;
            var currentcontainer = (Container)model.CurrentContainer;
            var destinationcontainer = (Container)model.DestinationContainer;
            var entitytype = (ContainerType)destinationcontainer.EntityType;
            var almacenDestinationContainer = destinationcontainer.GetFieldValue("Cod.Archivo.Almacen");
            var almacenCurrentContainer = currentcontainer.GetFieldValue("Cod.Archivo.Almacen");
            var isBorrowed = ServiceService.IsContainerBorrowed((Container)model.DestinationContainer);
            if (!isBorrowed)
            {


                if (entitytype != null && entitytype.AllowsDocuments)
                {
                    var almacenContainer = "";
                    var almacenValues = ArchivoSettings.Current.TipoArchivo;
                    if (almacenValues != null)
                    {
                        var values = almacenValues.Split(',');
                        if (values.Count() > 3)
                            almacenContainer = values[0];
                    }

                    if (almacenDestinationContainer != null &&
                        (almacenDestinationContainer.Value == almacenCurrentContainer.Value ||
                         almacenCurrentContainer.Value.Equals(almacenContainer)))
                    {
                        int numDocs = 0, numFolios = 0;
                        var documentos = new List<Document>();
                        foreach (var document in Documentselected)
                        {
                            var organization = Archivoservice.GetOrganization(document);
                            var validarOrganizacion = ArchivoSettings.Current.ValidateOrganizationInArchive;
                            if (validarOrganizacion == false || (organization != null && destinationcontainer.Organizations == organization))
                            {
                                var folios = Archivoservice.GetFolioNumber(document);
                                var archive = Archivoservice.GetCapacityContainerToArchive(destinationcontainer, folios);
                                if (archive <= 100)
                                {
                                    var doc =
                                        DocumentService.SaveDocument(Archivoservice.SetDocumentArchivo(document,
                                                                                                       destinationcontainer,
                                                                                                       almacenDestinationContainer
                                                                                                           .Value), true);
                                    documentos.Add(doc);
                                    destinationcontainer.Documents.Add(doc);
                                    numDocs++;
                                    numFolios += folios;
                                    destinationcontainer.PorcetajeUso = destinationcontainer.PorcetajeUso + folios;

                                }
                                else
                                {

                                    swDocument = true;
                                    contDocument++;


                                }
                            }
                            else
                            {
                                swOrganization = true;
                                contOrganization++;
                            }
                        }

                        if ((swOrganization) || (swDocument))
                        {
                            currentcontainer = Archivoservice.DeleteRelationsContainer(currentcontainer, documentos, false);
                            Archivoservice.SaveContainer(currentcontainer, false);
                            Archivoservice.SaveContainer(destinationcontainer, false);
                            Archivoservice.SumarJerarquia(destinationcontainer, numDocs, numFolios, 0, 0);
                            var messageWarning = "";

                            if (contOrganization != 0 || contDocument != 0)
                            {
                                if ((contOrganization < Documentselected.Count && contOrganization != 0 &&
                                     swOrganization) ||
                                    (contDocument < Documentselected.Count && contDocument != 0 && swDocument))
                                {
                                    messageWarning = "Se movieron " +
                                                     (Documentselected.Count - contOrganization - contDocument) +
                                                     " documentos con exito, ";
                                    if (contOrganization < Documentselected.Count && contOrganization != 0 &&
                                        swOrganization)
                                        messageWarning = messageWarning +
                                                         "pero (" + contOrganization +
                                                         ")documento(s)  no se pudieron mover por pertencer a Entidades productoras distintas a la del contenedor destino.";


                                    if (contDocument < Documentselected.Count && contDocument != 0 && swDocument)
                                        messageWarning = messageWarning + "pero (" + contDocument +
                                                         ")documento(s)  no se pudieron mover por que el contenedor no tiene espacio para guardar";

                                    TempData[MessageType.Warning] = messageWarning;
                                }
                                else
                                {
                                    if (contOrganization == Documentselected.Count)
                                        TempData[MessageType.Error] =
                                            "Los documentos no fueron agregados, verifique que los documentos pertenezcan a la entidad productora " +
                                            currentcontainer.Organizations.Name;
                                    else
                                    {
                                        if (contDocument == Documentselected.Count)
                                            TempData[MessageType.Error] =
                                                "Los documentos no fueron agregados, el contenedor " +
                                                destinationcontainer.Name + " ha llegado a su límete";
                                    }
                                }
                            }
                        }
                        else
                        {
                            TempData[MessageType.Success] = "Los documentos fueron movidos exitosamente";
                        }
                    }
                    else
                    {
                        var nombreAlmacen = Archivoservice.GetNombreAlmacen(almacenDestinationContainer.Value);

                        TempData[MessageType.Error] =
                            "Está intentando guardar datos del " + nombreAlmacen +
                            " en un contenedor que no pertenece a este almacen, por favor verifique su información";
                    }
                }
                else
                {
                    TempData[MessageType.Error] =
                        "El Contenedor " + destinationcontainer.Name +
                        " no permite archivar documentos, intente con otro contenedor que sí lo permita  (ej: Caja)";
                }
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Archivo, InvalidDestContainerBorrowed",
                                                                         this.Resource("Archivo, Mover").ToLower());
            }

            return RedirectToAction("Explore", "Containers", new { area = "Archivo", Id = model.DestinationContainer.Code });

        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MoveCaseFolderTo(ContainerListViewModel model)
        {
            var caseFoldersSelected = new List<ArchiveViewerEntity>();
            var currentcontainer = (Container)model.CurrentContainer;

            var sourceCaseFolders = this.GetCaseFolderActiveAndInactive(currentcontainer.CaseFolders, currentcontainer.FoldersCompressed);
            caseFoldersSelected.BindCheckBoxList("ids_check", this.ValueProvider, x => sourceCaseFolders.FirstOrDefault(f => f.Id == x), this);

            var destinationcontainer = (Container)model.DestinationContainer;
            var entitytype = (ContainerType)destinationcontainer.EntityType;

            var almacenDestinationContainer = destinationcontainer.GetFieldValue("Cod.Archivo.Almacen");
            var almacenCurrentContainer = currentcontainer.GetFieldValue("Cod.Archivo.Almacen");

            var isBorrowed = ServiceService.IsContainerBorrowed((Container)model.DestinationContainer);

            if (!isBorrowed)
            {
                var almacenContainer = "";
                var almacenValues = ArchivoSettings.Current.TipoArchivo;
                if (almacenValues != null)
                {
                    var values = almacenValues.Split(',');
                    if (values.Count() > 3)
                        almacenContainer = values[0];
                }

                if (almacenDestinationContainer != null &&
                    (almacenDestinationContainer.Value == almacenCurrentContainer.Value ||
                        almacenCurrentContainer.Value.Equals(almacenContainer)))
                {
                    currentcontainer = Archivoservice.DeleteRelationsContainer(currentcontainer, caseFoldersSelected, false);

                    foreach (var item in caseFoldersSelected)
                    {
                        if (item.IsInactive)
                        {
                            var fInactive = CompressService.GetFolderCompressed(item.Id);

                            currentcontainer.FoldersCompressed.Remove(fInactive);
                            destinationcontainer.FoldersCompressed.Add(fInactive);
                        }
                        else
                        {
                            var expediente = DocumentService.GetCaseFolder(item.Id);
                            if (expediente != null)
                            {
                                expediente.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), GetAlmacenParaExpediente(almacenCurrentContainer.Value));
                                expediente.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"), destinationcontainer.Code);
                                expediente.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Signatura"), destinationcontainer.Id.ToString());

                                destinationcontainer.CaseFolders.Add(expediente);
                            }
                        }
                    }

                    TempData[MessageType.Success] = "Los expedientes fueron movidos exitosamente";
                }
                else
                {
                    var nombreAlmacen = Archivoservice.GetNombreAlmacen(almacenDestinationContainer.Value);

                    TempData[MessageType.Error] =
                        "Está intentando guardar datos del " + nombreAlmacen +
                        " en un contenedor que no pertenece a este almacen, por favor verifique su información";
                }
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Archivo, InvalidDestContainerBorrowed",
                                                                         this.Resource("Archivo, Mover").ToLower());
            }

            return RedirectToAction("ListCaseFolders", "Containers", new { area = "Archivo", Id = model.DestinationContainer.Code });

        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult AssignCaseFolderToContainer(Guid containerId, string codeCaseFolder, string codeField)
        {
            if (containerId != Guid.Empty && !string.IsNullOrEmpty(codeCaseFolder))
            {
                var container = Archivoservice.GetContainer(containerId);
                var caseFolder = DocumentService.GetCaseFolder(codeCaseFolder);
                
                if (caseFolder != null)
                {
                    if (int.TryParse(codeField, out int _idField))
                    {
                        var field = FieldService.GetField(_idField);

                        if (field != null)
                        {
                            var sourceCaseFolders = this.GetCaseFolderActiveAndInactive(new List<CaseFolder>() { caseFolder }, new List<FolderCompressed>());

                            var fieldValue = caseFolder.GetFieldValue(field.Code);

                            var currentContainerId = fieldValue != null ? fieldValue.RawValue : string.Empty;

                            var fieldCodAlmacen = caseFolder.GetFieldValue("Exp.UbicFisica.SignaturaCaja");
                            if (fieldCodAlmacen != null)
                            {
                                var containerCodAlmacen = Archivoservice.GetContainer(fieldCodAlmacen.RawValue);

                                if (containerCodAlmacen != null)
                                {
                                    var almacenCurrentContainer = containerCodAlmacen.GetFieldValue("Cod.Archivo.Almacen");
                                    Archivoservice.DeleteRelationsContainer(containerCodAlmacen, sourceCaseFolders, false);
                                    caseFolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), GetAlmacenParaExpediente(almacenCurrentContainer.Value));
                                }
                            }

                            if (Guid.TryParse(currentContainerId, out Guid _idCurrent))
                            {
                                var currentContainer = Archivoservice.GetContainer(_idCurrent);
                                if (currentContainer != null)
                                {
                                    var almacenCurrentContainer = currentContainer.GetFieldValue("Cod.Archivo.Almacen");
                                    Archivoservice.DeleteRelationsContainer(currentContainer, sourceCaseFolders, false);
                                    caseFolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), GetAlmacenParaExpediente(almacenCurrentContainer.Value));
                                }
                            }

                            if (container != null && !container.CaseFolders.Contains(caseFolder))
                            {
                                caseFolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"), container.Code);
                                caseFolder.SetFieldValue(field, container.Id.ToString());

                                container.CaseFolders.Add(caseFolder);
                            }
                        }
                    }
                }
            }

            return Json(new { state = true });
        }


        [IsVisible]
        [RequiresPermission("")]
        public ActionResult validateXMLRebuildPermission(string id)
        {
            if (!(HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)))
            {
                throw new UnauthorizedAccessException(this.Resource("Messages, UnauthorizedContent"));
            }

            List<StaticContent> contents;

            if (!id.IsGuid())
            {
                List<StaticContent> contentList = ContentsService.FindAllContents().Where(x => x.Code == id).ToList();
                var folders = contentList.FindAll(x => x.GetType().Name.ToLower() != "document");
                contents = folders;
            }
            else
            {
                var guidId = new Guid(id);
                contents = (from c in (ContentsService.FindAllContents().Where(x => x.Id == guidId).ToList()) where c.GetType().Name.ToLower() != "document" select c).ToList();
            }

            if (!contents.Any()) return Json(false, JsonRequestBehavior.AllowGet);

            var uncPath = ConfigurationManager.AppSettings["UNCDataPath"];
            var path = string.Empty;
            const string directory = "Logs\\RebuildPermissions";
            if (!string.IsNullOrEmpty(uncPath))
            {
                path = System.IO.Path.Combine(uncPath, directory);
            }
            else
            {
                var dataPath = ConfigurationManager.AppSettings["dataPath"];

                if (!string.IsNullOrEmpty(dataPath))
                {
                    path = System.IO.Path.Combine(dataPath.Replace('/', '\\').Replace("~\\", HttpContext.Request.PhysicalApplicationPath), directory);
                }
            }

            foreach (var content in contents)
            {
                string ruta = System.IO.Path.Combine(path, content.Id.ToString());
                System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(ruta);
                if (System.IO.Directory.Exists(ruta))
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(false, JsonRequestBehavior.AllowGet);
        }

        [IsVisible]
        [RequiresPermission("")]
        public ActionResult RebuildContentPermission(string id, bool json = false, bool continueJob = false)
        {
            if (!(HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)))
            {
                throw new UnauthorizedAccessException(this.Resource("Messages, UnauthorizedContent"));
            }

            StaticContent content = null;
            object resultLots = null;

            if (Guid.TryParse(id, out var guidId))
            {
                //content = ContentsService.GetContent(guidId);
                foreach (var item in ContentsService.FindAllContentsQueryOver().Where((X) => X.Id == guidId).List())
                {
                    if (item is Container)
                    {
                        content = item;
                        break;
                    }

                    content = item;
                }
            }
            else
            {
                //content = ContentsService.GetContentByCode(id);
                foreach (var item in ContentsService.FindAllContentsQueryOver().Where((X) => X.Code == id).List())
                {
                    if (item is Container)
                    {
                        content = item;
                        break;
                    }

                    content = item;
                }

            }

            if (content != null)
            {
                if (continueJob)
                {
                    resultLots = authorizationService.RebuildBatchPermissions(content);
                }
                else
                {
                    var isFolder = content.GetType().Name.ToLower() == "casefolder" || content.GetType().Name.ToLower() == "folder";
                    var contents = ContentsService.FindContentsByCode(content.Code);
                    foreach (var contentVersion in contents)
                    {
                        // - Tiquet #5257
                        ContentService.InheritPermissionsStaticContent(contentVersion); 
                        authorizationService.DeleteInheritPermissionCacheChildren(contentVersion, true); 
                        authorizationService.RebuildPermissionCacheChildren(contentVersion, true); 

                        ContentsService.SaveContent(contentVersion);
                        searchService.SimpleRebuildIndexs("RebuildPermissions", new object[] { contentVersion }, 1, 1);
                    }

                    if (isFolder)
                    {
                        authorizationService.GenerateXMLToRebuildBatchPermissions(content);
                        return Json(true, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            else
            {
                return Json(new { text = "Error, no se ha encontrado ningún contenido con ese código.", completed = true }, JsonRequestBehavior.AllowGet);
            }

            if (resultLots != null)
            {
                return Json(resultLots, JsonRequestBehavior.AllowGet);
            }

            if (json)
            {
                return Json(new { text = "Se han recalculado contenidos.", completed = true }, JsonRequestBehavior.AllowGet);
            }
            return new ContentResult { Content = "Cache de permisos reconstruida con éxito", ContentType = "text/plain" };
        }

        private string GetAlmacenParaExpediente(string almacenContainer)
        {
            var tipoAlmacenExpValues = ArchivoSettings.Current.TipoAlmacenExp;
            var tipoAlmacenContainerValues = ArchivoSettings.Current.TipoArchivo;
            if (tipoAlmacenExpValues != null && tipoAlmacenContainerValues != null)
            {
                var valuesExp = tipoAlmacenExpValues.Split(',');
                var valuesConta = tipoAlmacenContainerValues.Split(',');
                if (valuesExp.Count() > 3 && valuesConta.Count() > 3)
                {
                    if (almacenContainer.Equals(valuesConta[0])) return valuesExp[4];
                    if (almacenContainer.Equals(valuesConta[1])) return valuesExp[1];
                    if (almacenContainer.Equals(valuesConta[2])) return valuesExp[2];
                    if (almacenContainer.Equals(valuesConta[3])) return valuesExp[3];
                }
            }
            return "";
        }

        [RequiresPermission("View")]
        public JsonResult UbicarEnContenedor(string documentId)
        {
            var result = new List<object>();
            var document = DocumentService.GetDocument(new Guid(documentId));
            var estadoValues = ArchivoSettings.Current.EstadoPrestamoDoc;
            var estadoNoAlmacenado = "";
            if (estadoValues != null)
            {
                var values = estadoValues.Split(',');
                if (values.Count() > 2)
                {
                    estadoNoAlmacenado = values[0];
                }
            }

            var estadoPrestamo = document.GetFieldValue("Doc.DatosUbicFisica.Estado");
            var signaturaTopografica = document.GetFieldValue("Doc.DatosUbicFisica.CodContenedor");

            if (estadoPrestamo != null && signaturaTopografica != null)
            {
                if (!string.IsNullOrEmpty(estadoPrestamo.Value) && !estadoPrestamo.Value.Equals(estadoNoAlmacenado) &&
                    !string.IsNullOrEmpty(signaturaTopografica.Value))
                {
                    result.Add(new
                    {
                        isArchived = true,
                        href =
                            Url.Action("Explore", "Containers", new {area = "Archivo", Id = signaturaTopografica.Value}),
                        alt = "",
                        classes = string.Format("{0} {1}", "container", ""),
                        isBorrowing = ServiceService.IsBorrowing(document)
                    });
                }
                else
                {
                    result.Add(new
                    {
                        isArchived = false,
                        href = "",
                        alt = "",
                        classes = string.Format("{0} {1}", "container", ""),

                    });
                }
            }
            else
            {
                result.Add(new
                    {
                        isArchived = false,
                        href = "",
                        alt = "",
                        classes = string.Format("{0} {1}", "container", ""),

                    });
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [RequiresPermission("View")]
        public JsonResult IsCaseFolderArchive(string caseFolderId)
        {
            var result = new List<object>();
            var caseFolder = DocumentService.GetCaseFolder(new Guid(caseFolderId));
            var estadoValues = ArchivoSettings.Current.EstadoPrestamoExp;
            var estadoNoAlmacenado = "";
            if (estadoValues != null)
            {
                var values = estadoValues.Split(',');
                if (values.Count() > 2)
                {
                    estadoNoAlmacenado = values[0];
                }
            }

            var estadoPrestamo = caseFolder.GetFieldValue("Exp.UbicFisica.EstadoPrest");
            var signaturaTopografica = caseFolder.GetFieldValue("Exp.UbicFisica.Signatura");
            var codigoCaja = caseFolder.GetFieldValue("Exp.UbicFisica.SignaturaCaja");

            if (estadoPrestamo != null && estadoPrestamo.Value != null && !estadoPrestamo.Value.Equals(estadoNoAlmacenado) && signaturaTopografica != null && signaturaTopografica.Value != null &&
                !signaturaTopografica.Value.Equals(string.Empty))
            {
                result.Add(new
                {
                    isArchived = true,
                    href = Url.Action("Explore", "Containers", new { area = "Archivo", Id = signaturaTopografica.Value }),
                    alt = codigoCaja != null ? codigoCaja.Value : "",
                    classes = string.Format("{0} {1}", "container", ""),
                    isBorrowing = ServiceService.IsBorrowing(caseFolder)
                });
            }

            else
            {
                result.Add(new
                {
                    isArchived = false,
                    href = "",
                    alt = "",
                    classes = string.Format("{0} {1}", "container", ""),

                });
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public void crearContenedores(Guid padre)
        {
            //Creamos las filas
            for (int i = 0; i < 3; i++)
            {
                string nFila = "";
                switch (i)
                {
                    case 0:
                        nFila = "A";
                        break;
                    case 1:
                        nFila = "B";
                        break;
                    case 2:
                        nFila = "C";
                        break;
                }
                var containerFila = new Container
                {
                    Name = "Fila " + nFila,
                    Code = "F." + nFila,
                    Title = new CultureString("es-ES", "Fila " + nFila),
                    IsArchived = false,
                    IsClosed = false,
                    Parent = Archivoservice.GetContainer(padre),
                    ParentContainer = Archivoservice.GetContainer(padre),
                    EntityType = null
                };
                var PFila = Archivoservice.SaveContainer(containerFila, false);

                //por cada fila son 3 modulos
                for (int j = 0; j < 3; j++)
                {
                    var containerModulo = new Container
                    {
                        Name = "Módulo " + (j + 1),
                        Code = "M." + (j + 1),
                        Title = new CultureString("es-ES", "Módulo " + (j + 1)),
                        IsArchived = false,
                        IsClosed = false,
                        Parent = PFila,
                        ParentContainer = PFila,
                        EntityType = null
                    };
                    var PModulo = Archivoservice.SaveContainer(containerModulo, false);

                    for (int k = 0; k < 3; k++)
                    {
                        string nBandeja = "";
                        switch (k)
                        {
                            case 0:
                                nBandeja = "Superior";
                                break;
                            case 1:
                                nBandeja = "Media";
                                break;
                            case 2:
                                nBandeja = "Inferior";
                                break;
                        }
                        var containerBandeja = new Container
                        {
                            Name = "Bandeja " + nBandeja,
                            Code = "B." + nBandeja,
                            Title = new CultureString("es-ES", "Bandeja " + nBandeja),
                            IsArchived = false,
                            IsClosed = false,
                            Parent = PModulo,
                            ParentContainer = PModulo,
                            EntityType = null
                        };
                    }

                }
            }
        }
        [RequiresPermission("Edit")]
        [HttpGet]
        public ActionResult EditContainerType(ContainerFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Container), model.Id);
            }

            LoadFormModelData(model);
            model.AllContainerTypes = Archivoservice.FindContainerTypeHierchice(model.Item.Parent.EntityType.Code, "up", model.Item.EntityType.Code);

            model.PageInfo = GetChangeCaseFolderTypePageInfo(model);

            return View("ChangeContainerType", model);
        }

        [RequiresPermission("Edit")]
        [HttpPost]
        public ActionResult ChangeContainerType(ContainerFormViewModel model)
        {
            var container = LoadItem(model);
            if (model.Item.Organizations != null)
            {
                container.Organizations = model.Item.Organizations;
            }
            else
            {
                model.Almacen = string.Empty;
            }
            if (container == null)
            {
                throw new ResourceNotFoundException(typeof(Container), model.Id);
            }

            model.PageInfo = GetChangeCaseFolderTypePageInfo(model);

            var result = Archivoservice.ChangeContainerType(container, (ContainerType)model.Item.EntityType, this, model.Almacen);

            if (result.IsSuccess)
            {
                if (string.IsNullOrEmpty(result.Message))
                {
                    TempData[MessageType.Success] = this.Resource("Archivo, ChangeContainerTypeOK");
                }
                else
                {
                    TempData[MessageType.Success] = result.Message;
                }
            }
            else
            {
                TempData[MessageType.Error] = result.Message;
                if (result.Message.Contains("organiza"))
                    ModelState.AddModelError("hOrganizations", this.Resource("Archivo, organizationNull"));
                return RedirectToAction("EditContainerType", new { Id = model.Id, ContainerType = model.Item.EntityType.Id });
            }

            return RedirectToAction("Show", new { Id = model.Id });
        }

        private PageInfo GetChangeCaseFolderTypePageInfo(ContainerFormViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0} : {1}", this.Resource("Document, ChangeCaseFolderType"), model.Item.Title.SingleString)
            };
        }
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Close")]
        public ActionResult CloseContainer(ContainerFormViewModel model)
        {
            if (!model.Item.IsProtected)
            {
                Archivoservice.CloseContainer(Archivoservice.GetContainer(model.Id));
            }

            return RedirectToAction("Show", "Containers", new { Id = model.Id });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("AvoidClousure")]
        public ActionResult AvoidClousure(ContainerFormViewModel model)
        {
            Archivoservice.OpenContainer(Archivoservice.GetContainer(model.Id));

            return RedirectToAction("Show", "Containers", new { Id = model.Id });
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupLink(ContainerFormViewModel model)
        {
            return View("PopupContainerLink", model);
        }
        public static IList<RelatedAction> GetContainerFormRightTabs(Controller controller, Container container, string selectedTab)
        {

            var relatedActions = new List<RelatedAction>();
            var routeValues = new RouteValueDictionary();

            routeValues.Add("itemId", container.Id);
            routeValues.Add("containerId", container.Id);
            routeValues.Add("Id", container.Id);


            var selectedHistory = string.Empty;
            var selectedPermission = string.Empty;
            var selectedCaseFolders = string.Empty;

            var totalCaseFolders = (container.CaseFolders != null ? container.CaseFolders.Count() : 0) + (container.FoldersCompressed != null ? container.FoldersCompressed.Count() : 0);

            switch (selectedTab)
            {

                case "History":
                    selectedHistory = "selected";
                    break;
                case "Permission":
                    selectedPermission = "selected";
                    break;
                case "CaseFolders":
                    selectedCaseFolders = "selected";
                    break;

            }

            relatedActions.Add(
                   new RelatedAction(string.Format("{0} ({1})",controller.Resource("Core, CaseFolders"), totalCaseFolders), controller.Url.Action("ListCaseFolders", "Containers", new { Id = container.Code }), new { Class = selectedCaseFolders }, string.Empty)
               );

            if (container.Parent != null)
            {
                relatedActions.Add(
                    new RelatedAction(controller.Resource("Core, Permissions"),
                                      controller.Url.Action("Show", "ContainerPermission", new { Id = container.Code }),
                                      new { Class = selectedPermission }, string.Empty)
                    );

            }

            relatedActions.Add(
                   new RelatedAction(controller.Resource("Document, History"), controller.Url.Action("Show", "ContainerHistory", new { Id = container.Code }), new { Class = selectedHistory }, string.Empty)
               );

            return relatedActions;
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult ListCaseFolders(ContainerFormViewModel model)
        {
            model.Item = this.LoadItem(model);
            model.SelectedTab = "CaseFolders";

            if (model.Item != null)
            {
                model.DropDownActions = GetContainerDropDownActions(true);
            }

            model.StaticPageInfo = this.GetStaticPageInfo();
            this.LoadFormModelData(model);

            model.RigthTabsActions = GetFormRightTabs(model);
            model.LeftTabsActions = GetFormLeftTabs(model);
            model.RelatedActions = this.GetFormRelatedActions(model);
            model.ButtonActions = this.GetFormActions(model);
            model.CancelAction = this.GetCancelAction(model);
            model.ResultContents = this.GetCaseFolderActiveAndInactive(model.Item.CaseFolders, model.Item.FoldersCompressed);

            model.PageInfo = this.GetPageInfo(model);

            return View("ListCaseFolders", model);
        }

        private List<ArchiveViewerEntity> GetCaseFolderActiveAndInactive(IList<CaseFolder> caseFolders, IList<FolderCompressed> folderCompresseds)
        {
            var resultContents = new List<ArchiveViewerEntity>();

            if (caseFolders.Any())
            {
                var result = caseFolders.Select(x => new ArchiveViewerEntity()
                {
                    Id = x.Id,
                    Title = x.Title.ToString(),
                    Code = x.Code,
                    TypeTitle = x.EntityType.Name.ToString(),
                    TypeCode = x.EntityType.Code,
                    Entity = x.EntityType.Entity,
                    FolderParentId = x.Parent != null ? x.Parent.Id : Guid.Empty,
                    FolderParentCode = x.Parent != null ? x.Parent.Code : string.Empty,
                    FolderParentTitle = x.Parent != null ? x.Parent.Name : string.Empty,
                    FolderParentEntity = x.Parent != null ? x.Parent.EntityType.Entity : string.Empty,
                    WorkflowState = x.WorkflowState,
                    DateModified = x.DateModified,
                    EntidadProductora = OrganizationName(x),
                    IsInactive = false
                });

                if (result.Any())
                {
                    resultContents.AddRange(result);
                }
            }

            if (folderCompresseds.Any())
            {
                var result = folderCompresseds.Select(x => new ArchiveViewerEntity()
                {
                    Id = x.Id,
                    Title = x.Name,
                    Code = x.Code,
                    TypeTitle = x.FolderTypeCompressed != null ? x.FolderTypeCompressed.Name : x.TrdId != Guid.Empty ? x.Trd.Name : string.Empty,
                    TypeCode = x.FolderTypeCompressed != null ? x.FolderTypeCompressed.Code : x.TrdId != Guid.Empty ? x.Trd.Code : string.Empty,
                    Entity = x.FolderTypeCompressed != null ? x.FolderTypeCompressed.Entity : x.TrdId != Guid.Empty ? x.Trd.EntityTypeRef.Entity : "casefolder",
                    FolderParentId = x.ParentCompressed != null ? x.ParentCompressed.Id : Guid.Empty,
                    FolderParentCode = x.ParentCompressed != null ? x.ParentCompressed.Code : string.Empty,
                    FolderParentTitle = x.ParentCompressed != null ? x.ParentCompressed.Name : string.Empty,
                    FolderParentEntity = x.ParentCompressed != null && x.ParentCompressed.FolderTypeCompressed != null ?
                        x.ParentCompressed.FolderTypeCompressed.Entity : x.ParentCompressed != null && x.ParentCompressed.TrdId != Guid.Empty ? x.ParentCompressed.Trd.EntityTypeRef.Entity : "casefolder",
                    WorkflowState = string.Empty,
                    DateModified = x.DateModified,
                    IsInactive = true
                });

                if (result.Any())
                {
                    resultContents.AddRange(result);
                }
            }

            return resultContents;
        }
        private string OrganizationName(Document document)
        {
            var ArchivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            return ArchivoService.GetOrganizationName(document);

        }

        private string OrganizationName(CaseFolder caseFolder)
        {
            var ArchivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            return ArchivoService.GetOrganizationName(caseFolder);

        }

        private ListInfo GetStaticPageInfo()
        {
            var staticPageInfo = new ListInfo();

            int documentpage;

            staticPageInfo.Page = int.TryParse(Request.QueryString["documentpage"], out documentpage)
                                               ? documentpage
                                               : 1;

            int documentpageSize;

            staticPageInfo.PageSize = int.TryParse(Request.QueryString["documentpageSize"],
                                                            out documentpageSize)
                                                   ? documentpageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;

            return staticPageInfo;
        }

        protected IList<RelatedAction> GetContainerFormLeftTabs(ContainerFormViewModel model)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var formLeftTabs = new List<RelatedAction>();
            if (model.Item.Id != Guid.Empty || !model.Item.Code.IsNullOrEmpty())
            {
                formLeftTabs.Add(new RelatedAction(string.Empty, "Core,BasicData", "Containers", "Show",
                                                   string.Format("id={0}", model.Item.Code), "class=" + string.Empty));

            }
            if (customFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                formLeftTabs.Add(
                    new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show", "Containers", new { Id = model.Item.Code, selectedTab = "tabMetadata" }), string.Empty)
                                                     );
            }


            return formLeftTabs;
        }
        [RequiresPermission("View")]
        public virtual ActionResult ExportHistoryToPdf(string id)
        {
            if (id.IsGuid())
            {
                var container = Archivoservice.GetContainer(new Guid(id));

                if (container != null)
                {
                    return new PdfContainerGenerator(container, this);
                }
            }

            return RedirectToAction("Show", "Containers", new { Id = id, area = "Archivo" });
        }

        [RequiresPermission("View")]
        public ActionResult UpdateNumberOfContents(ContainerViewModel model)
        {
            model.PageInfo = new PageInfo();
            model.PageInfo.Title = "Informe de bodegas";
            model.PageInfo.Header = "Informe de bodegas";

            model.ListInfo = new ListInfo { Page = 1, PageSize = 100 };
            model.ListInfo.SetDefaults("Name", true);


            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (!ModelState.IsValid)
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }


            if (model.InitImport > 0 && model.BatchSizeImport > 0)
            {
                //Buscar los hijos que tenga el contenedor actual
                var pathLog = ArchivoService.GetFilePath("log.txt");
                try
                {
                    var fin = Archivoservice.CargarInformePorCantidad(model.InitImport, model.BatchSizeImport);
                    var result = new
                                     {
                                         initial = model.InitImport + model.BatchSizeImport,
                                         batchSizeValue = model.BatchSizeImport,
                                         finn = fin
                                     };

                    var log = "Actualizado desde " + model.InitImport + " hasta " +
                              (model.InitImport + model.BatchSizeImport - 1);
                    using (var file = new StreamWriter(pathLog, true))
                    {
                        file.WriteLine("[" + DateTime.Now + "] " + log);
                    }
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                catch (Exception)
                {
                    var result = new
                    {
                        initial = model.InitImport + model.BatchSizeImport,
                        batchSizeValue = model.BatchSizeImport,
                        finn = false
                    };

                    var log = "Error al actualizar desde " + model.InitImport + " hasta " +
                              (model.InitImport + model.BatchSizeImport - 1);
                    using (var file = new StreamWriter(pathLog, true))
                    {
                        file.WriteLine("[" + DateTime.Now + "] " + log);
                    }
                    return Json(result, JsonRequestBehavior.AllowGet);
                }


            }


            return View("UpdateNumberOfContents", model);
        }

        [RequiresPermission("View")]
        public ActionResult Informe(ContainerListViewModel model)
        {
            model.PageInfo = new PageInfo();
            model.PageInfo.Title = "Informe de bodegas";
            model.PageInfo.Header = "Informe de bodegas";

            model.ListInfo = new ListInfo { Page = 1, PageSize = 100 };
            model.ListInfo.SetDefaults("Name", true);

            model.InformeFilter = BindFilterInforme();

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (!ModelState.IsValid)
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            //Buscar los hijos que tenga el contenedor actual
            Archivoservice.CargarInformePorCantidad(272000, 1);

            return View("Informe", model);
        }

        public ImportCsvModel MoverDocumentoAContenedor(ImportCsvModel model, Document document, string content1, int numLinea)
        {
            var destinationcontainer = Archivoservice.GetContainer(content1);
            if (destinationcontainer != null)
            {
                var entitytype = (ContainerType)destinationcontainer.EntityType;
                if (entitytype.Code != "06" && entitytype.Code != "07")
                {
                    model.ResultMessages.Add(string.Format("Línea {0}: El documento {1} solo puede ser movido a Folders y Subfolders ", numLinea.ToString("00"), content1));

                }
                else
                {
                    int contDocument = 0, contOrganization = 0;
                    bool swOrganization = false, swDocument = false;
                    var currentcontainer = Archivoservice.GetContainer(document);


                    var almacenDestinationContainer = destinationcontainer.GetFieldValue("Cod.Archivo.Almacen");
                    var almacenCurrentContainer = currentcontainer.GetFieldValue("Cod.Archivo.Almacen");
                    var isBorrowed = ServiceService.IsContainerBorrowed(destinationcontainer);
                    if (!isBorrowed)
                    {


                        if (entitytype != null && entitytype.AllowsDocuments)
                        {
                            var almacenContainer = "";
                            var almacenValues = ArchivoSettings.Current.TipoArchivo;
                            if (almacenValues != null)
                            {
                                var values = almacenValues.Split(',');
                                if (values.Count() > 3)
                                    almacenContainer = values[0];
                            }

                            if (almacenDestinationContainer != null && (almacenDestinationContainer.Value == almacenCurrentContainer.Value || almacenCurrentContainer.Value.Equals(almacenContainer)))
                            {
                                var organization = Archivoservice.GetOrganization(document);
                                var validarOrganizacion = ArchivoSettings.Current.ValidateOrganizationInArchive;
                                if (validarOrganizacion == false || (organization != null && destinationcontainer.Organizations == organization))
                                {
                                    var folios = Archivoservice.GetFolioNumber(document);
                                    var archive = Archivoservice.GetCapacityContainerToArchive(destinationcontainer, folios);
                                    if (archive <= 100)
                                    {
                                        currentcontainer = Archivoservice.DeleteRelationsContainer(currentcontainer, new List<Document> { document }, false);
                                        var doc = DocumentService.SaveDocument(Archivoservice.SetDocumentArchivo(document, destinationcontainer, almacenDestinationContainer.Value), true);
                                        destinationcontainer.Documents.Add(doc);

                                        destinationcontainer.PorcetajeUso = destinationcontainer.PorcetajeUso + folios;
                                        Archivoservice.SumarJerarquia(destinationcontainer, 1, folios, 0, 0);
                                        model.MoveOks++;
                                    }
                                    else
                                    {
                                        swDocument = true;
                                        contDocument++;
                                    }
                                }
                                else
                                {
                                    swOrganization = true;
                                    contOrganization++;
                                }

                                Archivoservice.SaveContainer(destinationcontainer, false);
                                if ((swOrganization) || (swDocument))
                                {
                                    if (contOrganization == 1)
                                        model.ResultMessages.Add(string.Format("Línea {0}: El documento {1} no fue movido, verifique que pertenezca a la entidad productora que el contenedor {2}", numLinea.ToString("00"), content1, currentcontainer.Organizations.Name));
                                    else
                                    {
                                        if (contDocument == 1)
                                            model.ResultMessages.Add(string.Format("Línea {0}: El documento {1} no fue agregado, el contenedor {2} ha llegado a su límite", numLinea.ToString("00"), content1, currentcontainer.Organizations.Code));
                                    }
                                }
                            }
                            else
                            {
                                model.ResultMessages.Add(string.Format("Línea {0}: El documento {1} no fue agregado, su almacén es diferente al del contenedor {2}", numLinea.ToString("00"), content1, destinationcontainer.Code));
                            }
                        }
                        else
                        {
                            model.ResultMessages.Add(string.Format("Línea {0}: El Contenedor {1} no permite archivar documentos, intente con otro contenedor que sí lo permita  (ej: Caja)", numLinea.ToString("00"), destinationcontainer.Code));
                        }
                    }
                    else
                    {
                        model.ResultMessages.Add("Línea " + numLinea.ToString("00") + ": " + this.Resource("Archivo, InvalidDestContainerBorrowed", this.Resource("Archivo, Mover").ToLower()));
                    }
                }
            }
            else
            {
                model.ResultMessages.Add("Línea " + numLinea.ToString("00") + ": " + this.Resource("Archivo, ContainerNoExist", content1));
            }

            return model;
        }

        public ImportCsvModel MoverContenedorAlMismoTipo(ImportCsvModel model, Container container1, Container container2, FieldValue almacenDestinationContainer, int capacidadRestantePadre, int numLinea)
        {
            int contDocument = 0, contOrganization = 0;
            bool swOrganization = false, swDocument = false;
            string resultadoHijo = "";
            string resultadosHijos = "";
            var containerChildren = container1.Children;
            var organizacionPadre = container2.Organizations;
            var typeContainer2 = container2.EntityType.Code;
            if (capacidadRestantePadre < containerChildren.Count)
            {
                model.ResultMessages.Add(
                    string.Format(
                        "Línea {0}: Atención! Se sobrepasó la capacidad disponible para el contenedor {1}, sin embargo el contenido de {2} se podrá guardar.",
                        numLinea.ToString("00"), container2.Code, container1.Code));

            }

            int numCajas = 0, numFolders = 0, numDocs = 0, numFolios = 0;
            foreach (var containerChild in containerChildren)
            {
                resultadoHijo =
                    Archivoservice.MoveContainerToContainer(containerChild,
                                                            container2,
                                                            typeContainer2,
                                                            organizacionPadre,
                                                            almacenDestinationContainer,
                                                            model.IsTest,
                                                            this, false);
                if (resultadoHijo.IsNullOrEmpty())
                {
                    switch (containerChild.EntityType.Code)
                    {
                        case "05":
                            numCajas++;
                            numFolders += containerChild.NFolders;
                            numDocs += containerChild.NDocs;
                            numFolios += containerChild.NFolios;
                            break;
                        case "06":
                            numFolders++;
                            numDocs += containerChild.NDocs;
                            numFolios += containerChild.NFolios;
                            break;
                        default:
                            numCajas += containerChild.NCajas;
                            numFolders += containerChild.NFolders;
                            numDocs += containerChild.NDocs;
                            numFolios += containerChild.NFolios;
                            break;
                    }
                }
                else
                {
                    resultadosHijos += resultadoHijo;
                }
            }
            Archivoservice.RestarJerarquia(container1, numDocs, numFolios, numCajas, numFolders);
            Archivoservice.SumarJerarquia(container2, numDocs, numFolios, numCajas, numFolders);

            if (!resultadoHijo.IsNullOrEmpty())
            {
                model.ResultMessages.Add(string.Format("Línea {0}: Error en los contenedores hijos de {1}: {2}", numLinea.ToString("00"), container1.Code,
                                                       resultadoHijo));
            }
            else
            {
                model.MoveOks++;
            }

            var almacenContainer = "";
            var almacenValues = ArchivoSettings.Current.TipoArchivo;
            if (almacenValues != null)
            {
                var values = almacenValues.Split(',');
                if (values.Count() > 3)
                    almacenContainer = values[0];
            }

            var documentos = container1.Documents;
            if (documentos.Count > 0)
            {
                var almacenCurrentContainer = container1.GetFieldValue("Cod.Archivo.Almacen");
                if (almacenDestinationContainer != null &&
                    (almacenDestinationContainer.Value == almacenCurrentContainer.Value ||
                     almacenCurrentContainer.Value.Equals(almacenContainer)))
                {

                    var organization = Archivoservice.GetOrganization(documentos.FirstOrDefault());
                    var validarOrganizacion = ArchivoSettings.Current.ValidateOrganizationInArchive;
                    if (validarOrganizacion == false || (organization != null && container2.Organizations == organization))
                    {
                        foreach (var document in documentos)
                        {
                            var folios = Archivoservice.GetFolioNumber(document);
                            var archive = Archivoservice.GetCapacityContainerToArchive(container2, folios);
                            container1 = Archivoservice.DeleteRelationsContainer(container1, new List<Document> { document }, false);
                            var doc = DocumentService.SaveDocument(
                                    Archivoservice.SetDocumentArchivo(document, container2,
                                                                      almacenDestinationContainer.Value), true);
                            container2.Documents.Add(doc);

                            container2.PorcetajeUso = container2.PorcetajeUso + folios;
                            model.MoveOks++;
                            if (archive > 100)
                            {
                                swDocument = true;
                                contDocument++;
                            }
                        }
                    }
                    else
                    {
                        swOrganization = true;
                        contOrganization++;
                    }

                    Archivoservice.SaveContainer(container2, false);
                    if ((swOrganization) || (swDocument))
                    {


                        if (contOrganization == 1)
                            model.ResultMessages.Add(
                                string.Format(
                                    "Línea {0}: Los documentos del contenedor {1} no fueron movidos, verifique que pertenezca a la entidad productora que el contenedor {2}",
                                    numLinea.ToString("00"), container1.Code, container1.Organizations.Name));
                        else
                        {
                            if (contDocument == 1)
                                model.ResultMessages.Add(
                                    string.Format(
                                        "Línea {0}: Todos los documentos se agregaron, sin embargo el contenedor {1} ha sobrepasado su capacidad",
                                        numLinea.ToString("00"), container1.Code));
                        }
                    }
                }
                else
                {
                    model.ResultMessages.Add(
                        string.Format("Línea {0}: Los documentos no fueron agregados, su almacenes son diferentes al del contenedor {1}",
                                      numLinea.ToString("00"), container1.Code));
                }
            }

            return model;
        }

        private int _init = 0;

        private int _fin = 0;

        private int _batchSize = 0;

        private bool final;

        private string _htmlMessage = "";

        private bool _busy;

        private int importCount = 0;

        private int _sizeodCSVImport = 0;

        private bool IsTest = true;

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult ImportMovements(ImportCsvModel model)
        {
            model.PageInfo = new PageInfo();
            model.PageInfo.Title = "Importador de movimientos";
            model.PageInfo.Header = "Importar movimientos";

            model.ListInfo = new ListInfo {Page = 1, PageSize = 100};
            model.ListInfo.SetDefaults("Name", true);

            model.ResultMessages = new List<string>();
            
            if(model.Csv!= null)
            {
                IsTest = model.IsTest;
                var importResult = ImportMovementsLotes(model);
                var result = new
                {
                    initial = model.initImport + model.batchSizeImport,
                    batchSizeValue = model.batchSizeImport,
                    final = importResult.final,
                    numLineas = importResult.Summary!= null? importResult.Summary[0] : "0"
                };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            return View("ImportMovements", model);
        }

        #region DashBoard Contianer
        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UpdateDataContainer()
        {
            DashboardSource dashBoardContainer;

            dashBoardContainer = GetDataFile(FILECONTAINER);

            var containers = Archivoservice.FindAllContainerQueryOver();


            if (!string.IsNullOrEmpty(dashBoardContainer.LastUpdateDate))
            {
                if (dashBoardContainer.Total >= 1 || dashBoardContainer.Data.Count >= 1)
                {
                    var lastItem = dashBoardContainer.Data.Last();
                    var currentDate = DateTime.Now.ToLocalTime();
                    var lastDay = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);

                    var dataResult = containers.WhereRestrictionOn(x => x.DateCreated).IsBetween(lastItem.Date).And(new DateTime(currentDate.Year, currentDate.Month, lastDay))
                        .SelectList(list => list
                            .SelectGroup(x => x.DateCreated)
                            .SelectCount(x => x.Id)
                        )
                        .List<object[]>()
                        .Select(x => new
                        {
                            Date = (DateTime)x[0],
                            Total = (int)x[1]
                        });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    foreach (var item in result)
                    {
                        var find = dashBoardContainer.Data.Find(x => x.Date == item.Date);

                        if (find != null)
                        {
                            if (lastItem.Date == item.Date && lastItem.Total != item.Total)
                            {
                                dashBoardContainer.Total -= lastItem.Total;
                                dashBoardContainer.Total += item.Total;
                            }

                            find.Total = item.Total;
                        }
                        else
                        {
                            dashBoardContainer.Total += item.Total;

                            dashBoardContainer.Data.Add(new DashboardData()
                            {
                                Date = item.Date,
                                DateFormat = item.DateFormat,
                                Total = item.Total
                            });
                        }
                    }

                    GetByMonthDashboard(dashBoardContainer.Data, false);

                    dashBoardContainer.Data = dashBoardContainer.Data.OrderBy(x => x.Date).ToList();
                }
            }
            else
            {
                dashBoardContainer.Total = containers.RowCount();

                if (dashBoardContainer.Total >= 1 || dashBoardContainer.Data.Count < 1)
                {
                    var dataResult = containers
                     .SelectList(list => list
                         .SelectGroup(x => x.DateCreated)
                         .SelectCount(x => x.Id)
                     )
                     .List<object[]>()
                     .Select(x => new
                     {
                         Date = (DateTime)x[0],
                         Total = (int)x[1]
                     });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    dashBoardContainer.Data = result;

                    GetByMonthDashboard(dashBoardContainer.Data);

                    dashBoardContainer.Data = dashBoardContainer.Data.OrderBy(x => x.Date).ToList();
                }
            }

            dashBoardContainer.LastUpdateDate = DateTime.Now.ToLocalTime().ToString("yyyy-MM.dd hh:mm:ss");

            var response = CreateDataFile(FILECONTAINER, dashBoardContainer);

          
            if (!response)
            {
                TempData[MessageType.Warning] = "Ha occurido un error al intentar acutalizar los datos del dashboard(documentos,expedientes,folders,inactivos)";
            }

            return Json(new { count = dashBoardContainer.Total, lastUpdateDate = dashBoardContainer.LastUpdateDate }, JsonRequestBehavior.AllowGet);
        }

        private DashboardSource GetDataFile(string pathFile)
        {
            var serializer = new XmlSerializer(typeof(DashboardSource));

            var dashboardSource = new DashboardSource();

            if (!Directory.Exists(ROUTDASHBOARD))
            {
                Directory.CreateDirectory(ROUTDASHBOARD);
            }

            bool existsFile = System.IO.File.Exists(pathFile);

            if (existsFile)
            {
                using (var stream = new FileStream(pathFile, FileMode.Open, FileAccess.Read))
                {
                    var reader = XmlReader.Create(stream);

                    try
                    {
                        dashboardSource = serializer.Deserialize(reader) as DashboardSource;
                    }
                    catch (FormatException)
                    {
                        return dashboardSource;
                    }
                    catch (XmlException)
                    {
                        return dashboardSource;
                    }
                }
            }

            return dashboardSource;
        }

        private void GetByMonthDashboard(List<DashboardData> data, bool firstTime = true)
        {
            if (data.Count >= 1)
            {
                DateTime from;
                if (firstTime)
                {
                    from = data.First().Date;
                }
                else
                {
                    from = data.Last().Date;
                }

                var to = DateTime.Now.ToLocalTime();

                var startMonth = firstTime ? 1 : from.Month;

                for (var i = from.Year; i <= to.Year; i++)
                {
                    for (var j = startMonth; j <= 12; j++)
                    {
                        var currentDate = new DateTime(i, j, 1);
                        DashboardData current;

                        current = data.Find(x => x.Date == currentDate);

                        if (current == null)
                        {
                            if (i == to.Year && j > to.Month)
                            {
                                continue;
                            }

                            data.Add(new DashboardData()
                            {
                                Date = currentDate,
                                DateFormat = currentDate.ToString("MMMM"),
                                Total = 0
                            });
                        }
                    }

                    startMonth = 1;
                }
            }
        }

        private bool CreateDataFile(string pathFile, DashboardSource dashboardSource)
        {
            XmlConfig = new XmlDocument();
            XmlConfig.XmlResolver = null;

            if (!Directory.Exists(ROUTDASHBOARD))
            {
                Directory.CreateDirectory(ROUTDASHBOARD);
            }

            try
            {
                var xml = Serialize(dashboardSource);

                XmlConfig.LoadXml(xml);
                XmlConfig.Save(pathFile);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (XmlException)
            {
                return false;
            }
        }

        private static string Serialize(object obj)
        {
            try
            {
                var serializer = new XmlSerializer(obj.GetType());

                using (var stringWriter = new StringWriter())
                {
                    serializer.Serialize(stringWriter, obj);
                    return stringWriter.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.Out.WriteLine("Error Serialize: " + ex.Message);
                return string.Empty;
            }
        }


        [RequiresPermission("View")]
        [CheckRequiresPermissionAttribute]
        [IsVisible]
        [AcceptVerbs("GET")]
        public ActionResult ShowContainer(DocumentStatisticsListViewModel model)
        {
            model.PageInfo = new PageInfo() { Title = "Informes estadísticos" };
            model.ListInfo = new ListInfo() { Page = 1, PageSize = GlobalSettings.Current.PageSize };

            var helper = GetHtmlHelper(this);

            switch (model.OptionSelected)
            {
                case "container":
                    model.PlaceholderOptionSelected = helper.Resource("Core, Containers");
                    break;
            }

            if (model.OptionSelected != "dashboard" && model.OptionSelected != "configuration")
            {
                model.GroupBy = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = model.PlaceholderOptionSelected, Value = "groupDocumentType" },
                    new SelectListItem() { Text = helper.Resource("Core, Date"), Value = "groupDate" }
                };

                if (model.OptionSelected != "author" && model.OptionSelected != "container")
                {
                    model.StateContent = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = helper.Resource("Core, Created"), Value = "contentCreated" },
                        new SelectListItem() { Text = helper.Resource("Core, Deleted"), Value = "contentDeleted" }
                    };
                }
                else
                {
                    model.StateContent = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = string.Format("{0} {1}",helper.Resource("Core, Created"), helper.Resource("Core, Document")), Value = "contentCreatedDocument" },
                        new SelectListItem() { Text = string.Format("{0} {1}",helper.Resource("Core, Deleted"), helper.Resource("Core, Document")), Value = "contentDeletedDocument" },
                        new SelectListItem() { Text = string.Format("{0} {1}",helper.Resource("Core, Created"), helper.Resource("Core, CaseFolder")), Value = "contentCreatedCasefolder" },
                        new SelectListItem() { Text = string.Format("{0} {1}",helper.Resource("Core, Deleted"), helper.Resource("Core, CaseFolder")), Value = "contentDeletedCasefolder" }

                    };
                }

                model.ConsolidateBy = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = helper.Resource("Core, Year"), Value = "consolidateYear" },
                    new SelectListItem() { Text = helper.Resource("Core, Month"), Value = "consolidateMonth" }
                };
            }

            if (!string.IsNullOrEmpty(model.OptionSelected))
            {
                return GetNameOptionAndView(model);
            }

            return View("DocumentStatistics", model);
        }

        private ActionResult GetNameOptionAndView(DocumentStatisticsListViewModel model)
        {
            IQueryOver<DocumentModuleStats, DocumentModuleStats> dataActive = null;
            IQueryOver<DocumentCompressed, DocumentCompressed> dataInactive = null;

            var endWordInactive = model.OptionSelected.EndsWith("Inactive");

            if (model.OptionSelected != "showalldata" && !string.Equals(model.OptionSelected, "dashboard", StringComparison.OrdinalIgnoreCase) && !endWordInactive)
            {
                dataActive = DocumentsStatsService.GetAllStatisticsQueryOver();
            }



            if (model.OptionSelected != "showalldataInactive" && endWordInactive)
            {
                dataInactive = CompressService.FindAllDocumentsCompressedQueryOver();
            }

            if (model.OptionSelected != "showalldata" && dataActive != null && dataActive.RowCount() >= 1)
            {
                model.LastDateTime = dataActive.SelectList(list => list
                    .SelectGroup(x => x.EventMonth)
                    ).List<DateTime>().OrderBy(x => x).First().ToString("yyyy/MM/dd");
            }

            if (model.OptionSelected != "showalldataInactive" && dataInactive != null && dataInactive.RowCount() >= 1)
            {
                model.LastDateTime = dataInactive.SelectList(list => list
                    .SelectGroup(x => x.DateCreated)
                    ).List<DateTime>().OrderBy(x => x).First().ToString("yyyy/MM/dd");
            }

            EntityTypeBase entityType = null;

            switch (model.OptionSelected.ToLower())
            {
                case "container":
                    var dt4 = dataActive?.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(x => x.ContentAuthor != "contentsMoved" && entityType.GetType() == typeof(ContainerType));//.WhereRestrictionOn(() => entityType.Id).IsIn(types);
                    model.EntityTypes = dt4?.SelectList(list => list
                        .SelectGroup(x => x.EntityType)
                        ).List<EntityTypeBase>()
                        .Select(x => new SelectListItem()
                        {
                            Value = x.Code,
                            Text = string.Format("{0}({1})", x.Name.ToString(), x.Code)
                        }).ToList();

                    return View("_Container", model);
                default:

                    model.DashBoardContainer = GetDataFile(FILECONTAINER);

                    UpdateDataAccessLog();

                    return View("_Dashboard", model);
            }
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public void UpdateDataAccessLog()
        {
            DashboardSource dashBoardAccessLog;

            dashBoardAccessLog = GetDataFile(FILEACCESSLOG);

            var accessLog = AuditService.FindAllAccessLogEntriesQueryOver();

            accessLog = accessLog.Where(x => x.Action == AccessAction.LogOn);

            if (!string.IsNullOrEmpty(dashBoardAccessLog.LastUpdateDate))
            {
                if (dashBoardAccessLog.Total >= 1)
                {
                    var lastItem = dashBoardAccessLog.Data.Last();
                    var currentDate = DateTime.Now.ToLocalTime();
                    var lastDay = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);

                    var dataResult = accessLog.WhereRestrictionOn(x => x.Date).IsBetween(lastItem.Date).And(new DateTime(currentDate.Year, currentDate.Month, lastDay))
                        .SelectList(list => list
                            .SelectGroup(x => x.Date)
                            .SelectCount(x => x.Id)
                            )
                        .List<object[]>()
                        .Select(x => new
                        {
                            Date = (DateTime)x[0],
                            Total = (int)x[1]
                        });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    foreach (var item in result)
                    {
                        var find = dashBoardAccessLog.Data.Find(x => x.Date == item.Date);

                        if (find != null)
                        {
                            if (lastItem.Date == item.Date && lastItem.Total != item.Total)
                            {
                                dashBoardAccessLog.Total -= lastItem.Total;
                                dashBoardAccessLog.Total += item.Total;
                            }

                            find.Total = item.Total;
                        }
                        else
                        {
                            dashBoardAccessLog.Data.Add(new DashboardData()
                            {
                                Date = item.Date,
                                DateFormat = item.DateFormat,
                                Total = item.Total
                            });
                        }
                    }

                    GetByMonthDashboard(dashBoardAccessLog.Data, false);

                    dashBoardAccessLog.Data = dashBoardAccessLog.Data.OrderBy(x => x.Date).ToList();
                }
            }
            else
            {
                dashBoardAccessLog.Total = accessLog.RowCount();

                if (dashBoardAccessLog.Total >= 1)
                {
                    var dataResult = accessLog
                      .SelectList(list => list
                          .SelectGroup(x => x.Date)
                          .SelectCount(x => x.Id)
                      )
                      .List<object[]>()
                      .Select(x => new
                      {
                          Date = (DateTime)x[0],
                          Total = (int)x[1]
                      });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    dashBoardAccessLog.Data = result;

                    GetByMonthDashboard(dashBoardAccessLog.Data);

                    dashBoardAccessLog.Data = dashBoardAccessLog.Data.OrderBy(x => x.Date).ToList();
                }
            }

            dashBoardAccessLog.LastUpdateDate = DateTime.Now.ToLocalTime().ToString("yyyy-MM.dd hh:mm:ss");

            CreateDataFile(FILEACCESSLOG, dashBoardAccessLog);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]

        public ActionResult UrlDataChartActiveAndInactive(ChartFilter dataManager)
        {
            var data = GetDataGroupBy(dataManager.GroupBy, dataManager.Source, dataManager.ConsolidateBy, dataManager.To, dataManager.From, dataManager.TypeCode);

            if (dataManager.GroupBy == "groupDate")
            {
                data = FillMissing(data, dataManager.TypeCode, dataManager.To, dataManager.From, dataManager.ConsolidateBy, dataManager.Source);
            }

            if (dataManager.Skip != 0)
            {
                data = data.Skip(dataManager.Skip).ToList();
            }

            if (dataManager.Take != 0)
            {
                data = data.Take(dataManager.Take).ToList();
            }

            return Json(new { result = data, count = data.Count }, JsonRequestBehavior.AllowGet);
        }

        private List<GridType> GetDataGroupBy(string groupBy,
                                             string source,
                                             string consolidateBy,
                                             DateTime to,
                                             DateTime from,
                                             string typeCode)
        {
            return GetData(source, typeCode, to, from, groupBy, consolidateBy);
        }


        private List<GridType> GetData(string source,
                                       string typeCode,
                                       DateTime to,
                                       DateTime from,
                                       string groupBy,
                                       string consolidateBy)
        {
            var inactive = source.EndsWith("Inactive");

            if (!inactive)
            {
                var dataSource = DocumentsStatsService.GetAllStatisticsQueryOver();

                EntityTypeBase entityType = null;

                if (source == "documentType")
                {
                     dataSource = dataSource.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(x => x.ContentAuthor != "contentsMoved" && entityType.GetType() == typeof(DocumentType));
                }

                if (source == "caseforlderType")
                {
                    dataSource = dataSource.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(x => x.ContentAuthor != "contentsMoved" && entityType.GetType() == typeof(CaseFolderType));
                }

                if (source == "container")
                {
                    dataSource = dataSource.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(x => x.ContentAuthor != "contentsMoved" && entityType.GetType() == typeof(ContainerType));

                }
                bool isNullTypeCode = true;

                if (!string.IsNullOrEmpty(typeCode))
                {
                    isNullTypeCode = false;

                    var arrayTypeCode = typeCode.Split(',');

                    if (source == "author")
                    {
                        dataSource = dataSource?.Where(x => x.ContentAuthor.IsIn(arrayTypeCode));
                    }
                    else
                    {
                        dataSource = dataSource?.Where(Expression.In("entityType.Code", arrayTypeCode));
                    }
                }

                dataSource = dataSource?.Where(x => x.EventMonth.IsBetween(from).And(to));

                if (groupBy == "groupDocumentType")
                {
                    if (source == "author")
                    {
                        var dataResult = dataSource?
                            .SelectList(list => list
                                .SelectGroup(x => x.ContentAuthor)
                                .SelectSum(x => x.InsertedDocumentCount)
                                .SelectSum(x => x.DeletedDocumentCount)
                                .SelectSum(x => x.InsertedCaseFolderCount)
                                .SelectSum(x => x.DeletedCaseFolderCount)
                            )
                            .List<object[]>()
                            .Select(x => new GridType()
                            {
                                ContentAuthor = (string)x[0],
                                InsertedDocumentCount = (int)x[1],
                                DeletedDocumentCount = (int)x[2],
                                InsertedCaseFolderCount = (int)x[3],
                                DeletedCaseFolderCount = (int)x[4]
                            });

                        return dataResult.ToList();
                    }
                    else
                    {
                        var dataResult = dataSource?
                        .SelectList(list => list
                            .SelectGroup(x => x.EntityType)
                            .SelectGroup(x => x.EntityTypeId)
                            .SelectSum(x => x.InsertedDocumentCount)
                            .SelectSum(x => x.DeletedDocumentCount)
                            .SelectSum(x => x.InsertedCaseFolderCount)
                            .SelectSum(x => x.DeletedCaseFolderCount)
                        )
                        .List<object[]>()
                        .Select(x => new GridType()
                        {
                            EntityTypeCode = ((EntityTypeBase)x[0]) != null ? ((EntityTypeBase)x[0]).Code : (string)x[1],
                            EntityTypeName = ((EntityTypeBase)x[0]) != null ? string.Format("{0}({1})", ((EntityTypeBase)x[0]).Name.ToString(), ((EntityTypeBase)x[0]).Code) : (string)x[1],
                            InsertedDocumentCount = (int)x[2],
                            DeletedDocumentCount = (int)x[3],
                            InsertedCaseFolderCount = (int)x[4],
                            DeletedCaseFolderCount = (int)x[5]
                        });

                        return dataResult.ToList();
                    }
                }
                else
                {
                    if (consolidateBy == "consolidateYear")
                    {
                        if (!isNullTypeCode)
                        {
                            if (source == "author")
                            {
                                var dataResult = dataSource?
                                  .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.ContentAuthor)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).Year.ToString(),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2],
                                      DeletedDocumentCount = (int)x[3],
                                      InsertedCaseFolderCount = (int)x[4],
                                      DeletedCaseFolderCount = (int)x[5]
                                  });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        ContentAuthor = group.Key.ContentAuthor,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                    }).ToList();

                                return result;
                            }
                            else
                            {
                                var dataResult = dataSource?
                                .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.EntityType)
                                    .SelectGroup(x => x.EntityTypeId)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                )
                                .List<object[]>()
                                .Select(x => new
                                {
                                    EventMonth = ((DateTime)x[0]).Year.ToString(),
                                    EntityTypeCode = ((EntityTypeBase)x[1]) != null ? ((EntityTypeBase)x[1]).Code : (string)x[2],
                                    EntityTypeName = ((EntityTypeBase)x[1]) != null ? string.Format("{0}({1})", ((EntityTypeBase)x[1]).Name.ToString(), ((EntityTypeBase)x[1]).Code) : (string)x[2],
                                    InsertedDocumentCount = (int)x[3],
                                    DeletedDocumentCount = (int)x[4],
                                    InsertedCaseFolderCount = (int)x[5],
                                    DeletedCaseFolderCount = (int)x[6]
                                });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        EntityTypeCode = group.Key.EntityTypeCode,
                                        EntityTypeName = group.Key.EntityTypeName,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                    }).ToList();

                                return result;
                            }
                        }

                        return GetDataByYear(dataSource, null);
                    }

                    if (consolidateBy == "consolidateMonth")
                    {
                        if (!isNullTypeCode)
                        {
                            if (source == "author")
                            {
                                var dataResult = dataSource?
                                  .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.ContentAuthor)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2],
                                      DeletedDocumentCount = (int)x[3],
                                      InsertedCaseFolderCount = (int)x[4],
                                      DeletedCaseFolderCount = (int)x[5]
                                  });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        ContentAuthor = group.Key.ContentAuthor,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                    }).ToList();

                                return result;
                            }
                            else
                            {
                                var dataResult = dataSource?
                                    .SelectList(list => list
                                        .SelectGroup(x => x.EventMonth)
                                        .SelectGroup(x => x.EntityType)
                                        .SelectGroup(x => x.EntityTypeId)
                                        .SelectSum(x => x.InsertedDocumentCount)
                                        .SelectSum(x => x.DeletedDocumentCount)
                                        .SelectSum(x => x.InsertedCaseFolderCount)
                                        .SelectSum(x => x.DeletedCaseFolderCount)
                                    )
                                    .List<object[]>()
                                    .Select(x => new GridType()
                                    {
                                        EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                                        EntityTypeCode = ((EntityTypeBase)x[1]) != null ? ((EntityTypeBase)x[1]).Code : (string)x[2],
                                        EntityTypeName = ((EntityTypeBase)x[1]) != null ? string.Format("{0}({1})", ((EntityTypeBase)x[1]).Name.ToString(), ((EntityTypeBase)x[1]).Code) : (string)x[2],
                                        InsertedDocumentCount = (int)x[3],
                                        DeletedDocumentCount = (int)x[4],
                                        InsertedCaseFolderCount = (int)x[5],
                                        DeletedCaseFolderCount = (int)x[6]
                                    });

                                var result = dataResult.GroupBy(x => new { Month = x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.Month,
                                        EntityTypeCode = group.Key.EntityTypeCode,
                                        EntityTypeName = group.Key.EntityTypeName,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                    }).ToList();

                                return result;
                            }
                        }

                        return GetDataByMonth(dataSource, null);
                    }

                    if (!isNullTypeCode)
                    {
                        if (source == "author")
                        {
                            var dataResult = dataSource?
                                  .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.ContentAuthor)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2],
                                      DeletedDocumentCount = (int)x[3],
                                      InsertedCaseFolderCount = (int)x[4],
                                      DeletedCaseFolderCount = (int)x[5]
                                  });

                            var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                .Select(group => new GridType()
                                {
                                    EventMonth = group.Key.EventMonth,
                                    ContentAuthor = group.Key.ContentAuthor,
                                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                    DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                    InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                    DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                }).ToList();

                            return result;
                        }
                        else
                        {
                            var dataResult = dataSource?
                                .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.EntityType)
                                    .SelectGroup(x => x.EntityTypeId)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                )
                                .List<object[]>()
                                .Select(x => new GridType()
                                {
                                    EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                                    EntityTypeCode = ((EntityTypeBase)x[1]) != null ? ((EntityTypeBase)x[1]).Code : (string)x[2],
                                    EntityTypeName = ((EntityTypeBase)x[1]) != null ? string.Format("{0}({1})", ((EntityTypeBase)x[1]).Name.ToString(), ((EntityTypeBase)x[1]).Code) : (string)x[2],
                                    InsertedDocumentCount = (int)x[3],
                                    DeletedDocumentCount = (int)x[4],
                                    InsertedCaseFolderCount = (int)x[5],
                                    DeletedCaseFolderCount = (int)x[6]
                                });

                            var result = dataResult.GroupBy(x => new { Fecha = x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                .Select(group => new GridType()
                                {
                                    EventMonth = group.Key.Fecha,
                                    EntityTypeCode = group.Key.EntityTypeCode,
                                    EntityTypeName = group.Key.EntityTypeName,
                                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                    DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                    InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                    DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                }).ToList();

                            return result;
                        }
                    }

                    return GetDataByFecha(dataSource, null);
                }
            }
            else
            {
                var dataSource = CompressService.FindAllDocumentsCompressedQueryOver();

                bool isNullTypeCode = true;

                if (!string.IsNullOrEmpty(typeCode))
                {
                    isNullTypeCode = false;

                    var arrayTypeCode = typeCode.Split(',');

                    if (source == "authorInactive")
                    {
                        dataSource = dataSource.Where(x => x.Author.IsIn(arrayTypeCode));
                    }
                    else
                    {
                        DocumentTypeCompressed documentTypeCompressed = null;

                        dataSource = dataSource.Inner.JoinAlias(x => x.DocumentTypeCompressed, () => documentTypeCompressed).Where(x => documentTypeCompressed.Code.IsIn(arrayTypeCode));
                    }
                }

                dataSource = dataSource.Where(x => x.DateCreated.IsBetween(from).And(to));

                if (groupBy == "groupDocumentType")
                {
                    if (source == "authorInactive")
                    {
                        var dataResult = dataSource
                            .SelectList(list => list
                                .SelectGroup(x => x.Author)
                                .SelectCount(x => x.Id)
                            )
                            .List<object[]>()
                            .Select(x => new GridType()
                            {
                                ContentAuthor = (string)x[0],
                                InsertedDocumentCount = (int)x[1],
                            });

                        return dataResult.ToList();
                    }
                    else
                    {
                        var dataResult = dataSource?
                        .SelectList(list => list
                            .SelectGroup(x => x.DocumentTypeCompressed)
                            .SelectCount(x => x.Id)
                        )
                        .List<object[]>()
                        .Select(x => new GridType()
                        {
                            EntityTypeCode = ((DocumentTypeCompressed)x[0]).Code,
                            EntityTypeName = string.Format("{0}({1})", ((DocumentTypeCompressed)x[0]).Name.ToString(), ((DocumentTypeCompressed)x[0]).Code),
                            InsertedDocumentCount = (int)x[1],
                        });

                        return dataResult.ToList();
                    }
                }
                else
                {
                    if (consolidateBy == "consolidateYear")
                    {
                        if (!isNullTypeCode)
                        {
                            if (source == "authorInactive")
                            {
                                var dataResult = dataSource
                                  .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.Author)
                                    .SelectCount(x => x.Id)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).Year.ToString(),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2],
                                  });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        ContentAuthor = group.Key.ContentAuthor,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                    }).ToList();

                                return result;
                            }
                            else
                            {
                                var dataResult = dataSource?
                                .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.DocumentTypeCompressed)
                                    .SelectSum(x => x.Id)
                                )
                                .List<object[]>()
                                .Select(x => new
                                {
                                    EventMonth = ((DateTime)x[0]).Year.ToString(),
                                    EntityTypeCode = ((DocumentTypeCompressed)x[1]).Code,
                                    EntityTypeName = string.Format("{0}({1})", ((DocumentTypeCompressed)x[1]).Name.ToString(), ((DocumentTypeCompressed)x[1]).Code),
                                    InsertedDocumentCount = (int)x[2]
                                });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        EntityTypeCode = group.Key.EntityTypeCode,
                                        EntityTypeName = group.Key.EntityTypeName,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                    }).ToList();

                                return result;
                            }
                        }

                        return GetDataByYear(null, dataSource, true);
                    }

                    if (consolidateBy == "consolidateMonth")
                    {
                        if (!isNullTypeCode)
                        {
                            if (source == "authorInactive")
                            {
                                var dataResult = dataSource
                                  .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.Author)
                                    .SelectCount(x => x.Id)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2]
                                  });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        ContentAuthor = group.Key.ContentAuthor,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                    }).ToList();

                                return result;
                            }
                            else
                            {
                                var dataResult = dataSource
                                    .SelectList(list => list
                                        .SelectGroup(x => x.DateCreated)
                                        .SelectGroup(x => x.DocumentTypeCompressed)
                                        .SelectCount(x => x.Id)
                                    )
                                    .List<object[]>()
                                    .Select(x => new GridType()
                                    {
                                        EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                                        EntityTypeCode = ((DocumentTypeCompressed)x[1]).Code,
                                        EntityTypeName = string.Format("{0}({1})", ((DocumentTypeCompressed)x[1]).Name.ToString(), ((DocumentTypeCompressed)x[1]).Code),
                                        InsertedDocumentCount = (int)x[2]
                                    });

                                var result = dataResult.GroupBy(x => new { Month = x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.Month,
                                        EntityTypeCode = group.Key.EntityTypeCode,
                                        EntityTypeName = group.Key.EntityTypeName,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                    }).ToList();

                                return result;
                            }
                        }

                        return GetDataByMonth(null, dataSource, true);
                    }

                    if (!isNullTypeCode)
                    {
                        if (source == "authorInactive")
                        {
                            var dataResult = dataSource
                                  .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.Author)
                                    .SelectCount(x => x.Id)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2]
                                  });

                            var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                .Select(group => new GridType()
                                {
                                    EventMonth = group.Key.EventMonth,
                                    ContentAuthor = group.Key.ContentAuthor,
                                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                }).ToList();

                            return result;
                        }
                        else
                        {
                            var dataResult = dataSource
                                .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.DocumentTypeCompressed)
                                    .SelectCount(x => x.Id)
                                )
                                .List<object[]>()
                                .Select(x => new GridType()
                                {
                                    EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                                    EntityTypeCode = ((DocumentTypeCompressed)x[1]).Code,
                                    EntityTypeName = string.Format("{0}({1})", ((DocumentTypeCompressed)x[1]).Name.ToString(), ((DocumentTypeCompressed)x[1]).Code),
                                    InsertedDocumentCount = (int)x[2]
                                });

                            var result = dataResult.GroupBy(x => new { Fecha = x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                .Select(group => new GridType()
                                {
                                    EventMonth = group.Key.Fecha,
                                    EntityTypeCode = group.Key.EntityTypeCode,
                                    EntityTypeName = group.Key.EntityTypeName,
                                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                }).ToList();

                            return result;
                        }
                    }

                    return GetDataByFecha(null, dataSource, true);
                }
            }
        }

        private List<GridType> FillMissing(List<GridType> data, string typeCode, DateTime to, DateTime from, string consolidateType, string source)
        {
            if (data.Count >= 1)
            {
                if (!string.IsNullOrEmpty(typeCode))
                {
                    var arrayTypeCode = typeCode.Split(',');

                    foreach (var code in arrayTypeCode)
                    {
                        List<GridType> filter;

                        if (source == "author" || source == "authorInactive")
                        {
                            filter = data.FindAll(x => string.Equals(x.ContentAuthor, code, StringComparison.OrdinalIgnoreCase));
                        }
                        else
                        {
                            filter = data.FindAll(x => string.Equals(x.EntityTypeCode, code, StringComparison.OrdinalIgnoreCase));
                        }

                        if (filter.Count >= 1)
                        {
                            if (string.Equals(consolidateType, "consolidateMonth", StringComparison.OrdinalIgnoreCase))
                            {
                                GetByMonth(data, filter, from, to);
                            }

                            if (string.Equals(consolidateType, "consolidateYear", StringComparison.OrdinalIgnoreCase))
                            {
                                GetByYear(data, filter, from, to);
                            }

                            if (string.IsNullOrEmpty(consolidateType))
                            {
                                GetByDate(data, filter, from, to);
                            }
                        }
                    }
                }
                else
                {
                    for (var i = from.Year; i <= to.Year; i++)
                    {
                        if (string.Equals(consolidateType, "consolidateMonth", StringComparison.OrdinalIgnoreCase))
                        {
                            GetByMonth(data, data, from, to, true);
                        }

                        if (string.Equals(consolidateType, "consolidateYear", StringComparison.OrdinalIgnoreCase))
                        {
                            GetByYear(data, data, from, to, true);
                        }

                        if (string.IsNullOrEmpty(consolidateType))
                        {
                            GetByDate(data, data, from, to, true);
                        }
                    }
                }
                return data.OrderBy(x => x.EventMonth).ToList();
            }

            return data;
        }

        private List<GridType> GetDataByYear(IQueryOver<DocumentModuleStats, DocumentModuleStats> data, IQueryOver<DocumentCompressed, DocumentCompressed> dataInactive, bool isInactive = false)
        {
            if (!isInactive)
            {
                var dataResult = data
                    .SelectList(list => list
                    .SelectGroup(x => x.EventMonth)
                    .SelectSum(x => x.InsertedDocumentCount)
                    .SelectSum(x => x.DeletedDocumentCount)
                    .SelectSum(x => x.InsertedCaseFolderCount)
                    .SelectSum(x => x.DeletedCaseFolderCount)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy"),
                    InsertedDocumentCount = (int)x[1],
                    DeletedDocumentCount = (int)x[2],
                    InsertedCaseFolderCount = (int)x[3],
                    DeletedCaseFolderCount = (int)x[4]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                    }).ToList();

                return result;
            }
            else
            {
                var dataResult = dataInactive
                    .SelectList(list => list
                    .SelectGroup(x => x.DateCreated)
                    .SelectCount(x => x.Id)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy"),
                    InsertedDocumentCount = (int)x[1]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                    }).ToList();

                return result;
            }
        }

        private List<GridType> GetDataByMonth(IQueryOver<DocumentModuleStats, DocumentModuleStats> data, IQueryOver<DocumentCompressed, DocumentCompressed> dataInactive, bool isInactive = false)
        {
            if (!isInactive)
            {
                var dataResult = data
                    .SelectList(list => list
                    .SelectGroup(x => x.EventMonth)
                    .SelectSum(x => x.InsertedDocumentCount)
                    .SelectSum(x => x.DeletedDocumentCount)
                    .SelectSum(x => x.InsertedCaseFolderCount)
                    .SelectSum(x => x.DeletedCaseFolderCount)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                    InsertedDocumentCount = (int)x[1],
                    DeletedDocumentCount = (int)x[2],
                    InsertedCaseFolderCount = (int)x[3],
                    DeletedCaseFolderCount = (int)x[4]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                    }).ToList();

                return result;
            }
            else
            {
                var dataResult = dataInactive
                    .SelectList(list => list
                    .SelectGroup(x => x.DateCreated)
                    .SelectCount(x => x.Id)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                    InsertedDocumentCount = (int)x[1]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                    }).ToList();

                return result;
            }
        }

        private List<GridType> GetDataByFecha(IQueryOver<DocumentModuleStats, DocumentModuleStats> data, IQueryOver<DocumentCompressed, DocumentCompressed> dataInactive, bool isInactive = false)
        {
            if (!isInactive)
            {
                var dataResult = data
                .SelectList(list => list
                .SelectGroup(x => x.EventMonth)
                .SelectSum(x => x.InsertedDocumentCount)
                .SelectSum(x => x.DeletedDocumentCount)
                .SelectSum(x => x.InsertedCaseFolderCount)
                .SelectSum(x => x.DeletedCaseFolderCount)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                    InsertedDocumentCount = (int)x[1],
                    DeletedDocumentCount = (int)x[2],
                    InsertedCaseFolderCount = (int)x[3],
                    DeletedCaseFolderCount = (int)x[4]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                    }).ToList();

                return result;
            }
            else
            {
                var dataResult = dataInactive
                    .SelectList(list => list
                    .SelectGroup(x => x.DateCreated)
                    .SelectCount(x => x.Id)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                    InsertedDocumentCount = (int)x[1]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                    }).ToList();

                return result;
            }
        }


        private void GetByMonth(List<GridType> data, List<GridType> filter, DateTime from, DateTime to, bool isNullTypeCode = false)
        {
            var entityTypeName = filter.First().EntityTypeName;
            var entityTypeCode = filter.First().EntityTypeCode;
            var author = filter.First().ContentAuthor;

            var startMonth = from.Month;

            for (var i = from.Year; i <= to.Year; i++)
            {
                for (var j = startMonth; j <= 12; j++)
                {
                    var currentDate = string.Format(j < 10 ? "{0}-0{1}" : "{0}-{1}", i, j);
                    GridType current;

                    if (!isNullTypeCode)
                    {
                        current = filter.Find(x => string.Equals(x.EventMonth, currentDate));
                    }
                    else
                    {
                        current = data.Find(x => string.Equals(x.EventMonth, currentDate));
                    }

                    if (current == null)
                    {
                        if (i == to.Year && j > to.Month)
                        {
                            continue;
                        }

                        if (!isNullTypeCode)
                        {
                            data.Add(new GridType()
                            {
                                ContentAuthor = author,
                                EventMonth = currentDate,
                                EntityTypeName = entityTypeName,
                                EntityTypeCode = entityTypeCode,
                                InsertedDocumentCount = 0,
                                DeletedDocumentCount = 0,
                                InsertedCaseFolderCount = 0,
                                DeletedCaseFolderCount = 0
                            });
                        }
                        else
                        {
                            data.Add(new GridType()
                            {
                                ContentAuthor = author,
                                EventMonth = currentDate,
                                InsertedDocumentCount = 0,
                                DeletedDocumentCount = 0,
                                InsertedCaseFolderCount = 0,
                                DeletedCaseFolderCount = 0
                            });
                        }
                    }
                }

                startMonth = 1;
            }
        }

        private void GetByYear(List<GridType> data, List<GridType> filter, DateTime from, DateTime to, bool isNullTypeCode = false)
        {
            var entityTypeName = filter.First().EntityTypeName;
            var entityTypeCode = filter.First().EntityTypeCode;
            var author = filter.First().ContentAuthor;

            for (var i = from.Year; i <= to.Year; i++)
            {
                var currentDate = i.ToString();
                GridType current;

                if (!isNullTypeCode)
                {
                    current = filter.Find(x => string.Equals(x.EventMonth, currentDate));
                }
                else
                {
                    current = data.Find(x => string.Equals(x.EventMonth, currentDate));
                }


                if (current == null)
                {
                    if (i > to.Year)
                    {
                        continue;
                    }

                    if (!isNullTypeCode)
                    {
                        data.Add(new GridType()
                        {
                            ContentAuthor = author,
                            EventMonth = currentDate,
                            EntityTypeName = entityTypeName,
                            EntityTypeCode = entityTypeCode,
                            InsertedDocumentCount = 0,
                            DeletedDocumentCount = 0,
                            InsertedCaseFolderCount = 0,
                            DeletedCaseFolderCount = 0
                        });
                    }
                    else
                    {
                        data.Add(new GridType()
                        {
                            ContentAuthor = author,
                            EventMonth = currentDate,
                            InsertedDocumentCount = 0,
                            DeletedDocumentCount = 0,
                            InsertedCaseFolderCount = 0,
                            DeletedCaseFolderCount = 0
                        });
                    }
                }
            }
        }

        private void GetByDate(List<GridType> data, List<GridType> filter, DateTime from, DateTime to, bool isNullTypeCode = false)
        {
            var entityTypeName = filter.First().EntityTypeName;
            var entityTypeCode = filter.First().EntityTypeCode;
            var author = filter.First().ContentAuthor;

            for (var i = from.Year; i <= to.Year; i++)
            {
                for (var j = from.Month; j <= 12; j++)
                {
                    var days = DateTime.DaysInMonth(i, j);

                    for (var k = 1; k <= days; k++)
                    {
                        var currentDate = string.Format(j < 10 ? "{0}/0{1}/" : "{0}/{1}", i, j);
                        currentDate = k < 10 ? string.Format("0{0}", k) : k.ToString();

                        GridType current;

                        if (!isNullTypeCode)
                        {
                            current = filter.Find(x => string.Equals(x.EventMonth, currentDate));
                        }
                        else
                        {
                            current = data.Find(x => string.Equals(x.EventMonth, currentDate));
                        }

                        if (current == null)
                        {
                            if (i == to.Year && j > to.Month)
                            {
                                continue;
                            }

                            if (!isNullTypeCode)
                            {
                                data.Add(new GridType()
                                {
                                    ContentAuthor = author,
                                    EventMonth = currentDate,
                                    EntityTypeName = entityTypeName,
                                    EntityTypeCode = entityTypeCode,
                                    InsertedDocumentCount = 0,
                                    DeletedDocumentCount = 0,
                                    InsertedCaseFolderCount = 0,
                                    DeletedCaseFolderCount = 0
                                });
                            }
                            else
                            {
                                data.Add(new GridType()
                                {
                                    ContentAuthor = author,
                                    EventMonth = currentDate,
                                    InsertedDocumentCount = 0,
                                    DeletedDocumentCount = 0,
                                    InsertedCaseFolderCount = 0,
                                    DeletedCaseFolderCount = 0
                                });
                            }
                        }
                    }
                }
            }
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UrlDataGridContainer(DataGridFilter dataManager)
        {
            IEnumerable data = DocumentsStatsService.GetAllStatistics()
                .Where(x => x.ContentAuthor.ToLower() != "contentsmoved" && x.EntityType.Entity.ToLower() == "document" || x.EntityType.Entity.ToLower() == "casefolder")
                .GroupBy(x => new { x.EventMonth, x.EntityType?.Code, x.EntityType.Name })
                .Select(group => new GridType()
                {
                    EventMonth = group.Key.EventMonth.ToString("yyyy-MM"),
                    EntityTypeCode = group.Key.Code,
                    EntityTypeName = group.Key.Name.ToString(),
                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                    DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                    InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                    DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                })
                .OrderBy(x => x.EventMonth).ToList();

            DataOperations operation = new DataOperations();

            if (dataManager.Sorted != null && dataManager.Sorted.Count > 0) //Sorting
            {
                data = operation.PerformSorting(data, dataManager.Sorted);
            }
            if (dataManager.Where != null && dataManager.Where.Count > 0) //Filtering
            {
                var wherefilter = new List<WhereFilter>();

                foreach (var item in dataManager.Where)
                {
                    var predicatefilter = new List<WhereFilter>();
                    foreach (var el in item.predicates)
                    {
                        wherefilter.Add(new WhereFilter()
                        {
                            Condition = item.Condition,
                            Field = item.Field,
                            IgnoreCase = item.IgnoreCase,
                            IsComplex = item.IsComplex,
                            Operator = item.Operator,
                            value = item.value
                        });
                    }

                    wherefilter.Add(new WhereFilter()
                    {
                        Condition = item.Condition,
                        Field = item.Field,
                        IgnoreCase = item.IgnoreCase,
                        IsComplex = item.IsComplex,
                        Operator = item.Operator,
                        predicates = predicatefilter,
                        value = item.value
                    });
                }

                data = operation.PerformWhereFilter(data, wherefilter, dataManager.Where[0].Operator);
            }
            if (dataManager.Search != null && dataManager.Search.Count > 0) //Searching
            {
                data = operation.PerformSearching(data, dataManager.Search);
            }

            var count = data.Cast<GridType>().Count();

            if (dataManager.Skip != 0)
            {
                data = operation.PerformSkip(data, dataManager.Skip);
            }

            if (dataManager.Take != 0)
            {
                data = operation.PerformTake(data, dataManager.Take);
            }

            return Json(new { result = data, count }, JsonRequestBehavior.AllowGet);
        }
        #endregion DashBoard
        //--------------------- DASHBOARD MODULO CONTAINER
        [RequiresPermission("View")]
        public ImportResult ImportMovementsLotes(ImportCsvModel model)
        {
            model.ResultMessages = new List<string>();

            _init = model.initImport;

            _fin = model.initImport + model.batchSizeImport - 1;

            _batchSize = model.batchSizeImport;

            _sizeodCSVImport = model.sizeodCSVImport;

            if (model.Csv != null)
            {
                var WarningMessages = new List<string>();
                importCount = 0;

                _htmlMessage = "";

                var timer = Stopwatch.StartNew();

                WarningMessages.Clear();
                var rdNum = new StreamReader(model.Csv.InputStream);
                string[] campos;
                string linea;
                Container container1, container2;
                Document document;
                model.MoveOks = 0;
                int numLinea = 0;

                try
                {
                    if (_sizeodCSVImport == 0)
                    {
                        while (rdNum.ReadLine() != null)
                        {
                            _sizeodCSVImport++;
                        }
                        model.Csv.InputStream.Position = 0;
                    }
                    
                    var rd = new StreamReader(model.Csv.InputStream);

                    this.SetMessage("(" + _init + "-" + (_fin <= _sizeodCSVImport ? _fin : _sizeodCSVImport) + " / " + _sizeodCSVImport + ") Iniciando...", false);
                    while ((linea = rd.ReadLine()) != null)
                    {
                        importCount++;
                        if (_fin != 0 && (_init > importCount)) continue;
                        if (_fin != 0 && importCount > _fin) break;
                
                        numLinea = importCount;
                        campos = (linea != null && !linea.Trim().IsNullOrEmpty()) ? linea.Split(';') : null;
                        if (campos != null && campos.Length == 2)
                        {
                            var content1 = campos[0];
                            var content2 = campos[1];

                            Guid idContainer;
                            if (Guid.TryParse(content1, out idContainer))
                            {
                                container1 = Archivoservice.GetContainer(idContainer);
                            }
                            else
                            {
                                container1 = Archivoservice.GetContainer(content1);
                            }


                            if (container1 != null)
                            {
                                if (Guid.TryParse(content2, out idContainer))
                                {
                                    container2 = Archivoservice.GetContainer(idContainer);
                                }
                                else
                                {
                                    container2 = Archivoservice.GetContainer(content2);
                                }
                                if (container2 != null)
                                {
                                    var typeContainer1 = container1.EntityType.Code;
                                    var typeContainer2 = container2 == Archivoservice.GetRootContainer()
                                                             ? "0"
                                                             : container2.EntityType.Code;
                                    int types = 1;

                                    if (((ContainerType)container1.EntityType).AllowsDocuments &&
                                        ((ContainerType)container2.EntityType).AllowsDocuments &&
                                        typeContainer1.Equals(typeContainer2))
                                    {
                                        types = 2;
                                    }
                                    else
                                    {
                                        if (typeContainer1 == "05" &&
                                                !(typeContainer2 == "01.01" ||
                                                  (typeContainer2.CompareTo("03") > 0 && typeContainer2.CompareTo("05") < 0)))
                                        {
                                            model.ResultMessages.Add(string.Format("Línea {0}: El contenedor {1} solo puede ser movido a Oficinas, Columnas, Estantes, Bandejas u otras Cajas", numLinea.ToString("00"), content1));
                                            types = 0;
                                        }
                                        else
                                        {

                                            if (typeContainer1 == "06" && !(typeContainer2 == "05" || typeContainer2 == "05.01"))
                                            {
                                                model.ResultMessages.Add(string.Format("Línea {0}: El contenedor {1} solo puede ser movido a Cajas u otros folders", numLinea.ToString("00"), content1));
                                                types = 0;
                                            }
                                            else
                                            {
                                                if (typeContainer1 == "07" &&
                                                    !(typeContainer2 == "06" || typeContainer2 == "05" || typeContainer2 == "05.01"))
                                                {
                                                    model.ResultMessages.Add(string.Format("Línea {0}: El contenedor {1} solo puede ser movido a Folders o Cajas", numLinea.ToString("00"), content1));
                                                    types = 0;
                                                }
                                            }
                                        }
                                    }
                                    if (types > 0)
                                    {
                                        var capacidadRestantePadre =
                                             Archivoservice.GetCapacidadContenedoresRestante(container2);

                                        if (types == 2 || (types == 1 && capacidadRestantePadre >= 1))
                                        {
                                            //Comprobamos que el contenedor destino no esté cerrado
                                            bool isClosed = container2.IsClosed;

                                            //Comprobamos que el contenedor destino no esté prestado.
                                            var isBorrowed = ServiceService.IsContainerBorrowed(container2);
                                            var organizacionPadre = container2.Organizations;
                                            var almacenDestinationContainer =
                                                container2.GetFieldValue("Cod.Archivo.Almacen");
                                            if (!isClosed && !isBorrowed)
                                            {
                                                if (types == 1)
                                                {
                                                    var resultado = Archivoservice.MoveContainerToContainer(container1,
                                                                                                container2,
                                                                                                typeContainer2,
                                                                                                organizacionPadre,
                                                                                                almacenDestinationContainer,
                                                                                                model.IsTest,
                                                                                                this, false);
                                                    if (!resultado.IsNullOrEmpty())
                                                    {
                                                        model.ResultMessages.Add("Línea " + numLinea + ":" + resultado);
                                                    }
                                                    else
                                                    {
                                                        model.MoveOks++;
                                                        switch (container1.EntityType.Code)
                                                        {
                                                            case "05":
                                                                Archivoservice.RestarJerarquia(container1.Parent, container1.NDocs, container1.NFolios, 1, container1.NFolders);
                                                                Archivoservice.SumarJerarquia(container2.Parent, container2.NDocs, container2.NFolios, 1, container2.NFolders);
                                                                break;
                                                            case "06":
                                                                Archivoservice.RestarJerarquia(container1.Parent, container1.NDocs, container1.NFolios, 0, 1);
                                                                Archivoservice.SumarJerarquia(container2.Parent, container2.NDocs, container2.NFolios, 0, 1);
                                                                break;
                                                            default:
                                                                Archivoservice.RestarJerarquia(container1.Parent, container1.NDocs, container1.NFolios, container1.NCajas, container1.NFolders);
                                                                Archivoservice.SumarJerarquia(container2.Parent, container2.NDocs, container2.NFolios, container2.NCajas, container2.NFolders);
                                                                break;
                                                        }

                                                    }
                                                }
                                                else
                                                {
                                                    MoverContenedorAlMismoTipo(model, container1, container2, almacenDestinationContainer, capacidadRestantePadre, numLinea);
                                                }



                                            }
                                            if (isClosed)
                                            {
                                                model.ResultMessages.Add("Línea " + numLinea.ToString("00") + ": " + this.Resource("Messages, ClosedDestinationContainer", this.Resource("Archivo, Mover").ToLower(), container2.Name));
                                            }
                                            if (isBorrowed)
                                            {
                                                model.ResultMessages.Add("Línea " + numLinea.ToString("00") + ": " + this.Resource("Archivo, InvalidDestContainerBorrowed", this.Resource("Archivo, Mover").ToLower()));
                                            }

                                        }
                                        else
                                        {
                                            model.ResultMessages.Add(string.Format("Línea {0}: El contenedor {1} no fue movido, el contenedor {2} no tiene espacio para guardarlo.", numLinea.ToString("00"), content1, content2));

                                        }
                                    }
                                }
                                else
                                {
                                    model.ResultMessages.Add("Línea " + numLinea.ToString("00") + ": " + this.Resource("Archivo, ContainerNoExist", content2));

                                }
                            }
                            else
                            {
                                document = DocumentService.GetDocument(content1);

                                if (document != null)
                                {
                                    model = MoverDocumentoAContenedor(model, document, content1, numLinea);
                                }
                                else
                                {
                                    model.ResultMessages.Add("Línea " + numLinea.ToString("00") + ": " + this.Resource("Archivo, ContentNoExist", content1));
                                }
                            }
                        }
                        else
                        {
                            model.ResultMessages.Add(string.Format("Línea {0}: Linea con formato inválido: {1}", numLinea.ToString("00"), linea));
                        }

                    }
                    final = (linea == null);
                    model.Csv.InputStream.Position = 0;
                    timer.Stop();
                    var totalTime = GetTotalTime(timer.ElapsedMilliseconds);
                    TempData[MessageType.Success] = !model.IsTest ? string.Format("Se han realizado {0} movimientos. ({1})", model.MoveOks, totalTime) : string.Format("Fin de la validación, se habrían realizado {0} movimientos.", model.MoveOks);

                    var result = new ImportResult
                    {
                        WarningMessages = WarningMessages,
                        IsValid = true,
                        final = final,
                        Summary = new List<string> {_sizeodCSVImport + ""}
                    };

                    foreach (var mensaje in model.ResultMessages)
                    {
                        this.SetMessage(mensaje, false);
                    }

                    this.SetMessage("Tiempo total: (" + totalTime + ")", final);

                    return result;
                    
                }
                catch (Exception ex)
                {
                    TempData[MessageType.Warning] = (string.Format("Error procesando el fichero csv: {0}", ex.Message));
                }
            }


            return new ImportResult();
        }
        private string GetTotalTime(long miliseconds)
        {
            var seconds = TimeSpan.FromMilliseconds(miliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }
            return totalTime;
        }

        private void SetMessage(string message, bool isLast)
        {
            var batchNumber = (_batchSize != 0) ? ((_init == _batchSize) ? (_init / _batchSize) : (_init / _batchSize) + 1) : 0;
            var date = DateTime.Now.ToLocalTime();
            var htmlMessage = string.Format("{0:s} - Lote #{1}: {2}", date, batchNumber, message);
            SendMessage(htmlMessage, isLast, IsTest);
        }

        public void SendMessage(string message, bool stop, bool isTest)
        {
            var context = GlobalHost.ConnectionManager.GetHubContext<HubSerializer>();
            var htmlMessage = "<p>" + message + "</p>";
            context.Clients.All.receiveNotification(htmlMessage, stop, isTest);
        }

        public List<SelectListItem> MasterListTypeofBox(string code = "CodeTiposdeCaja")
        {
            List<SelectListItem> Level = new List<SelectListItem>();
            try
            {
                IList<MasterListElement> ListTypeOfBox = GeMasterListTypeofBox();
                Level.Add(new SelectListItem { Value = "0", Text = "Seleccionar" });
                foreach (MasterListElement List in ListTypeOfBox.OrderBy("Code"))
                {
                    Level.Add(new SelectListItem { Value = List.Code, Text = List.Value.ToString() });
                }
                return Level;
            }
            catch (Exception a)
            {
                Level.Add(new SelectListItem { Value = "Error", Text = a.Message.ToString() });
                return Level;
            }
        }

        private  IList<MasterListElement> GeMasterListTypeofBox(string code="CodeTiposdeCaja")
        {
            MasterList ListMaster = CustomFieldService.GetMasterList(code);
            if (ListMaster != null)
            {
                return ListMaster.ListElements;
            }
            else
            {
                return null;
            }
        }
    }
}
