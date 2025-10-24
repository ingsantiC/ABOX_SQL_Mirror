namespace Adapting.Archivo.Services
{
    using Domain;
    using CodeGenerators.Context;
    using Common.Culture;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Core.Metadata;
    using Core.Tasks;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Workflow;
    using Document.Services;
    using Document.Domain;
    using Network.Utils;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.OleDb;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Burrow;
    using Adapting.Archivo.Models;

    public class ArchivoService : IArchivoService
    {
        private IContentRepository<Container> ContainerRepository { get; set; }
        private IRepository<ContainerType> ContainerTypeRepository { get; set; }
        public CodeGenerationProvider CodeGenerationProvider { get; set; }

        private IDocumentService DocumentService { get; set; }
        private IUserService UserService { get; set; }
        private ICustomFieldService CustomFieldService { get; set; }


        public ArchivoService(IContentRepository<Container> containerRepository,
                              IRepository<ContainerType> containerTypesRepository)
        {
            DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            UserService = ServiceLocator.Current.GetInstance<IUserService>();
            CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            this.ContainerRepository = containerRepository;
            this.ContainerTypeRepository = containerTypesRepository;

        }

        public void Initialize()
        {

        }

        public Container GetContainer(Guid id)
        {
           
            return ContainerRepository.Get(id);
        }

        public Container GetContainer(string code)
        {
            return ContainerRepository.FindAll().Where(x => x.Code == code).FirstOrDefault();
        }

        public Container GetContainer(Document document)
        {
            return GetContainerDocument(document.Id);
        }

        public Container GetContainerDocument(Guid documentId)
        {
            return ContainerRepository.FindAll().FirstOrDefault( x => x.Documents.Any( y => y.Id == documentId));
        }

        public Container GetContainer(CaseFolder casefolder)
        {
            if (casefolder != null)
            {
                FieldValue signaturaTopografica = casefolder.GetFieldValue("Exp.UbicFisica.Signatura");
                if (signaturaTopografica != null && signaturaTopografica.Value != null &&
                    !signaturaTopografica.Value.Equals(string.Empty))
                {
                    return GetContainer(new Guid(signaturaTopografica.Value));
                }
            }
            return null;
        }

        public Container SaveContainer(Container container, bool reconstruirJerarquia)
        {
            return ContainerRepository.SaveOrUpdateContent(container, reconstruirJerarquia);
        }

        public void DeleteContainer(Container container)
        {
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            var e = new DeleteEventArgs();
            ValidationDeleteContainer(container, e);
            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeleteContainer(container, e);
            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }
            serviceService.DeleteServiceContainerState(container);
            ContainerRepository.Delete(container);
        }
        //OJO: ESTO ESTA SUPONIENDO QUE LOS DOCUMENTOS NO ESTÁN PRESTADOS
        public void DeleteContainerWithChildren(Container container)
        {
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            var e = new DeleteEventArgs();
            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }
            OnBeforeDeleteContainer(container, e);
            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }
            var hijos = container.Children;
            foreach (var child in hijos)
            {
                DeleteContainerWithChildren(child);
            }
            ////Borrar la relación con servicios
            serviceService.DeleteServiceContainerState(container);
            ////Borrar relación con los documentos
            DeleteRelationsContainer(container, container.Documents.ToList(), false);
            ////Borrar relación con expedientes
            var casefolder = GetFolder(container);
            if(casefolder != null) DeleteRelationsContainer(casefolder as CaseFolder);
            //Borrar contenedor
            ContainerRepository.Delete(container);
            Thread.Sleep(100);
        }

        public void DeleteContainer(Guid id)
        {
            var cont = GetContainer(id);
            DeleteContainer(cont);
        }

        public IList<Container> FindAllContainer()
        {
            return ContainerRepository.FindAll().ToList();
        }

        public IQueryOver<Container, Container> FindAllContainerQueryOver()
        {
            return ContainerRepository.FindAllQueryOver();
        }

        public IList<Container> FindAllContainers(string tipo)
        {
            return ContainerRepository.FindAll().Where(x => x.EntityType.Code == tipo).ToList();
        }

        /// <summary>
        /// Obtiene todos los contenedores que se encuentra dentro de los Guids definidos por el parametro <paramref name="guids"/>
        /// </summary>
        /// <param name="guids">Listado de guids a filtrar dentro del resutado, en el caso que sea nula o vacia
        /// se retorna todos los contenedores</param>
        /// <returns>listado filtrado de contenedores</returns>
        public IQueryOver<Container, Container> FindAllContainers(IEnumerable<Guid> guids)
        {
            var results = ContainerRepository.FindAllQueryOver();
            if (guids != null && guids.Count() > 0 && results != null)
            {
                return results.AndRestrictionOn(x => x.Id).IsIn(guids.ToArray());
            }
            return results;
        }

        public IList<Container> GetChildren(StaticContent container, Type tipo)
        {
            return ContainerRepository.FindAll().Where(x => x.Parent == container).OrderBy("Name").ToList();
        }

        public IEnumerable<Container> FindChildContainers(Container container)
        {
            var a = ContainerRepository.FindAll().Where(x => x.Parent == container).OrderBy("Name");
            return a;
        }

        public void ActualizarOrganizacionHijos(Container container)
        {
            var hijos = GetChildren(container, typeof(Container));
            foreach (var hijo in hijos)
            {
                if (((ContainerType)hijo.EntityType).AllowsDocuments)
                {
                    hijo.Organizations = container.Organizations;
                    SaveContainer(hijo, true);
                    ActualizarOrganizacionHijos(hijo);
                }
            }
        }

        public void ActualizarAlmacenEnHijos(Container container, string almacenParent, string almacenExpediente)
        {
            if (!Guid.Empty.Equals(container.Id))
            {
                var hijos = GetChildren(container, typeof (Container));
                foreach (var hijo in hijos)
                {
                    if (((ContainerType) hijo.EntityType).AllowsDocuments)
                    {
                        var almacenContainer = hijo.GetFieldValue("Cod.Archivo.Almacen");
                        if (!almacenParent.Equals(almacenContainer.Value))
                        {
                            hijo.SetFieldValue(CustomFieldService.GetField("Cod.Archivo.Almacen"), almacenParent);
                            SaveContainer(hijo, false);
                            if (hijo.Code.StartsWith("F."))
                            {
                                var expediente = DocumentService.GetCaseFolder(container.Code.Substring(2));
                                if (expediente != null)
                                {
                                    expediente.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"), container.Code);
                                    expediente.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), almacenExpediente);
                                    DocumentService.SaveCaseFolder(expediente, false);
                                }
                            }
                        }
                        ActualizarAlmacenEnHijos(hijo, almacenParent, almacenExpediente);
                    }
                }
            }
        }

        public string GetAlmacenParaExpediente(string almacenContainer)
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

        public string GetAlmacenParaExpediente(Container container)
        {
            var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen").Value;
            return GetAlmacenParaExpediente(almacenContainer);
        }

        public int CountChildren(StaticContent container, Type tipo)
        {
            return ContainerRepository.FindAllQueryOver().Where(x => x.ParentContainer == container && x.IsArchived == false).TotalCount();
        }

        public Container GetRootContainer()
        {
            //sacamos la raiz
           return this.ContainerRepository.FindOne(x => x.Parent == null);
        }

        public IList<Container> FindAllRootContainers()
        {
            string sessionKey = TemporalDatasUtils.Sessions.ListOfGuids.AboxRootContainers;
            var rootcontainers = GetTemporalDataContainers("ALL", sessionKey);
            if (rootcontainers != null && rootcontainers.Any()) return rootcontainers.ToList();
            var containers = (from c in ContainerRepository.FindAll()
                    where c.Parent == null && c.IsArchived == false
                    select c).OrderBy(c => c.Name).ToList();

            SetTemporalDataContainers("ALL", sessionKey, containers, " FindAllRootContainers(ArchivoService)");
            return containers;
        }

        private IEnumerable<Container> GetTemporalDataContainers(string username, string key)
        {
            var guids = TemporalDatasUtils.Sessions.ListOfGuids.Get(username, key);
            return guids == null ? null : guids.Select(GetContainer).Where(container => container != null).ToList();
        }

        private void SetTemporalDataContainers(string username, string key, IEnumerable<Container> containers, string description = "")
        {
            if (containers != null && containers.Any())
                TemporalDatasUtils.Sessions.ListOfGuids.Set(username, key, containers.Select(container => container.Id), description);
        }

        public IList<Container> CalculateAllParentContainer(Container container)
        {
            var list = new List<Container>();
            if (container.Parent != null)
            {
                list.Add(container.Parent);
                list.AddRange(CalculateAllParentContainer(container.Parent));
            }
            return list;
        }

        public bool IsChildContainer(Container first, Container second)
        {
            // Es hija si la carpeta actual está en la ruta de padres de la carpeta destino
            if (first == second)
            {
                return true;
            }

            var parent = second.Parent;
            while (parent != null)
            {
                if (first.Equals(parent))
                {
                    return true;
                }
                parent = parent.Parent;
            }
            return false;
        }

        public bool EstaLleno(Container container)
        {
            if (((ContainerType)container.EntityType).AllowsDocuments)
            {
                if (container.Documents.Count > 0)
                    return true;
            }

            if (container.Children.Count > 0)
                return true;

            return false;
        }

        public bool ContieneDocumentosEnHijos(Container container)
        {
            foreach (var cont in container.Children)
            {
                if (cont.Documents.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public void RenameContainer(Container containerCopy, Container containerParent, string actionName)
        {
            var nameValues = new Dictionary<string, string>();
            foreach (var language in containerCopy.Title.Languages)
            {
                nameValues.Add(language, string.Format("{0} {1}", containerCopy.Title.ToString(language), actionName));
            }
            containerCopy.Title = new CultureString(nameValues, containerCopy.Title.DefaultLanguage);

            if ( containerParent.GetContents<Container>().Any( x => x.Code != containerCopy.Code && x.Name == containerCopy.Name))
            {
                RenameContainer(containerCopy, containerParent, actionName);
            }
        }

        public string MoveContainerToContainer(Container container, Container destinationContainer, string codeDestino, Organization organizacionPadre, FieldValue almacenDestinationContainer, bool isTest, Controller controller, bool rename)
        {
            //Comprobamos que el contenedor destino no sea un contenedor hijo
            bool isChild = IsChildContainer(container, destinationContainer);
            var codeActual = container.EntityType.Code;
            var almacenCurrentContainer = container.GetFieldValue("Cod.Archivo.Almacen");
            var validarOrganizacion = ArchivoSettings.Current.ValidateOrganizationInArchive;
            var tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
            var values = tipoAlmacenValues!= null?  tipoAlmacenValues.Split(','):null;

            if (!isTest && !isChild && container != destinationContainer && codeDestino.CompareTo(codeActual) < 0 && (validarOrganizacion == false || container.Organizations == organizacionPadre || organizacionPadre == null))
            {
                ((StaticContent)container.Parent).RemoveChildren(container);
                if (rename && destinationContainer.GetContents<Container>().Any(x => x != null && x.Name == container.Name))
                {
                    RenameContainer(container, destinationContainer, string.Format("({0})", controller.Resource("Core, Moved")));
                }
                destinationContainer.AddChildren(container);
                SaveContainer(destinationContainer, false);

                container.Parent = destinationContainer;
                container.ParentContainer = destinationContainer;
                container.SignaturaTopografica = GetSignaturaTopografica(container);

                if (((ContainerType)(destinationContainer.EntityType)).AllowsDocuments && ((ContainerType)(container.EntityType)).AllowsDocuments)
                {
                    if (!almacenDestinationContainer.Value.Equals(almacenCurrentContainer.Value))
                    {
                        container.SetFieldValue(CustomFieldService.GetField("Cod.Archivo.Almacen"), almacenDestinationContainer.Value);
                        ActualizarAlmacenEnHijos(container, almacenDestinationContainer.Value, GetAlmacenParaExpediente(almacenDestinationContainer.Value));
                    }
                }

                //Si el contenedor esta relacionado a un expediente, entonces se actualiza en este el metadado caja
                if (container.Code.StartsWith("F."))
                {
                    var expediente = DocumentService.GetCaseFolder(container.Code.Substring(2));
                    if (expediente != null)
                    {
                        expediente.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), GetAlmacenParaExpediente(container));
                        expediente.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"), destinationContainer.Code);
                    }
                }

                SaveContainer(container, false);

            }
            else
            {

                if (isChild || container == destinationContainer)
                {
                    return controller.Resource("Archivo, InvalidDestSubContainer", controller.Resource("Archivo, Mover").ToLower(),container.Name, destinationContainer.Name);
                }

                if (codeDestino.CompareTo(codeActual) >= 0)
                {
                    return controller.Resource("Archivo, InvalidDestParentContainer", controller.Resource("Archivo, Mover").ToLower());
                }

                if (validarOrganizacion && destinationContainer.Organizations != null && container.Organizations != destinationContainer.Organizations)
                {
                    return controller.Resource("Archivo, InvalidDestOrganizationContainerr");

                }
            }
            return "";

        }

        public Container MoveContainerToContainer(Container container)
        {
            var e = new SaveEventArgs();
            OnBeforeMovingContainerToContainer(container, e);
            if (!e.Cancel)
            {
                var savedFolder = SaveContainer(container, false);
                OnAfterMovingContainerToContainer(container, e);
                return savedFolder;
            }
            throw new OperationNotPossibleException(e.Message);
        }

        public double GetCapacityContainerToArchive(Container container, int numFolios)
        {
            var entityType = (ContainerType)container.EntityType;
            var capacity = entityType.CapacityDocument;
            var porcetajeToUse = new double();
            if (capacity != 0)
            {
                porcetajeToUse = container.PorcetajeUso + numFolios;
            }
            return porcetajeToUse;
        }


        public int GetFolioNumber(Document document)
        {
            var folio = 1;
            if (document.Metadata.ContainsKey(CustomFieldService.GetField("Sop.Defecto.NumFolios")))
            {
                var foliosField = document.Metadata[CustomFieldService.GetField("Sop.Defecto.NumFolios")];
                folio = foliosField != null && !foliosField.Value.IsNullOrEmpty() ? int.Parse(foliosField.Value) : 1;
            }
            else
            {
                int folioout = 1;
                var boolean = int.TryParse(CustomFieldService.GetField("Sop.Defecto.NumFolios").DefaultValue,
                                           out folioout);
                if (boolean)
                    folio = folioout;
            }
            return folio;
        }

        public static event EventHandler<SaveEventArgs> BeforeMovingContainerToContainer;

        public void OnBeforeMovingContainerToContainer(Container container, SaveEventArgs e)
        {
            if (BeforeMovingContainerToContainer != null)
            {
                BeforeMovingContainerToContainer(container, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterMovingContainerToContainer;

        public void OnAfterMovingContainerToContainer(Container container, SaveEventArgs e)
        {
            if (AfterMovingContainerToContainer != null)
            {
                AfterMovingContainerToContainer(container, e);
            }
        }

        public int CountDocuments(Container container)
        {
            return container.Documents.Count;
        }



        public bool IsNewsItemCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Container), ArchivoSettings.Current.ContainerCodeGenerator);
            if (generator != null)
            {
                return generator.IsEditable();
            }
            return false;
        }

        public ContainerType GetContainerType(Guid id)
        {
            return ContainerTypeRepository.Get(id);
        }

        public ContainerType GetContainerType(string code)
        {
            return ContainerTypeRepository.FindOne(x => x.Code == code);
        }

        public ContainerType SaveContainerType(ContainerType containerType)
        {
            return ContainerTypeRepository.SaveOrUpdate(containerType);
        }

        public ContainerType UpdateContainerType(ContainerType containerType)
        {
            return ContainerTypeRepository.Update(containerType);
        }

        public void DeleteContainerType(ContainerType containerType)
        {
            ContainerTypeRepository.Delete(containerType);
        }

        public bool AllowDeleteContainerType(ContainerType containerType)
        {
            var conts = FindAllContainer();
            var types = (from container in conts where container.EntityType.Id == containerType.Id select container).Count();
            if (types > 0)
            {
                return false;
            }
            return true;
        }

        public IList<ContainerType> FindAllContainerTypes()
        {
            return ContainerTypeRepository.FindAll().OrderBy(x => x.Code).ToList();
        }

        public string GenerateContainerTypeCode(EntityTypeBase parentEntityType)
        {
            var code = string.Empty;
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(ContainerType), ArchivoSettings.Current.ContainerTypeCodeGenerator);
            var context = new ContainerTypeCodeGenerationContext(this);
            if (generator != null)
            {
                code = generator.Generate(context);
            }
            return code;
        }

        public string GenerateContainerCode(Container parentContainer, string prefix)
        {
            var code = string.Empty;
            var generator = CodeGenerationProvider.GetGenerator(typeof(Container),ArchivoSettings.Current.ContainerCodeGenerator);
            var context = new ContainerCodeGenerationContext(this);
            if (generator != null)
            {
                code = prefix + generator.Generate(context);
            }
            return code;
        }

        public string GenerateXmlContainerCode(EntityTypeBase type, Container parentContainer, bool commit)
        {
            var generator = CodeGenerationProvider.GetGenerator(typeof(Container), ArchivoSettings.Current.ContainerCodeGenerator);
            var context = new ContainerCodeGenerationContext((ContainerType)type, parentContainer);
            if (generator != null)
            {
                return generator.Generate(context, commit);
            }
            return "";
        }
        public IList<ContainerType> FindContainerTypeByCodeExceptActual(string code, Guid id)
        {
            return ContainerTypeRepository.FindAll().Where(x => x.Code == code && x.Id != id).ToList();
        }


        public IList<Container> FindContainerCodeExceptActual(string code, Guid id)
        {
            return ContainerRepository.FindAll().Where(x => x.Code == code && x.Id != id).ToList();
        }


        public ContainerType FindAllRootContainersTypes()
        {
            return (from c in ContainerTypeRepository.FindAll()
                    where c.Parent == null
                    select c).OrderBy(c => c.Name).First();
        }

        public void LabelContainer(Container container)
        {
            var e = new SaveEventArgs();
            OnBeforeCloseContainer(container, e);
            container.IsLabeled = true;
            SaveContainer(container, false);
            OnAfterLabelContainer(container, e);
        }

        public int GetCapacidadContenedoresRestante(Container container)
        {
            try
            {
                var tipoContenedor = (ContainerType) container.EntityType;
                return tipoContenedor.CapacityContainer - CountChildren(container, typeof (Container));
            }
            catch(Exception)
            {
                return 0;
            }
        }

        public void CargarCapacidades(Container container)
        {
            foreach (var contenedor in container.Children)
            {
                contenedor.capacidadContenedores = GetCapacidadContenedoresRestante(contenedor);
                contenedor.PorcetajeUso = GetCapacityContainerToArchive(contenedor, 0);
                CargarCapacidades(contenedor);
            }
        }

        public int GetIndex(Container parent, string prefix)
        {
            int indexMax = 0, indexInt = 0;
            var children = parent.Children.Where(x => !x.IsArchived);
            foreach (var child in children)
            {
                int ind = child.Name.LastIndexOf("-");

                if (ind >= 0 && child.Name.Substring(0, ind).Equals(prefix))
                {
                    try
                    {
                        indexInt = Int32.Parse(child.Name.Substring(ind + 1));
                        if (indexInt > indexMax)
                        {
                            indexMax = indexInt;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            return indexMax;
        }

        public List<Document> GetDocumentsToArchive(IEnumerable<Document> documents, Organization organization)
        {
            var pendientDocuments = new List<Document>();
            foreach (var document in documents)
            {
                var org = GetOrganization(document);
                if (organization == org)
                {
                    pendientDocuments.Add(document);
                }
            }
            return pendientDocuments;
        }

        public bool isArchived(Document document)
        {
            var allContainer = FindAllContainer();
            foreach (var container in allContainer)
            {
                if (container.Documents.Contains(document))
                {
                    return false;
                }
            }
            return true;
        }

        public string CrearNombreEnPopUps(Container container, string mode, bool isPopup)
        {
            var texto = "";
            if (mode.Equals("field"))
            {
                texto = "<a href=\"javaScript:ClosePopup('" + container.Code + "','" + container.Name.RemoveQuotes() +
                        "');\">";
            }
            else
            {
                string baseUrl = BaseUrlHelper.GetBaseUrl(HttpContext.Current);
                string enlace = string.Format("{0}Archivo/Containers/Explore/{1}", baseUrl, container.Code);
                texto = "<a href=\"" + enlace + "\">";
            }
            texto = texto + container.Name;
            if (isPopup)
            {
                var org = "</a>";
                if (((ContainerType)container.EntityType).AllowsDocuments)
                {
                    org = " - Org. " + container.Organizations.Name + " - " +
                          GetNombreAlmacen(container.GetFieldValue("Cod.Archivo.Almacen").Value) + org;
                }

                if (mode.Equals("capCont"))
                {
                    container.capacidadContenedores = GetCapacidadContenedoresRestante(container);
                    texto = texto + " - (" + container.Code + ")" + org + " - <b>Libre (" +
                            container.capacidadContenedores + "/" +
                            ((ContainerType)container.EntityType).CapacityContainer + ")</b>";

                }

                else
                {
                    if (mode.Equals("capDocs") && ((ContainerType)container.EntityType).AllowsDocuments)
                    {
                        texto = texto + " - (" + container.Code + ")" + org + " - <b>Libre (" +
                                ((((ContainerType)container.EntityType).CapacityDocument) - container.PorcetajeUso) +
                                "/" +
                                ((ContainerType)container.EntityType).CapacityDocument + ")</b>";
                    }
                }
            }
            if (texto.IndexOf("</a>") < 0)
            {
                texto += "</a>";
            }
            return texto;
        }

        public string GetNombreAlmacen(string codigoAlmacen)
        {
            string nombreAlmacen = "";
            var tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
            if (tipoAlmacenValues != null)
            {
                var values = tipoAlmacenValues.Split(',');
                if (values.Count() > 3)
                {
                    if (codigoAlmacen.Equals(values[1]))
                    {
                        nombreAlmacen = "Arc. de gestión";
                    }
                    if (codigoAlmacen.Equals(values[2]))
                    {
                        nombreAlmacen = "Arc. central";
                    }
                    if (codigoAlmacen.Equals(values[3]))
                    {
                        nombreAlmacen = "Arc. histórico";
                    }
                    if (codigoAlmacen.Equals(values[0]))
                    {
                        nombreAlmacen = "Otro";
                    }
                }
            }
            return nombreAlmacen;
        }



        public string ResumeContainers(Container container, string typeFolder)
        {
            string code = "";
            if (container.Documents != null && container.Documents.Count > 0 && !container.IsClosed)
            {
                var linqFolders = from folders in container.Documents
                                  where folders.Folder.GetType().Name == typeFolder
                                  select folders.Folder;
                var Folders = linqFolders.Distinct().ToList();
                var linqDocumentTypes = from documenttypes in container.Documents select documenttypes.EntityType;
                var documentTypes = linqDocumentTypes.Distinct().ToList();

                foreach (var folder in Folders)
                {
                    if (typeFolder.Equals("CaseFolder"))
                    {
                        code = code + "(" + folder.EntityType.Code + ") " + folder.EntityType.Name.SingleString +
                               "</br><ul>";
                    }

                    code = code + "(" + folder.Code + ") " + folder.Name + "</br><ul>";
                    foreach (var entityTypeBase in documentTypes)
                    {
                        EntityTypeBase documenttype = entityTypeBase;
                        Folder folder1 = folder;
                        var linqDocuments = (from documents in container.Documents
                                             where documents.Folder == folder1 && documents.EntityType == documenttype
                                             select documents).Count();
                        if (linqDocuments > 0)
                        {
                            code = "<li>" + code + "(" + entityTypeBase.Code + ") " + " " + entityTypeBase.Name.SingleString + " " + linqDocuments + " documentos </li></ul>";
                        }
                    }
                    code = code + "</ul>";
                }
            }
            return code;
        }



        public void FillResummeMetadata(Dictionary<string, int> cont, Container container)
        {
            if (cont == null)
            {
                cont = new Dictionary<string, int>();
            }
            container = GetContainer(container.Code);
            if (container.Documents.Count > 0)
            {
                var linqFolders = from folders in container.Documents select folders.Folder;
                var Folders = linqFolders.Distinct().ToList();
                var linqDocumentTypes = from documenttypes in container.Documents select documenttypes.EntityType;
                var documentTypes = linqDocumentTypes.Distinct().ToList();
                foreach (var folder in Folders)
                {
                    foreach (var entityTypeBase in documentTypes)
                    {
                        EntityTypeBase documenttype = entityTypeBase;
                        Folder folder1 = folder;
                        var linqDocuments = (from documents in container.Documents
                                             where documents.Folder == folder1 && documents.EntityType == documenttype
                                             select documents).Count();
                        if (linqDocuments > 0)
                        {
                            var key = "";
                            key = folder.GetType().Name.Equals("Folder") ? "F." : "SF.";
                            key = key + folder.EntityType.Code + "_" + folder.EntityType.Name.SingleString + "@" +
                                  entityTypeBase.Code + "_" + entityTypeBase.Name.SingleString;
                            int val = 0;
                            if (cont.ContainsKey(key))
                            {
                                cont.TryGetValue(key, out val);
                                cont[key] = val + linqDocuments;
                            }
                            else
                            {
                                cont.Add(key, 1);
                            }
                        }
                    }
                }
            }

            foreach (var children in container.Children.Where(x => !x.IsArchived))
            {
                var caseFolder = DocumentService.GetCaseFolder(children.Code.Substring(2));
                if (caseFolder != null)
                {
                    if (caseFolder.EntityType != null && children.Documents.Count() == 0)
                    {
                        var key = "SF." + caseFolder.EntityType.Code + "_" + caseFolder.EntityType.Name.SingleString;
                        int val = 0;
                        if (cont.ContainsKey(key))
                        {
                            cont.TryGetValue(key, out val);
                            cont[key] = val + 1;
                        }
                        else
                        {
                            cont.Add(key, 1);
                        }
                    }
                    else
                    {
                        var documents = children.Documents;
                        foreach (var document in documents)
                        {
                            if (document.EntityType != null)
                            {
                                var key = "SF." + caseFolder.EntityType.Code + "_" +
                                          caseFolder.EntityType.Name.SingleString + "@" +
                                          document.EntityType.Code + "_" + document.EntityType.Name.SingleString;
                                int val = 0;
                                if (cont.ContainsKey(key))
                                {
                                    cont.TryGetValue(key, out val);
                                    cont[key] = val + 1;
                                }
                                else
                                {
                                    cont.Add(key, 1);
                                }
                            }
                        }

                    }
                }
                else
                {
                    var folder = DocumentService.GetFolder(children.Code.Substring(3));
                    {
                        if (folder != null)
                        {
                            if (folder.EntityType != null && children.Documents.Count() == 0)
                            {
                                var key = "F." + folder.EntityType.Code + "_" + folder.EntityType.Name.SingleString;
                                int val = 0;
                                if (cont.ContainsKey(key))
                                {
                                    cont.TryGetValue(key, out val);
                                    cont[key] = val + 1;
                                }
                                else
                                {
                                    cont.Add(key, 1);
                                }
                            }
                            else
                            {
                                var documents = children.Documents;
                                foreach (var document in documents)
                                {
                                    if (document.EntityType != null)
                                    {
                                        var key = "F." + folder.EntityType.Code + "_" +
                                                  folder.EntityType.Name.SingleString + "@" +
                                                  document.EntityType.Code + "_" + document.EntityType.Name.SingleString;
                                        int val = 0;
                                        if (cont.ContainsKey(key))
                                        {
                                            cont.TryGetValue(key, out val);
                                            cont[key] = val + 1;
                                        }
                                        else
                                        {
                                            cont.Add(key, 1);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                FillResummeMetadata(cont, children);
            }
        }

        public void UpdateMetadataRessume(Container container)
        {
            if (((ContainerType)container.EntityType).AllowsDocuments)
            {
                var cont = new Dictionary<string, int>();
                FillResummeMetadata(cont, container);
                cont.OrderBy("key");
                var fieldvalueCasefolder = "";
                var fieldvalueFolder = "";
                var indexcaseFolder = 0;
                var indexFolder = 0;
                foreach (var i in cont)
                {
                    var key = i.Key;
                    if (key.StartsWith("SF."))
                    {
                        key = key.Substring(3);
                        var caseFoderValue = key.Split('@');
                        var val = caseFoderValue[0].Split('_');
                        if (!fieldvalueCasefolder.Contains("(" + val[0] + ") " + val[1] + "</br>"))
                        {
                            fieldvalueCasefolder = "</ul><ul>" + fieldvalueCasefolder + "(" + val[0] + ") " + val[1] +
                                                   "</br><ul>";
                        }
                        else
                        {
                            indexcaseFolder =
                                fieldvalueCasefolder.IndexOf("</ul><ul>" + fieldvalueCasefolder + "(" + val[0] + ") " +
                                                             val[1] +
                                                             "</br><ul>");
                        }

                        if (caseFoderValue.Length > 1)
                        {
                            var documentFieldValue = caseFoderValue[1].Split('_');
                            if (indexcaseFolder != 0)
                            {
                                fieldvalueCasefolder = fieldvalueCasefolder.Insert(indexcaseFolder + 1,
                                                                                   "<li>" + "(" + documentFieldValue[0] +
                                                                                   ") " +
                                                                                   (documentFieldValue.Length > 1
                                                                                    ? " " + documentFieldValue[1] + " " + i.Value + " documento(s)"
                                                                                    : "") +
                                                                                    " </li></ul>");
                            }
                            else
                            {
                                fieldvalueCasefolder = "<li>" + fieldvalueCasefolder + "(" + documentFieldValue[0] +
                                                       ") " +
                                                       (documentFieldValue.Length > 1
                                                            ? " " + documentFieldValue[1] + " " + i.Value +
                                                              " documento(s)"
                                                            : "") +
                                                              " </li></ul>";
                            }
                        }


                    }
                    else
                    {
                        key = key.Substring(2);
                        var foderValue = key.Split('@');
                        var val = foderValue[0].Split('_');
                        if (!fieldvalueFolder.Contains("(" + val[0] + ") " + val[1] + "</br><ul>"))
                        {
                            fieldvalueFolder = "</ul><ul>" + fieldvalueFolder + "(" + val[0] + ") " + val[1] +
                                               "</br><ul>";
                        }
                        else
                        {
                            indexFolder =
                                fieldvalueFolder.IndexOf("</ul><ul>" + fieldvalueFolder + "(" + val[0] + ") " + val[1] +
                                                         "</br><ul>");


                        }
                        if (foderValue.Length > 1)
                        {
                            var documentFieldValue = foderValue[1].Split('_');
                            var documentFieldValue_1 = documentFieldValue.Length > 1 ? documentFieldValue[1] + " " : "";
                            if (indexFolder != 0)
                            {
                                fieldvalueFolder = fieldvalueFolder.Insert(indexFolder + 1,
                                                                           "<li>" + "(" + documentFieldValue[0] + ") " +
                                                                           " " + documentFieldValue_1 + i.Value +
                                                                           " documento(s) </li></ul>");
                            }
                            else
                            {
                                fieldvalueFolder = "<li>" + fieldvalueFolder + "(" + documentFieldValue[0] + ") " + " " +
                                                   documentFieldValue_1 + i.Value + " documento(s) </li></ul>";
                            }
                        }
                    }
                }
                container.SetFieldValue(CustomFieldService.GetField("Cod.Almacen.ResuCarpetas"), fieldvalueFolder);
                container.SetFieldValue(CustomFieldService.GetField("Cod.Almacen.ResuSeries"), fieldvalueCasefolder);
            }
        }



        public List<Document> GetDocumentToArchive(List<Document> allDocuments)
        {
            var documents = new List<Document>();
            foreach (var document in allDocuments)
            {
                var soportaP = document.GetFieldValue("Sop.Defecto.P");
                var soportaO = document.GetFieldValue("Sop.Defecto.O");
                if ((soportaP != null && !soportaP.Value.IsNullOrEmpty() && soportaP.Value.Equals("true")) ||
                    ((soportaO != null && !soportaO.Value.IsNullOrEmpty() && soportaO.Value.Equals("true"))))
                {
                    documents.Add(document);
                }
            }
            return documents;
        }




        public List<Document> FindDocumentArchived(List<Document> allDocuments, bool isArchived)
        {
            var documents = new List<Document>();
            foreach (var document in allDocuments)
            {
                var isAllowPaper = document.GetFieldValue("Sop.Defecto.P");
                var isAllowOhter = document.GetFieldValue("Sop.Defecto.O");
                if ((isAllowPaper != null && isAllowPaper.Value.Equals("true")) ||
                    (isAllowOhter != null && isAllowOhter.Value.Equals("true")))
                {
                    if (!isArchived)
                    {
                        if (GetContainer(document) == null)
                        {
                            documents.Add(document);
                        }
                    }
                    else
                    {
                        if (GetContainer(document) != null)
                        {
                            documents.Add(document);
                        }
                    }
                }
            }
            return documents;
        }


        public List<Document> ViewDocumentArchived(List<Document> allDocuments, bool isArchived)
        {
            var documents = new List<Document>();
            foreach (var document in allDocuments)
            {
                var isAllowPaper = document.GetFieldValue("Sop.Defecto.P");
                var isAllowOther = document.GetFieldValue("Sop.Defecto.O");
                if ((isAllowPaper != null && isAllowPaper.Value.Equals("true")) ||
                    (isAllowOther != null && isAllowOther.Value.Equals("true")))
                {
                    if (!document.IsArchived)
                    {
                        if (GetContainer(document) == null)
                        {
                            documents.Add(document);
                        }
                    }
                    else
                    {
                        if (GetContainer(document) != null)
                        {
                            documents.Add(document);
                        }
                    }
                }
            }
            return documents;
        }

        public List<ContainerType> FindContainerTypeHierchice(string containerTypeParentCode, string opcion, string containerTypeCode)
        {
            var containerType = new List<ContainerType>();
            var allCode = FindAllContainerTypes().Where(x => x.Code != "RootContainerType").Select(x => x.Code);
            if (containerTypeParentCode.Equals("RootContainerType") && opcion.Equals("down"))
            {
                containerType = FindAllContainerTypes().Where(x => x.Code != "RootContainerType").ToList();
            }
            else
            {
                if (containerTypeParentCode.Equals("RootContainerType"))
                    containerTypeParentCode = "00";
                foreach (var code in allCode)
                {
                    try
                    {
                        if (opcion.Equals("up"))
                        {
                            if ((containerTypeCode.CompareTo(code) > 0 && containerTypeParentCode.CompareTo(code) < 0) ||
                                code.Contains(containerTypeCode))
                            {
                                containerType.Add(GetContainerType(code));
                            }
                        }
                        else
                        {
                            if (containerTypeParentCode.CompareTo(code) < 0)
                            {
                                containerType.Add(GetContainerType(code));
                            }

                        }
                    }
                    catch(FormatException)
                    {

                    }
                }
            }
            return containerType.OrderBy(x => x.Code).ToList();
        }

        public Document SetDocumentArchivo(Document document, Container container, string almacen)
        {
            document = SetFieldValue(document, container);
            UpdateDatesContainer(container, new List<Document> { document });
            var tipoArchivoValues = ArchivoSettings.Current.TipoArchivo;
            var tipoAlmacenValues = ArchivoSettings.Current.TipoAlmacenDoc;
            var estadoprestamosValues = ArchivoSettings.Current.EstadoPrestamoDoc;
            if (tipoArchivoValues != null && tipoAlmacenValues != null && estadoprestamosValues != null)
            {
                var valuesTipo = tipoArchivoValues.Split(',');
                var valuesAlmacen = tipoAlmacenValues.Split(',');
                var valuesPrestamo = estadoprestamosValues.Split(',');
                if (valuesTipo.Count() > 3 && valuesAlmacen.Count() > 4 && valuesPrestamo.Count() > 2)
                {
                    if (almacen.Equals(valuesTipo[2]))
                    {
                        document.SetFieldValue(
                            IsEmptyFieldValue(document, "Doc.DatosUbicFisica.Almacen")
                                ? CustomFieldService.GetField("Doc.DatosUbicFisica.Almacen")
                                : document.GetFieldValue("Doc.DatosUbicFisica.Almacen").Field,
                            valuesAlmacen[2]);
                    }
                    if (almacen.Equals(valuesTipo[3]))
                    {
                        document.SetFieldValue(
                            IsEmptyFieldValue(document, "Doc.DatosUbicFisica.Almacen")
                                ? CustomFieldService.GetField("Doc.DatosUbicFisica.Almacen")
                                : document.GetFieldValue("Doc.DatosUbicFisica.Almacen").Field,
                            valuesAlmacen[3]);
                    }
                    if (almacen.Equals(valuesTipo[1]))
                    {
                        document.SetFieldValue(
                            IsEmptyFieldValue(document, "Doc.DatosUbicFisica.Almacen")
                                ? CustomFieldService.GetField("Doc.DatosUbicFisica.Almacen")
                                : document.GetFieldValue("Doc.DatosUbicFisica.Almacen").Field,
                            valuesAlmacen[1]);
                    }
                    document.SetFieldValue(
                        IsEmptyFieldValue(document, "Doc.DatosUbicFisica.Almacen")
                            ? CustomFieldService.GetField("Doc.DatosUbicFisica.Almacen")
                            : document.GetFieldValue("Doc.DatosUbicFisica.Almacen").Field,
                        valuesAlmacen[4]);
                    document.SetFieldValue(
                        IsEmptyFieldValue(document, "Doc.DatosUbicFisica.Estado")
                            ? CustomFieldService.GetField("Doc.DatosUbicFisica.Estado")
                            : document.GetFieldValue("Doc.DatosUbicFisica.Estado").Field,
                        valuesPrestamo[1]);
                }
            }
            return document;
        }

        public Document SetFieldValue(Document document, Container container)
        {
            document.SetFieldValue(
                IsEmptyFieldValue(document, "Doc.DatosUbicFisica.CodContenedor")
                    ? CustomFieldService.GetField("Doc.DatosUbicFisica.CodContenedor")
                    : document.GetFieldValue("Doc.DatosUbicFisica.CodContenedor").Field,
                container.Id.ToString());

            document.SetFieldValue(
                IsEmptyFieldValue(document, "Doc.DatosUbicFisica.FechaUltUbicacion")
                    ? CustomFieldService.GetField("Doc.DatosUbicFisica.FechaUltUbicacion")
                    : document.GetFieldValue("Doc.DatosUbicFisica.FechaUltUbicacion").Field,
                DateTime.Now.ToUniversalTime().ToString());

            return document;
        }

        public bool IsEmptyFieldValue(Document document, String code)
        {
            var fieldValue = document.GetFieldValue(code);
            if (fieldValue == null)
                return true;
           return false;
        }

        public bool GetDocumentToShow(Document document, Organization organization)
        {
            if (document != null)
            {
                var isAllowPaper = document.GetFieldValue("Sop.Defecto.P");
                var isAllowOther = document.GetFieldValue("Sop.Defecto.O");
                var organizationDoc = GetOrganization(document);

                if ((isAllowPaper != null && isAllowPaper.Value.Equals("true") ||
                     (isAllowOther != null && isAllowOther.Value.Equals("true")) && organizationDoc == organization))
                {
                    if (document.WorkflowState.Equals("PaperWorkDone"))
                        return true;
                }
            }
            return false;
        }

        public Container DeleteRelationsContainer(Container container, List<Document> documents, bool delete)
        {
            var ServicioService = ServiceLocator.Current.GetInstance<IServiceService>();
            var fechaMayor = container.GetFieldValue("Cod.Almacen.FechaExtremaFinal");
            var fechaMenor = container.GetFieldValue("Cod.Almacen.FechaExtremaInicial");

            if (fechaMayor != null)
            {
                container.SetFieldValue(fechaMayor.Field, new DateTime().ToString());
            }
            if (fechaMenor != null)
            {
                container.SetFieldValue(fechaMenor.Field, DateTime.Now.ToUniversalTime().AddDays(1).ToString());
            }
            int numDocs = 0, numFolios = 0;
            foreach (var document in documents)
            {
                if (!ServicioService.IsBorrowing(document.Id))
                {
                    document.SetFieldValue(
                        IsEmptyFieldValue(document, "Doc.DatosUbicFisica.CodContenedor")
                            ? CustomFieldService.GetField("Doc.DatosUbicFisica.CodContenedor")
                            : document.GetFieldValue("Doc.DatosUbicFisica.CodContenedor").Field,
                        Guid.Empty.ToString());

                    var estadoPrestamosValues = ArchivoSettings.Current.EstadoPrestamoDoc;
                    if (estadoPrestamosValues != null)
                    {
                        var values = estadoPrestamosValues.Split(',');
                        if (values.Count() > 2)
                        {
                            document.SetFieldValue(
                                IsEmptyFieldValue(document, "Doc.DatosUbicFisica.Estado")
                                    ? CustomFieldService.GetField("Doc.DatosUbicFisica.Estado")
                                    : document.GetFieldValue("Doc.DatosUbicFisica.Estado").Field,
                                values[0]);
                        }
                    }

                    if (delete)
                    {
                        var tipoAlmanceDoc = ArchivoSettings.Current.TipoAlmacenDoc;
                        if (tipoAlmanceDoc != null)
                        {
                            var values = tipoAlmanceDoc.Split(',');
                            if (values.Count() > 4)
                            {
                                document.SetFieldValue(
                                    IsEmptyFieldValue(document, "Doc.DatosUbicFisica.Almacen")
                                        ? CustomFieldService.GetField("Doc.DatosUbicFisica.Almacen")
                                        : document.GetFieldValue("Doc.DatosUbicFisica.Almacen").Field,
                                    values[0]);
                            }
                        }
                    }

                    DocumentService.SaveDocument(document, false);
                    container.Documents.Remove(document);
                    var folios = GetFolioNumber(document);
                    container.PorcetajeUso = container.PorcetajeUso - folios;
                    numDocs++;
                    numFolios += folios;
                    var serviceState = ServicioService.IsInService(document);
                    if (serviceState != null)
                    {
                        ServicioService.DeleteServiceDocumentState(serviceState);
                    }
                }
            }
            RestarJerarquia(container, numDocs, numFolios, 0, 0);
            UpdateDatesContainer(container, container.Documents.ToList());
            return container;
        }

        public Container DeleteRelationsContainer(Document document, bool delete)
        {
            var servicioService = ServiceLocator.Current.GetInstance<IServiceService>();
            var container = GetContainer(document);
            var fechaMayor = container.GetFieldValue("Cod.Almacen.FechaExtremaFinal");
            var fechaMenor = container.GetFieldValue("Cod.Almacen.FechaExtremaInicial");

            if (fechaMayor != null)
            {
                container.SetFieldValue(fechaMayor.Field, new DateTime().ToString());
            }
            if (fechaMenor != null)
            {
                container.SetFieldValue(fechaMenor.Field, DateTime.Now.ToUniversalTime().AddDays(1).ToString());
            }
            if (!servicioService.IsBorrowing(document.Id))
            {
                document.SetFieldValue(
                    IsEmptyFieldValue(document, "Doc.DatosUbicFisica.CodContenedor")
                        ? CustomFieldService.GetField("Doc.DatosUbicFisica.CodContenedor")
                        : document.GetFieldValue("Doc.DatosUbicFisica.CodContenedor").Field,
                    Guid.Empty.ToString());

                var estadoPrestamosValues = ArchivoSettings.Current.EstadoPrestamoDoc;
                if (estadoPrestamosValues != null)
                {
                    var values = estadoPrestamosValues.Split(',');
                    if (values.Count() > 2)
                    {
                        document.SetFieldValue(
                            IsEmptyFieldValue(document, "Doc.DatosUbicFisica.Estado")
                                ? CustomFieldService.GetField("Doc.DatosUbicFisica.Estado")
                                : document.GetFieldValue("Doc.DatosUbicFisica.Estado").Field,
                            values[0]);
                    }
                }
                
                if (delete)
                {
                    var tipoAlmanceDoc = ArchivoSettings.Current.TipoAlmacenDoc;
                    if (tipoAlmanceDoc != null)
                    {
                        var values = tipoAlmanceDoc.Split(',');
                        if (values.Count() > 4)
                        {
                            document.SetFieldValue(
                                IsEmptyFieldValue(document, "Doc.DatosUbicFisica.Almacen")
                                    ? CustomFieldService.GetField("Doc.DatosUbicFisica.Almacen")
                                    : document.GetFieldValue("Doc.DatosUbicFisica.Almacen").Field,
                                values[0]);
                        }
                    }
                }
                DocumentService.SaveDocument(document, false);
                container.Documents.Remove(document);
                int folios = GetFolioNumber(document);
                container.PorcetajeUso = container.PorcetajeUso - GetFolioNumber(document);
                RestarJerarquia(container, 1, folios, 0, 0);
                var serviceState = servicioService.IsInService(document);
                if (serviceState != null)
                {
                    servicioService.DeleteServiceDocumentState(serviceState);
                }
            }
            UpdateDatesContainer(container, container.Documents.ToList());
            return container;
        }

        public Container DeleteRelationsContainer(Container container, List<ArchiveViewerEntity> casefolders, bool delete)
        {
            var ServicioService = ServiceLocator.Current.GetInstance<IServiceService>();
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var compressService = ServiceLocator.Current.GetInstance<ICompressService>();

            foreach (var item in casefolders.Where(x => !x.IsInactive))
            {
                if (!item.IsInactive)
                {
                    var casefolder = documentService.GetCaseFolder(item.Id);
                    if (!ServicioService.IsBorrowing(item.Id, true))
                    {
                        casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Signatura"), "");
                        casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"), "");
                        var estadoprestamoValues = ArchivoSettings.Current.EstadoPrestamoExp;
                        if (estadoprestamoValues != null)
                        {
                            var values = estadoprestamoValues.Split(',');
                            if (values.Count() > 2)
                            {
                                casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.EstadoPrest"), values[0]);
                            }
                        }

                        casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.FechaUltAlmac"),DateTime.Now.ToLongDateString());
                        if (delete)
                        {
                            var ubicacionesValues = ArchivoSettings.Current.TipoAlmacenExp;
                            if (ubicacionesValues != null)
                            {
                                var values = ubicacionesValues.Split(',');
                                if (values.Count() > 4)
                                {
                                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), values[0]);
                                }
                            }
                        }
                        documentService.SaveCaseFolder(casefolder, false);
                        container.CaseFolders.Remove(casefolder);
                    }
                }
            }

            foreach (var item in casefolders.Where(x => x.IsInactive))
            {
                var folderCompressed = compressService.GetFolderCompressed(item.Id);
                container.FoldersCompressed.Remove(folderCompressed);
            }
            return container;
        }

        public void DeleteRelationsContainer(CaseFolder casefolder)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Signatura"), "");
            casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"), "");
            var estadoprestamoValues = ArchivoSettings.Current.EstadoPrestamoExp;
            if (estadoprestamoValues != null)
            {
                var values = estadoprestamoValues.Split(',');
                if (values.Count() > 2)
                {
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.EstadoPrest"), values[0]);
                }
            }
            casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.FechaUltAlmac"), DateTime.Now.ToLongDateString());
            var ubicacionesValues = ArchivoSettings.Current.TipoAlmacenExp;
            if (ubicacionesValues != null)
            {
                var values = ubicacionesValues.Split(',');
                if (values.Count() > 4)
                {
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), values[0]);
                }
            }
            documentService.SaveCaseFolder(casefolder, false);
        }

        public Container GetContainerByFolderCompressed(Guid folderCompressedId)
        {
            var compressService = ServiceLocator.Current.GetInstance<ICompressService>();
            var folderCompressed = compressService.GetFolderCompressed(folderCompressedId);
            if (folderCompressed != null)
            {
                return ContainerRepository.FindAll().FirstOrDefault(x => x.FoldersCompressed.Contains(folderCompressed));
            }
            return null;
        }

        public void UpdateDatesContainer(Container container, List<Document> docs)
        {

            if (docs != null && docs.Count > 0)
            {
                var fechaMayor = container.GetFieldValue("Cod.Almacen.FechaExtremaFinal");
                var fechaMenor = container.GetFieldValue("Cod.Almacen.FechaExtremaInicial");
                if (fechaMayor != null && fechaMayor.Value == null)
                    fechaMayor.Value = new DateTime().ToString();
                if (fechaMenor != null && fechaMenor.Value == null)
                    fechaMenor.Value = DateTime.Now.ToUniversalTime().AddDays(1).ToString();

                var fechaMayorDoc = docs.Select(x => x.DateCreated).Max();
                var fechaMenorDoc = docs.Select(x => x.DateCreated).Min();
                if (fechaMayor != null)
                {
                    if (fechaMayorDoc > DateTime.Parse(fechaMayor.Value))
                    {
                        container.SetFieldValue(fechaMayor.Field, fechaMayorDoc.ToString());
                    }
                }
                else
                {
                    container.SetFieldValue(CustomFieldService.GetField("Cod.Almacen.FechaExtremaFinal"),fechaMayorDoc.ToString());
                }

                if (fechaMenor != null)
                {
                    if (fechaMenorDoc < DateTime.Parse(fechaMenor.Value))
                    {
                        container.SetFieldValue(fechaMenor.Field, fechaMenorDoc.ToString());
                    }
                }
                else
                {
                    container.SetFieldValue(CustomFieldService.GetField("Cod.Almacen.FechaExtremaInicial"),fechaMenorDoc.ToString());
                }
            }
        }

        public Task CreateNewTask(Task oldTask, StaticContent content, string controller)
        {
            var newTask = new Task();
            newTask.Link = oldTask.SourceName + "(" + oldTask.SourceCode + ")";
            newTask.SourceController = controller;
            newTask.Reason = oldTask.SourceId.ToString();
            newTask.Priority = oldTask.Priority;
            newTask.SourceCode = content.Code;
            newTask.SourceId = content.Id;
            newTask.SourceName = content.Name;
            newTask.DateCreated = oldTask.DateCreated;
            newTask.ExpirationDate = oldTask.ExpirationDate;
            newTask.SourceState = ((Document)content).WorkflowState;
            return newTask;
        }

        public List<Document> GetDocuments(IEnumerable<Document> documents, string bodega)
        {
            var listDocuments = new List<Document>();
            foreach (var document in documents)
            {
                var bodegaField = document.GetFieldValue(bodega);
                if (bodegaField != null)
                {
                    listDocuments.Add(document);
                }
            }
            return listDocuments;
        }

        public bool IsArchived(Document document)
        {
            var allContainer = FindAllContainer();
            foreach (var container in allContainer)
            {
                if (container.Documents.Contains(document))
                {
                    return false;
                }
            }
            return true;
        }

        public void CloseContainer(Container container)
        {
            if (container.IsClosed)
            {
                return;
            }

            var e = new SaveEventArgs();
            OnBeforeCloseContainer(container, e);
            container.IsClosed = true;
            container = SaveContainer(container, false);
            // Cerramos todas las carpetas hijas
            foreach (var children in container.Children.Where(x => !x.IsArchived))
            {
                if (children.GetType() == typeof(Container))
                {
                    CloseContainer(children);
                }
            }
            OnAfterCloseContainer(container, e);
        }

        public void OpenContainer(Container container)
        {
            if (!container.IsClosed)
            {
                return;
            }

            var e = new SaveEventArgs();
            OnBeforeOpenContainer(container, e);
            container.IsClosed = false;
            SaveContainer(container, false);
            // Abrimos todas las carpetas hijas
            foreach (var children in container.Children)
            {
                if (children.GetType() == typeof(Container))
                {
                    OpenContainer(children);
                }
            }
            OnAfterOpenContainer(container, e);
        }


        public void ScriptCrearDocumentos(int maximo)
        {
            //Obtengo las keyword de los documentos
            var addedKeywords = new Dictionary<string, Keyword>();
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            documentService.FindAllKeywords().ToList().ForEach(x => addedKeywords.Add(x.Code, x));

            for (int i = 0; i < maximo; i++)
            {
                var now = DateTime.Now.ToUniversalTime().ToShortDateString().Replace("/", "_") + "-" + DateTime.Now.ToUniversalTime().ToShortTimeString().Replace(":", "_");
                var document = new Document
                                   {
                                       Code = "doc-" + now,
                                       Title = new CultureString("es-Es", "Doc. aut -" + now),
                                       Mode = DocumentRegistryMode.Normal,
                                       Description =
                                           new CultureString("es-ES", "Documento creado automáticamente el " + now),
                                       Language = "es-ES",
                                       VersionSerieId = Guid.NewGuid(),
                                       Author = "admin",
                                       VersionLabel = "1.0",
                                       DateCreated = DateTime.Now.ToUniversalTime(),
                                       DateModified = DateTime.Now.ToUniversalTime(),
                                       WorkflowStateDate = DateTime.Now.ToUniversalTime(),
                                       WorkflowState = "Pending",
                                       EntityType = documentService.GetDocumentType("crea_aut"),
                                       Folder = documentService.GetFolder("Inbox"),
                                       VersionDetail = "Orignal document",
                                       IsActiveVersion = true
                                   };

                //metadatos
                var soportePapel = CustomFieldService.GetField("Sop.Defecto.P");
                document.SetFieldValue(soportePapel, "true");
                var oficinaProductora = CustomFieldService.GetField("Doc.DatosRetDisp.Ofiprod");
                document.SetFieldValue(oficinaProductora, "MiHospital.Area1");
                //keywords?
                //Archivo anexo
                var archivo = documentService.GetDocument("11.09.83318").MainFile;
                document.MainFile = archivo;
                document.AddChildren(archivo);
                documentService.SaveDocument(document, false);
            }
        }


        #region Eventos

        public static event EventHandler<SaveEventArgs> AfterCloseContainer;

        public void OnAfterCloseContainer(Container container, SaveEventArgs e)
        {
            if (AfterCloseContainer != null)
            {
                AfterCloseContainer(container, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeCloseContainer;

        public void OnBeforeCloseContainer(Container container, SaveEventArgs e)
        {
            if (BeforeCloseContainer != null)
            {
                BeforeCloseContainer(container, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterOpenContainer;

        public void OnAfterOpenContainer(Container container, SaveEventArgs e)
        {
            if (AfterOpenContainer != null)
            {
                AfterOpenContainer(container, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeOpenContainer;

        public void OnBeforeOpenContainer(Container container, SaveEventArgs e)
        {
            if (BeforeOpenContainer != null)
            {
                BeforeOpenContainer(container, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterLabelContainer;

        public void OnAfterLabelContainer(Container container, SaveEventArgs e)
        {
            if (AfterLabelContainer != null)
            {
                AfterLabelContainer(container, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeLabelContainer;

        public void OnBeforeLabelContainer(Container container, SaveEventArgs e)
        {
            if (BeforeLabelContainer != null)
            {
                BeforeLabelContainer(container, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeleteContainer;

        public void OnBeforeDeleteContainer(Container container, DeleteEventArgs e)
        {
            if (BeforeDeleteContainer != null)
            {
                BeforeDeleteContainer(container, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> ValidationDeleteContainer;

        public void OnValidationDeleteContainer(Container container, DeleteEventArgs e)
        {
            if (ValidationDeleteContainer != null)
            {
                ValidationDeleteContainer(container, e);
            }
        }
        #endregion

        public ChangeEntityTypeResult ChangeContainerType(Container container, ContainerType containerType,
                                                          Controller controller, string almacen)
        {
            var result = new ChangeEntityTypeResult { IsSuccess = true };

            if (container == null)
            {
                result.IsSuccess = false;
                result.Message = controller.Resource("Archivo, NullContainer");
                return result;
            }

            if (containerType == null)
            {
                result.IsSuccess = false;
                result.Message = controller.Resource("Archivo, NullContainerType");
                return result;
            }

            if (containerType != null && container.EntityType.Code == containerType.Code)
            {
                result.IsSuccess = false;
                result.Message = controller.Resource("Archivo, SameContainerType");
                return result;
            }
            container.Metadata.Clear();
            var entityTypeParent = GetContainerType(container.Parent.EntityType.Id);
            if (entityTypeParent != null)
            {
                if (containerType.AllowsDocuments)
                {
                    if (container.Organizations == null)
                    {
                        result.IsSuccess = false;
                        result.Message = controller.Resource("Archivo, organizationNull");
                        return result;
                    }

                    if (almacen.IsNullOrEmpty())
                    {
                        result.IsSuccess = false;
                        result.Message = controller.Resource("Archivo, almacenNull");
                        return result;
                    }
                    if (ClearContainersAll(container).Count > 0)
                    {
                        result.IsSuccess = false;
                        result.Message = controller.Resource("Archivo, haveDocumentsBorrows");
                        return result;
                    }
                    container.SetFieldValue(CustomFieldService.GetField("Cod.Archivo.Almacen"), almacen);
                }
                else
                {
                    if (container.Organizations != null)
                    {
                        container.Organizations = null;
                    }
                    if (ClearContainersAll(container).Count > 0)
                    {
                        result.IsSuccess = false;
                        result.Message = controller.Resource("Archivo, haveDocumentsBorrows");
                        return result;
                    }
                    container.Documents = new List<Document>();
                }
            }
            container.EntityType = containerType;
            // Si el workflow del nuevo tipo es diferente, ejecutamos acciones
            container.DateModified = DateTime.Now.ToUniversalTime();
            SaveContainer(container, true);
            return result;
        }

        public List<Document> ClearContainersAll(Container container)
        {
            var servicioService = ServiceLocator.Current.GetInstance<IServiceService>();
            var docs = container.Documents;
            var sw = false;
            foreach (var document in docs)
            {
                if (servicioService.IsBorrowing(document.Id))
                {
                    sw = true;
                    break;
                }
            }
            if (!sw)
            {
                container = DeleteRelationsContainer(container, container.Documents.ToList(), true);
            }
            return container.Documents.ToList();
        }

        public string GetOrganizationName(Document document)
        {
            var org = GetOrganization(document);
            if (org != null)
            {
                return org.Name;
            }
            return "";
        }

        public Organization GetOrganization(Document document)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var organizationField = string.Empty;
            if (document.Parent is CaseFolder cf)
            {
                return GetOrganizationCaseFolder(cf, string.Empty);
            }

            if (document.Parent is Folder parent)
            {
                if (parent.Metadata.ContainsKey(customFieldService.GetField("respOrg")))
                {
                    var organizationCode = parent.Metadata[customFieldService.GetField("respOrg")];
                    organizationField = !organizationCode.Value.IsNullOrEmpty()
                                            ? organizationCode.Value.TrimEnd(',')
                                            : string.Empty;
                }
                else
                {
                    organizationField = customFieldService.GetField("respOrg").DefaultValue.TrimEnd(',');
                }
            }
            if (!organizationField.Equals(string.Empty))
            {
                return userService.GetOrganization(new Guid(organizationField));
            }
            return null;
        }

        public string GetOrganizationName(CaseFolder casefolder)
        {
            var org = GetOrganizationCaseFolder(casefolder);
            if (org != null)
            {
                return org.Name;
            }
            return "";
        }

        public Organization GetOrganizationCaseFolder(CaseFolder item)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var organizationField = string.Empty;

            if (item.Metadata.ContainsKey(customFieldService.GetField("DatosRetDisp.OF.productora")))
            {
                var organizationCode = item.Metadata[customFieldService.GetField("DatosRetDisp.OF.productora")];
                organizationField = !organizationCode.Value.IsNullOrEmpty()
                                        ? organizationCode.Value.TrimEnd(',')
                                        : string.Empty;
            }
            else
            {
                organizationField = customFieldService.GetField("DatosRetDisp.OF.productora").DefaultValue.TrimEnd(',');
            }
            if (Guid.TryParse(organizationField, out Guid idOrg))
            {
                return UserService.GetOrganization(idOrg);
            }
            return userService.GetOrganization(organizationField);
        }

        //Antes se usaba un metadato de referencia, pero se reemplazó por uno fijo por tanto la lógica cambió y ya no es necesario el codeField
        public Organization GetOrganizationCaseFolder(CaseFolder item, string codeField)
        {
            return GetOrganizationCaseFolder(item);
        }

        public int GetIndexDoc(string prefix, string separador, int digitos)
        {
            List<Document> docWithPrefix;
            if (!separador.IsNullOrEmpty())
            {
                docWithPrefix =
                    DocumentService.FindAllDocuments().Where(
                        x => x.Code.StartsWith(prefix) && x.Code.IndexOf(separador) > 0).OrderByDescending(
                            y => y.DateCreated).ToList();
            }
            else
            {
                docWithPrefix =
                    DocumentService.FindAllDocuments().Where(
                        x => x.Code.StartsWith(prefix) && x.Code.Length == prefix.Length + digitos).
                        OrderByDescending(y => y.DateCreated).ToList();
            }
            
            if (docWithPrefix.Any())
            {
                if (!separador.IsNullOrEmpty())
                {
                    foreach (var document in docWithPrefix)
                    {
                        var cad = document.Code.Substring(0, document.Code.LastIndexOf(separador));
                        if (cad.Equals(prefix))
                        {
                            return Int32.Parse(document.Code.Substring(prefix.Length + 1)) + 1;
                        }
                    }
                }
                else
                {
                    foreach (var document in docWithPrefix)
                    {
                        var cad = document.Code.Substring(prefix.Length);
                        if (int.TryParse(cad, out var numero))
                        {
                            return numero + 1;
                        }
                    }
                }
            }
            return 1;
        }

        public int GetIndexExpediente(string prefix, string separador, int digitos)
        {
            var caseFolderWithPrefix = new List<CaseFolder>();
            
                if (!separador.IsNullOrEmpty())
                {
                    caseFolderWithPrefix =
                    DocumentService.FindAllCaseFolders().Where(
                        x => x.Code.StartsWith(prefix) && x.Code.IndexOf(separador) > 0).OrderByDescending(
                            y => y.DateCreated).ToList();
                }
                else
                {
                    caseFolderWithPrefix =
                        DocumentService.FindAllCaseFolders().Where(
                            x => x.Code.StartsWith(prefix) && x.Code.Length == prefix.Length + digitos).
                            OrderByDescending(y => y.DateCreated).ToList();
                }
            
            if (caseFolderWithPrefix.Any())
            {
                if (!separador.IsNullOrEmpty())
                {
                    foreach (var caseFolder in caseFolderWithPrefix)
                    {
                        var cad = caseFolder.Code.Substring(0, caseFolder.Code.LastIndexOf(separador));
                        if (cad.Equals(prefix))
                        {
                            return int.Parse(caseFolder.Code.Substring(prefix.Length + 1)) + 1;
                        }
                    }
                }
                else
                {
                    foreach (var caseFolder in caseFolderWithPrefix)
                    {
                        var cad = caseFolder.Code.Substring(prefix.Length);
                        if (int.TryParse(cad, out var numero))
                        {
                            return numero + 1;
                        }
                    }
                }
            }
            return 1;
        }

        public int GetIndexContainer(string prefix, string separador, int digitos)
        {
            var contWithPrefix = new List<Container>();

            if (!separador.IsNullOrEmpty())
            {
                contWithPrefix =
                    ContainerRepository.FindAll().Where(x => x.Code.StartsWith(prefix) && x.Code.IndexOf(separador) > 0).
                        OrderByDescending(y => y.DateCreated).ToList();

                foreach (var container in contWithPrefix)
                {
                    var cad = container.Code.Substring(0, container.Code.LastIndexOf(separador));
                    if (cad.Equals(prefix))
                    {
                        return int.Parse(container.Code.Substring(prefix.Length + 1)) + 1;
                    }
                }
            }
            else
            {
                contWithPrefix =
                    ContainerRepository.FindAll().Where(x => x.Code.StartsWith(prefix) && x.Code.Length == prefix.Length + digitos)
                        .OrderByDescending(y => y.DateCreated).ToList();

                foreach (var container in contWithPrefix)
                {
                    var cad = container.Code.Substring(prefix.Length);
                    if (int.TryParse(cad, out var numero))
                    {
                        return numero + 1;
                    }
                }
            }
            return 1;
        }

        public Dictionary<string, StateInfo> GetStatesWorkFLow(EntityTypeBase tipoDocumental)
        {
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
            var estados = new Dictionary<string, StateInfo>();
            
            var states = tipoDocumental.Workflow == null ? workflowService.GetAllStates(tipoDocumental.AssociatedWorkflow).Where(x => x.StateName != Core.Workflow.Workflow.BeforeCreateState).ToList() : 
                                                           workflowService.GetAllStates(tipoDocumental.Workflow).Where(x => x.StateName != Core.Workflow.Workflow.BeforeCreateState).ToList();
            foreach (var state in states)
            {
                estados.Add(state.StateName, state);
            }
            return estados;
        }

        public IList<Document> GetAllDocumentsInArchive()
        {
            var documents = FindAllContainer().Select(x => x.Documents).ToList();
            return (IList<Document>)documents;

        }

        public int GetCapacidadMaximaHijos(ContainerType containerType)
        {
            var entityType = GetContainerType(containerType.Code);
            if(entityType == null)return 0;
            var session = (new BurrowFramework().GetSession(typeof(Container)));
            var querystring = string.Format("select Max(total) from( " +
                                            "select count (c.containerId) as total, c.parentcontainer " +
                                            "from containers as c inner join containers as pc on c.parentcontainer=pc.containerId " +
                                            "where pc.EntityTypeId='{0}' and pc.IsArchived=0 and c.IsArchived=0 " +
                                            "group by c.parentcontainer)c", entityType.Id);
            IQuery query = session.CreateSQLQuery(querystring);
            int mayor = query.UniqueResult<int>();
            return mayor;
        }

        public int GetCapacidadMaximaDocsHijos(ContainerType containerType)
        {
            var contenedores = FindAllContainer().Where(x => x.EntityType.Code.Equals(containerType.Code));
            int mayor = 0;
            foreach (var contenedor in contenedores)
            {
                int numFolios = 0;
                foreach (var document in contenedor.Documents)
                {
                    numFolios += GetFolioNumber(document);
                }
                if (mayor < numFolios)
                {
                    mayor = numFolios;
                }
            }
            return mayor;
        }

        public bool IsMetadatosOkArchive(Container container, Document document)
        {
            var metaPapel = CustomFieldService.GetField("Sop.Defecto.P");
            bool isPapel = false;
            bool isOther = false;
            if (document.Metadata.ContainsKey(metaPapel))
            {
                isPapel = Convert.ToBoolean(document.Metadata[metaPapel].Value);
            }
            if (!isPapel)
            {
                var metaOther = CustomFieldService.GetField("Sop.Defecto.O");
                if (document.Metadata.ContainsKey(metaOther))
                {
                    isOther = Convert.ToBoolean(document.Metadata[metaOther].Value);
                }
            }
            bool organizacionOk = false;
            var organization = GetOrganization(document);
            var validarOrganizacion = ArchivoSettings.Current.ValidateOrganizationInArchive;
             
            if (organization != null && (validarOrganizacion == false || container.Organizations == organization))
            {
                organizacionOk = true;
            }

            var tipoArchivo = "";
            var tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
            if (tipoAlmacenValues != null)
            {
                var values = tipoAlmacenValues.Split(',');
                if (values.Count() > 3)
                {
                    switch (document.WorkflowState)
                    {
                        case "ArchivedOnAG":
                            tipoArchivo = values[1];
                            break;
                        case "ArchivedOnAC":
                            tipoArchivo = values[2];
                            break;
                        case "ArchivedOnAH":
                            tipoArchivo = values[3];
                            break;
                    }

                    bool almacenOk = false;
                    var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen");
                    if (almacenContainer != null &&
                        (almacenContainer.Value.Equals(tipoArchivo) || almacenContainer.Value.Equals(values[0])))
                    {
                        almacenOk = true;
                    }

                    if ((isPapel || isOther) && almacenOk && organizacionOk) return true;
                }
            }
            return false;
        }

        public bool IsMetadatosOkCaseFolderArchive(Container container, CaseFolder caseFolder, bool esAltaMasiva)
        {
            bool organizacionOk = false;
            var organization = GetOrganizationCaseFolder(caseFolder, "respOrg");
            var validarOrganizacion = ArchivoSettings.Current.ValidateOrganizationInArchive;
            if (esAltaMasiva || (organization != null && (validarOrganizacion == false || container.Organizations == organization)))
            {
                organizacionOk = true;
            }
            var tipoArchivo = "";
            var tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
            if (tipoAlmacenValues != null)
            {
                var values = tipoAlmacenValues.Split(',');
                if (values.Count() > 3)
                {
                    switch (caseFolder.WorkflowState)
                    {
                        case "ArchivedOnAG":
                            tipoArchivo = values[1];
                            break;
                        case "ArchivedOnAC":
                            tipoArchivo = values[2];
                            break;
                        case "ArchivedOnAH":
                            tipoArchivo = values[3];
                            break;
                    }
                    bool almacenOk = false;
                    var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen");
                    if (esAltaMasiva || (almacenContainer != null &&
                        (almacenContainer.Value.Equals(tipoArchivo) || almacenContainer.Value.Equals(values[0]))))
                    //ALEMSYS(almacenContainer.Value.Equals(tipoArchivo) || almacenContainer.Value.Equals("140")))
                    {
                        almacenOk = true;
                    }
                    if (almacenOk && organizacionOk) return true;
                }
            }
            return false;
        }

        public bool CreateCasefolderArchive(FieldValue signaturaTopografica, CaseFolder casefolder, Container container,
                                            string tipoAlmacen)
        {

            var tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
            var estadoPrestamoValues = ArchivoSettings.Current.EstadoPrestamoExp;
            if (tipoAlmacenValues != null)
            {
                var values = tipoAlmacenValues.Split(',');
                var valuesPrest = estadoPrestamoValues.Split(',');
                if (values.Count() > 3 && valuesPrest.Count() >= 2)
                {
                    Container folder;
                    var codeFolder = "F." + casefolder.Code;
                    if (signaturaTopografica != null && signaturaTopografica.Value != null && !signaturaTopografica.Value.Equals(string.Empty))
                    {
                        folder = GetContainer(new Guid(signaturaTopografica.Value));
                    }
                    else
                    {
                        folder = GetContainer("F." + casefolder.Code);
                        if (folder == null)
                        {
                            var tipoFolder = GetContainerType("06");
                            folder = new Container
                                         {

                                             Name = casefolder.Name,
                                             Code = codeFolder,
                                             Title = new CultureString("es-ES", casefolder.Name),
                                             EntityType = tipoFolder,
                                             Language = "es-ES",
                                             PorcetajeUso = 0,
                                             capacidadContenedores = tipoFolder.CapacityContainer,
                                             Documents = new List<Document>()
                                         };

                            SumarJerarquia(container, 0, 0, 0, 1);
                        }
                    }

                    var almacenFolder = folder.GetFieldValue("Cod.Archivo.Almacen");
                    var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen");
                    //Si ya el folder está almacenado, se cambia el container tomando ahora la caja donde él está.
                    //Solo se cambia de caja cuando el almacén del folder es diferente al de la nueva caja
                    if (almacenFolder != null && almacenFolder.Value != null && almacenFolder.Value.Equals(almacenContainer.Value))
                    {
                        container = folder.Parent;
                    }
                    else
                    {
                        folder.Parent = container;
                        folder.ParentContainer = container;
                        folder.SetFieldValue(CustomFieldService.GetField("Cod.Archivo.Almacen"), almacenContainer.Value);
                        folder.Organizations = container.Organizations;
                        folder.SignaturaTopografica = GetSignaturaTopografica(folder);
                    }
                    folder = SaveContainer(folder, false);
                    if (casefolder.FieldValues.Any(x=>x.Field.Code == "Exp.UbicFisica.Signatura"))
                    {
                        casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Signatura"), folder.Id.ToString());
                    }
                    else
                    {
                        casefolder.FieldValues.Add(new FieldValue
                        {
                            Field = CustomFieldService.GetField("Exp.UbicFisica.Signatura"),
                            Value = folder.Id.ToString()
                        }); 
                    }

                    if (casefolder.FieldValues.Any(x=>x.Field.Code == "Exp.UbicFisica.SignaturaCaja"))
                    {
                        casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"),folder.Parent.Code);
                    }
                    else
                    {
                        casefolder.FieldValues.Add(new FieldValue
                        {
                            Field = CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"),
                            Value = folder.Parent.Code
                        });  
                    }
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.EstadoPrest"), valuesPrest[1]);
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.FechaUltAlmac"), DateTime.Now.ToLongDateString());
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), tipoAlmacen);
                    DocumentService.UpdateCaseFolder(casefolder);
                    var organization = GetOrganizationCaseFolder(casefolder, "respOrg");
                    var validarOrganizacion = ArchivoSettings.Current.ValidateOrganizationInArchive;
                    if (validarOrganizacion == false || (folder.Organizations == organization && organization != null))
                    {

                        AlmacenarDocsDeExpedientes(casefolder, folder);
                        foreach (var subfolder in casefolder.Folders)
                        {
                            var codeSubFolder = "SF." + subfolder.Code;
                            var subfolderContainer = GetContainer(codeSubFolder);
                            if (subfolderContainer == null)
                            {
                                var tipoFolder = GetContainerType("07");
                                subfolderContainer = new Container
                                                         {

                                                             Name = subfolder.Name,
                                                             Code = codeSubFolder,
                                                             Title = new CultureString("es-ES", subfolder.Name),
                                                             Parent = folder,
                                                             ParentContainer = folder,
                                                             EntityType = tipoFolder,
                                                             Organizations = container.Organizations,
                                                             Language = "es-ES",
                                                             PorcetajeUso = 0,
                                                             capacidadContenedores = tipoFolder.CapacityContainer,
                                                             Documents = new List<Document>()
                                                         };
                            }
                            subfolderContainer.SignaturaTopografica = GetSignaturaTopografica(subfolderContainer);
                            subfolderContainer.Organizations = folder.Organizations;
                            subfolderContainer.SetFieldValue(CustomFieldService.GetField("Cod.Archivo.Almacen"), almacenContainer.Value);
                            SaveContainer(subfolderContainer, true);
                            if (subfolder.Metadata.ContainsKey(CustomFieldService.GetField("Exp.UbicFisica.Signatura")))
                            {
                                subfolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Signatura"),folder.Id.ToString());
                            }
                            if (subfolder.Metadata.ContainsKey(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja")))
                            {
                                subfolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"),folder.Parent.Code);
                            }
                            subfolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), tipoAlmacen);
                            subfolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.EstadoPrest"), valuesPrest[1]);
                            subfolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.FechaUltAlmac"),DateTime.Now.ToLongDateString());
                            DocumentService.SaveFolder(subfolder, true);
                            AlmacenarDocsDeExpedientes(subfolder, subfolderContainer);
                        }
                        return true;
                    }
                }
            }
            return false;
        }


        public bool CreateCasefolderArchive2(FieldValue signaturaTopografica, CaseFolder casefolder, Container container, string tipoAlmacen)
        {
            var tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
            var estadoPrestamoValues = ArchivoSettings.Current.EstadoPrestamoExp;
            if (tipoAlmacenValues != null)
            {
                var values = tipoAlmacenValues.Split(',');
                var valuesPrest = estadoPrestamoValues.Split(',');
                if (values.Count() > 3 && valuesPrest.Count() >= 2)
                {
                    
                    Container folder;
                    var codeFolder = "F." + casefolder.Code;
                    var tipoFolder = GetContainerType("06");

                    folder = new Container
                    {

                        Name = casefolder.Name,
                        Code = codeFolder,
                        Title = new CultureString("es-ES", casefolder.Name),
                        EntityType = tipoFolder,
                        Language = "es-ES",
                        PorcetajeUso = 0,
                        capacidadContenedores = tipoFolder.CapacityContainer,
                        Documents = new List<Document>()
                    };

                    SumarJerarquia(container, 0, 0, 0, 1);
                    var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen");
                    folder.Parent = container;
                    folder.ParentContainer = container;
                    folder.SetFieldValue(CustomFieldService.GetField("Cod.Archivo.Almacen"), almacenContainer.Value);
                    folder.Organizations = container.Organizations;
                    folder.SignaturaTopografica = container.Code;
                    folder = SaveContainer(folder, false);
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Signatura"), folder.Id.ToString());
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.SignaturaCaja"),folder.Parent.Code);
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.EstadoPrest"), valuesPrest[1]);
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.FechaUltAlmac"), DateTime.Now.ToLongDateString());
                    casefolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.Almacen"), tipoAlmacen);
                    DocumentService.UpdateCaseFolder(casefolder);
                    return true;
                }
            }
            return false;
        }


        public void AlmacenarDocsDeExpedientes(Folder folder, Container container)
        {
            var archivoservice = ServiceLocator.Current.GetInstance<IArchivoService>();
            var documents = folder.Documents;
            var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen");
            foreach (var document in documents)
            {
                if (!container.Documents.Contains(document) && document.GetFieldValue("Sop.Defecto.El") != null &&
                    (document.GetFieldValue("Sop.Defecto.El").Value == null ||
                     (document.GetFieldValue("Sop.Defecto.El").Value != null &&
                      document.GetFieldValue("Sop.Defecto.El").Value.Equals("false"))))
                {
                    var folios = archivoservice.GetFolioNumber(document);
                    var archive = archivoservice.GetCapacityContainerToArchive(container, folios);
                    if (archive <= ((ContainerType)container.EntityType).CapacityDocument)
                    {
                        var doc = DocumentService.SaveDocument(SetDocumentArchivo(document,container,almacenContainer.Value), false);
                        var currentContainer = archivoservice.GetContainer(doc);
                        if (currentContainer != null)
                        {
                            currentContainer.Documents.Remove(doc);
                            archivoservice.SaveContainer(currentContainer, false);
                        }
                        container.Documents.Add(doc);
                        container.PorcetajeUso = container.PorcetajeUso + folios;
                    }
                }
            }
            UpdateDatesContainer(container, container.Documents.ToList());
            archivoservice.SaveContainer(container, false);
        }

        public string GetSignaturaTopografica(Container container)
        {
            if (container == null) return string.Empty;
            var current = container.Parent;
            if (current == null) return string.Empty;
            return current.Code;
        }


        public IQueryOver<Container, Container> FindAllowedChidContainers(Container container, IPrincipal principal,string permission)
        {
            return
                this.ContainerRepository.FindAllFiltered(
                    x => x.Parent == container && x.GetType() == typeof(Container),
                    principal, permission);
        }

        public string Migration(int index, int cantidad)
        {
            int i = 0;
            string log = "";
            if (cantidad < 200)
            {
                log += Migration("[23-05-2013]", index, cantidad);
            }
            else
            {
                var tope = cantidad / 200;
                while (i < tope)
                {
                    log += Migration("[23-05-2013]", index, 200);
                    i++;
                    index = index + 200;
                }
            }
            return log;
        }

        public IEnumerable<Container> FindAllowedChidContainersPaged(Container container, IPrincipal principal,
                                                                     string permission, int? page, int? size,
                                                                     out int count)
        {
            var containers =
                this.ContainerRepository.FindAllFiltered(
                    x => x.Parent == container && x.GetType() == typeof(Container) && !x.IsArchived,
                    principal, permission);

            count = 200;
            if (page.HasValue && size.HasValue)
            {
                var firstResult = (page - 1) * size;
                containers.Skip(firstResult.Value).Take(size.Value + 1);
            }

            containers = containers.OrderBy(x => x.Code).Asc;
            var containerList = containers.List<Container>();
            containers.Cacheable();
            return containerList;
        }

        /// <summary>
        /// Ordena el listado de contenedores por un atributo del contenido, si no se puede ordenar por ese atributo se ordena por defecto por código.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        public IQueryOver<Container, Container> OrderContainersQuery(IQueryOver<Container, Container> c, string column, bool @descending)
        {
            return this.ContainerRepository.OrderQueryBy(c, column, descending);
        }

        public IQueryOver<Container, Container> FindAllowedChildContainers(Container container, IPrincipal principal, string permission)
        {
            return this.ContainerRepository.FindAllFiltered(x => x.Parent == container, principal, permission);
        }


        public static string GetFilePath(string fileName)
        {
            const string dataPath = "dataPath";
            const string UNCDataPath = "UNCDataPath";

            var appSettings = ConfigurationManager.AppSettings;
            if (!appSettings.HasKeys())
            {
                throw new ConfigurationErrorsException("No existen entradas de configuración");
            }

            string[] dataPathValues = appSettings.GetValues(dataPath);
            string[] UNCDataPathValues = appSettings.GetValues(UNCDataPath);

            if (dataPathValues == null && UNCDataPathValues == null)
            {
                throw new ConfigurationErrorsException(
                    string.Format( "No existe una entrada de configuración en appSettings.config para las claves \"{0} y {1}\"", dataPath, UNCDataPath));
            }

            var pathWithFileName = string.Empty;
            if (dataPathValues != null && dataPathValues.Count() == 1)
            {
                var customSetting = dataPathValues[0];
                if (customSetting == null)
                {
                    throw new ConfigurationErrorsException(string.Format("No existe una entrada de configuración en appSettings.config para la clave {0}", dataPath));
                }

                var dataFolderPath = customSetting.Replace("~",
                                                           AppDomain.CurrentDomain.BaseDirectory.Substring(0,
                                                                                                           AppDomain.
                                                                                                               CurrentDomain
                                                                                                               .
                                                                                                               BaseDirectory
                                                                                                               .Count() -
                                                                                                           1));
                pathWithFileName = string.Concat(dataFolderPath, fileName);
            }
            else
            {
                if (UNCDataPathValues != null && UNCDataPathValues.Count() == 1)
                {
                    var customSetting = UNCDataPathValues[0];
                    if (customSetting == null)
                    {
                        throw new ConfigurationErrorsException( string.Format( "No existe una entrada de configuración en appSettings.config para la clave {0}", UNCDataPath));
                    }
                    pathWithFileName = string.Concat(customSetting, fileName);
                }
            }

            if (!System.IO.File.Exists(pathWithFileName))
            {
                throw new FileNotFoundException("El fichero de configuración no existe en Config", fileName);
            }
            return pathWithFileName;
        }

        public string Migration(string table, int index, int count)
        {
            var cont = index;
            var log = "<ul>";
            var path = GetFilePath("bd2003.mdb");
            var pathLog = GetFilePath("log.txt");
            var conn = new OleDbConnection();
            DataSet dsDatos = new DataSet();
            var contenedores = new List<Container>();
            // TODO: Modify the connection string and include any
            // additional required properties for your database.
            conn.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;" +
                                    @"Data source=" + path + ";" +
                                    @"Persist Security Info=False;";
            try
            {

                int start = index;
                int top = index + count - 1;
                conn.Open();
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
                var uSerService = ServiceLocator.Current.GetInstance<IUserService>();
                var entityType = archivoService.GetContainerType("06");
                var field1 = customFieldService.GetField("ONeilBasicData.01");
                var field2 = customFieldService.GetField("ONeilBasicData.02");
                var field3 = customFieldService.GetField("ONeilBasicData.03");
                var field4 = customFieldService.GetField("ONeilBasicData.04");
                var field5 = customFieldService.GetField("ONeilBasicData.05");
                var field6 = customFieldService.GetField("ONeilBasicData.06");
                var field7 = customFieldService.GetField("ONeilBasicData.07");
                var field8 = customFieldService.GetField("ONeilBasicData.08");
                var field9 = customFieldService.GetField("ONeilBasicData.09");
                var field10 = customFieldService.GetField("ONeilBasicData.10");
                var field11 = customFieldService.GetField("ONeilBasicData.11");
                var field12 = customFieldService.GetField("ONeilBasicData.12");
                var field13 = customFieldService.GetField("ONeilBasicData.13");
                var field14 = customFieldService.GetField("ONeilBasicData.14");
                var field15 = customFieldService.GetField("ONeilBasicData.15");//N. Asignado
                var field16 = customFieldService.GetField("ONeilBasicData.16"); // Nombre del sustituto
                var field17 = customFieldService.GetField("ONeilBasicData.17"); // Cédula sustituto
                var fieldEliminado = customFieldService.GetField("Cod.Almacen.Eliminado"); // Contenedor eliminado Si/No
                var fieldPrestamo = customFieldService.GetField("Cod.Almacen.Prestamo");
                var defaultOrganization = UserService.GetOrganization(Organization.RootCode);
                var defaultParent = archivoService.GetContainer("modtemp");
                var organizations = new List<Organization>();
                var cajas = new List<Container>();
                var bodegas = new List<Container>();

                var fieldAlmacen = customFieldService.GetField("Cod.Archivo.Almacen"); // Cédula sustituto
                var tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
                var values = tipoAlmacenValues.Split(',');
                OleDbDataAdapter adap =
                    new OleDbDataAdapter(
                        "SELECT TOP " + count + " * FROM " + table + " WHERE " + table + ".[Id]  BETWEEN " + start +
                        " and " + top, conn.ConnectionString);
                //Creo el DataSet
                //Relleno el adaptador con los datos en memoria
                adap.Fill(dsDatos, table);
                conn.Close();
                foreach (DataRow dr in dsDatos.Tables[0].Rows)
                {
                    var codeBox = "";
                    var ubicacion = "";
                    var cajaalterna = "";
                    var organization = "";
                    Organization Organizacion = null;

                    codeBox = dr["Numero de caja"].ToString();
                    organization = dr["OFicina Productora"].ToString();
                    ubicacion = dr["ubicacion"].ToString();

                    var estado = dr["Estado"].ToString();
                    if (estado.Equals("Perm Out") && ubicacion.IsNullOrEmpty())
                    {
                        ubicacion = "E" + organization.Substring(4);
                    }
                    cajaalterna = dr["Numero Alterno"].ToString();

                    if (codeBox.IsNullOrEmpty())
                    {
                        codeBox = cajaalterna;
                    }
                    if (!organization.IsNullOrEmpty())
                    {
                        var organizacionList = organizations.Where(x => x.Code.Equals(organizations));
                        if (organizacionList.Count() > 0)
                        {
                            Organizacion = organizacionList.FirstOrDefault();

                        }
                        else
                        {
                            Organizacion = UserService.GetOrganization(organization);

                            if (Organizacion != null)
                                organizations.Add(Organizacion);

                        }

                        // temporal mientras se carga eeb
                        if (Organizacion == null)
                        {
                            Organizacion = defaultOrganization;
                        }
                    }
                    if (Organizacion == null)
                    {
                        string logs =
                            "El valor de la columna [Oficina Productora] es inválido, no se ha podido crear el expediente , Registro número " +
                            cont + " de la tabla " + table;

                        using (var file = new StreamWriter(pathLog, true))
                        {
                            file.WriteLine("[" + DateTime.Now + "] " + logs);
                        }


                        log +=
                            "<li><b>Warning</b>: " + logs + "</li>";
                    }
                    else
                    {
                        Container parent;
                        var cajasList = cajas.Where(x => x.Code.Equals(codeBox));
                        if (cajasList.Count() > 0)
                        {
                            parent = cajasList.FirstOrDefault();

                        }
                        else
                        {
                            parent = archivoService.GetContainer(codeBox);
                            if (parent != null)
                            {
                                cajas.Add(parent);
                            }
                        }

                        if (parent == null)
                        {
                            Container parentBox;
                            var bodegasList = bodegas.Where(x => x.Code.Equals(ubicacion));
                            if (bodegasList.Count() > 0)
                            {
                                parentBox = bodegasList.FirstOrDefault();

                            }
                            else
                            {
                                parentBox = archivoService.GetContainer(ubicacion);
                                if (parentBox != null)
                                    bodegas.Add(parentBox);
                            }

                            if (parentBox == null)
                            {
                                parentBox = defaultParent;
                                string logs =
                                    "El valor de la columna [Ubicacion] es inválido, la caja se ha ubicado en la bodega por defecto , Registro número " +
                                    cont + " de la tabla " + table;
                                using (var file = new StreamWriter(pathLog, true))
                                {
                                    file.WriteLine("[" + DateTime.Now + "] " + logs);
                                }

                                log +=
                                    "<li><b>Warning</b>: " + logs + "</li>";
                            }
                            parentBox = new Container
                                            {
                                                capacidadContenedores = 0,
                                                Code = codeBox,
                                                EntityType = archivoService.GetContainerType("05"),
                                                DateCreated = DateTime.Now.ToUniversalTime(),
                                                DateModified = DateTime.Now.ToUniversalTime(),
                                                Parent = parentBox,
                                                Name = codeBox,
                                                Title = new CultureString("es-ES", codeBox),
                                                Organizations = Organizacion,
                                                SignaturaTopografica = ubicacion,
                                                ParentContainer = parentBox,
                                                Description = "",
                                                PorcetajeUso = 0
                                            };

                            parentBox.SetFieldValue(fieldAlmacen,values[0]);
                            parent = SaveCarga(parentBox);
                            cajas.Add(parent);

                        }
                        if (parent != null)
                        {
                            var code = dr["ID Folder"].ToString();
                            if (code.Equals("NO EXISTE EN BASE DE DATOS") || code.Equals(""))
                            {
                                code = archivoService.GenerateContainerCode(parent, "EEB" + parent.Code);
                            }
                            var name = dr["Nombre Carpeta"].ToString();

                            var repetidos = ContainerRepository.FindAll().Where(x => x.Code == code);
                            if(repetidos.Count()>1)
                            {
                                foreach (var repetido in repetidos)
                                {
                                    DeleteContainer(repetido);
                                }
                            }


                            var container = GetContainer(code);
                            if (container != null)
                            {
                                container.Description = dr["Observaciones"].ToString();
                                container.Name = name;
                                container.Title = new CultureString("es-ES", name);
                                container.SignaturaTopografica = ubicacion;
                                container.Parent = parent;
                                container.ParentContainer = parent;
                                container.Organizations = Organizacion;

                            }
                            else
                            {
                                container = new Container
                                                {
                                                    capacidadContenedores = 0,
                                                    Code = code,
                                                    EntityType = entityType,
                                                    DateCreated = DateTime.Now.ToUniversalTime(),
                                                    DateModified = DateTime.Now.ToUniversalTime(),
                                                    Description = dr["Observaciones"].ToString(),
                                                    Name = name,
                                                    Title = new CultureString("es-ES", name),
                                                    Organizations = Organizacion,
                                                    SignaturaTopografica = ubicacion,
                                                    Parent = parent,
                                                    ParentContainer = parent,
                                                    PorcetajeUso = 0

                                                };


                            }
                            container.SetFieldValue(fieldAlmacen, values[0]);
                            container.SetFieldValue(field1,
                                                    dr["Nombre de la serie o subseries"].ToString());

                            var anio = 0;
                            Int32.TryParse(dr["Año Inicial"].ToString(), out anio);
                            var mes = 0;
                            Int32.TryParse(dr["Mes Inicial"].ToString(), out mes);
                            var dia = 0;
                            Int32.TryParse(dr["Dia Inicial"].ToString(), out dia);

                            try
                            {
                                var dateInicio = new DateTime(anio, mes, dia);
                                container.SetFieldValue(field2, dateInicio.ToString());
                            }
                            catch (Exception)
                            {
                                string logs =
                                    "Fecha de inicio incorrecta por favor verifique cualquiera de estas columnas [Año-Inicio],[Mes-Inicio],[Dia-Inicio] de su sistema de información, este metadato se ha guardado sin información, registro número " +
                                    cont + " de la tabla " + table;
                                using (var file = new StreamWriter(pathLog, true))
                                {
                                    file.WriteLine("[" + DateTime.Now + "] " + logs);
                                }
                                log += "<li><b>Warning</b>: " + logs + "</li>";
                                container.SetFieldValue(field2, "");
                            }

                            Int32.TryParse(dr["Año Final"].ToString(), out anio);
                            Int32.TryParse(dr["Mes Final"].ToString(), out mes);
                            Int32.TryParse(dr["Dia Final"].ToString(), out dia);

                            try
                            {
                                var dateFinal = new DateTime(anio, mes, dia);
                                container.SetFieldValue(field3, dateFinal.ToString());

                            }
                            catch (Exception)
                            {
                                string logs =
                                     "Fecha de final incorrecta por favor verifique cualquiera de estas columnas [Año-Final],[Mes-Final],[Dia-Final] de su sistema de información, este metadato se ha guardado sin información, registro número " +
                                     cont + " de la tabla " + table;
                                using (var file = new StreamWriter(pathLog, true))
                                {
                                    file.WriteLine("[" + DateTime.Now + "] " + logs);
                                }

                                log += "<li><b>Warning</b>: " + logs + "</li>";
                                container.SetFieldValue(field3, "");
                            }


                            container.SetFieldValue(field4, dr["N Identidad"].ToString());
                            var tomo = dr["Tomo"].ToString();
                            container.SetFieldValue(field5, tomo);
                            if (!tomo.Equals(""))
                            {
                                container.Name = container.Name + " (" + tomo + ")";
                                container.Title = new CultureString("es-ES", container.Name);
                            }
                            container.SetFieldValue(field6, dr["Unidad de Conservacion"].ToString());
                            container.SetFieldValue(field7, dr["Fecha Ingreso al Sistema"].ToString());
                            container.SetFieldValue(field8, dr["Fecha de Ingreso a la Bodega"].ToString());
                            container.SetFieldValue(field9, dr["Transferido por"].ToString());
                            container.SetFieldValue(field10, dr["Medio de Soporte"].ToString());
                            container.SetFieldValue(field11, dr["Numero de folios"].ToString());
                            container.SetFieldValue(field12, dr["Frecuencia de Consulta"].ToString());
                            container.SetFieldValue(field13, cajaalterna);
                            container.SetFieldValue(fieldPrestamo, "false");
                            if (estado.Equals("Perm Out"))
                            {
                                container.SetFieldValue(fieldEliminado, "true");
                            }
                            else
                            {
                                container.SetFieldValue(fieldEliminado, "false");
                            }
                            container.SetFieldValue(field14, dr["Descripcion Estado"].ToString());
                            container.SetFieldValue(field15, dr["N Asignado"].ToString());
                            container.SetFieldValue(field16, dr["Nombre del Sustituto"].ToString());
                            container.SetFieldValue(field17, dr["Cedula Sustituto"].ToString());
                            contenedores.Add(container);
                        }
                    }
                    cont++;
                }
                // Insert code to process data.
            }

            catch (Exception ex)
            {
                using (var file = new StreamWriter(pathLog, true))
                {
                    file.WriteLine("[" + DateTime.Now + "] " + "Operación cancelada por lo siguiente" + ex + " en el registro " + cont);
                }

            }
            finally
            {
                dsDatos.Tables.Clear();
                dsDatos.Dispose();
                SaveContainer(contenedores);
            }
            log += "</ul>";
            return log;
        }

        public void SaveContainer(List<Container> contenedores)
        {
            foreach (var contenedore in contenedores)
            {
                contenedore.DateModified = DateTime.Now;
                SaveCarga(contenedore);
            }
        }

        public Container SaveCarga(Container container)
        {
            return ContainerRepository.SaveOrUpdateContent(container, false);
        }

        public Folder GetFolder(Container container)
        {
            var code = container.Code.StartsWith("F.")
                           ? container.Code.Substring(2)
                           : container.Code.StartsWith("SF.") ? container.Code.Substring(3) : null;
            if (code != null)
            {
                return DocumentService.GetFolder(code);
            }
            return null;
        }

        public void LimpiarContenedoresConOrganizacion(Organization organization)
        {

            var num = ContainerRepository.FindAll().Where(x => x.Organizations == organization).Count();
            if (num > 0)
            {
                var session = (new BurrowFramework().GetSession(typeof (Container)));
                var querystring = string.Format("Update Containers set OrganizationId = '{0}' where OrganizationId = '{1}'", UserService.GetOrganization(Organization.RootCode).Id, organization.Id);
                IQuery iQuery = session.CreateSQLQuery(querystring);
                iQuery.ExecuteUpdate();
            }
        }

        public IList<Container> FindAllContainers(Organization organization)
        {
            return ContainerRepository.FindAll().Where(x => x.Organizations == organization).ToList();
        }

        public IList<EstructuraInforme> CargarItemsInforme()
        {
            var list = new List<EstructuraInforme>();

            list.Add(new EstructuraInforme
                         {
                             Container = GetContainer(Container.RootCode),
                             NDocs = 1,
                             NCajas = 2,
                             NFolders = 2,
                             NFolios = 2,
                             Padre = GetContainer(Container.RootCode)
                         });
            return list;
        }

        public void CargarInforme(Container containerPadre, IList<Container> containersHijos, IList<EstructuraInforme> estructura, ref EstructuraInforme estructuraPadre, DateTime fechaInicial, DateTime fechaFinal, int nivel)
        {
            int numCajas = 0, numFolders = 0, numDocs = 0, cantFolios = 0;
            var session = (new BurrowFramework().GetSession(typeof(Container)));
            IEnumerable<Document> documents;
            foreach (var container in containersHijos)
            {
                numCajas = 0; numFolders = 0; numDocs = 0; cantFolios = 0;

                var hijos = container.Children;
                if (hijos != null && hijos.Count > 0)
                {
                    numCajas = hijos.Where(x => x.EntityType.Code == "05" && x.DateCreated >= fechaInicial && x.DateCreated <= fechaFinal).Count();
                    numFolders = hijos.Where(x => x.EntityType.Code == "06" && x.DateCreated >= fechaInicial && x.DateCreated <= fechaFinal).Count();
                }
                var tipoContenedor = (ContainerType)container.EntityType;
                if (tipoContenedor.AllowsDocuments)
                {
                    documents = container.Documents.Where(x => x.DateCreated >= fechaInicial && x.DateCreated <= fechaFinal);
                    numDocs = documents.Count();
                    cantFolios = documents.Sum(x => Int32.Parse(x.GetFieldValue("Sop.Defecto.NumFolios").Value));
                }

                var estructuraContenedor = new EstructuraInforme
                        {
                            Container = container,
                            NDocs = numDocs,
                            NCajas = numCajas,
                            NFolders = numFolders,
                            NFolios = cantFolios,
                            Padre = containerPadre,
                            Nivel = nivel
                        };
                estructura.Add(estructuraContenedor);
                if (hijos != null && hijos.Count > 0) CargarInforme(container, hijos, estructura, ref estructuraContenedor, fechaInicial, fechaFinal, nivel + 1);

                estructuraPadre.NCajas = estructuraPadre.NCajas + estructuraContenedor.NCajas;
                estructuraPadre.NDocs = estructuraPadre.NDocs + estructuraContenedor.NDocs;
                estructuraPadre.NFolders = estructuraPadre.NFolders + estructuraContenedor.NFolders;
                estructuraPadre.NFolios = estructuraPadre.NFolios + estructuraContenedor.NFolios;
            }
            session.Close();
        }

        public void CargarInfoDeInforme(Container container)
        {
            var session = (new BurrowFramework().GetSession(typeof(Container)));
            var querystring =
                string.Format(
                    "select parentid, sum(ncajas) as numCajas, sum(ndocs) as numDocs, sum(nfolios) as numfolios, sum(nfolders) as numfolders " +
                    "from containers inner join staticcontents on containerid = id where containerid = '{0}' group by parentid",
                    container.Id);
            IQuery query = session.CreateSQLQuery(querystring);
            var result = query.List<String>()[0];
            container.NCajas = result[0];
            container.NDocs = result[1];
            container.NFolios = result[2];
            container.NFolders = result[3];
            SaveContainer(container, false);
            session.Close();
        }

        public void CargarInformePorTipo(int index, int cantidad)
        {

            var tiposDeContenedor = ContainerTypeRepository.FindAll().OrderByDescending(x => x.Code).ToList();
            var session = (new BurrowFramework().GetSession(typeof(Container)));
            int numDocs = 0;
            int numFolios = 0;
            int numCajas = 0;
            int numFolders = 0;

            foreach (var tipo in tiposDeContenedor)
            {
                ContainerType tipo1 = tipo;
                var containers = ContainerRepository.FindAll().Where(x => x.EntityType == tipo1).ToArray();
               
                for (int i = index; i < index + cantidad; i++ )
                {
                    var container = containers[i];
                    var querystring = string.Format(
                        "select parentid, sum(ncajas) as numCajas, sum(ndocs) as numDocs, sum(nfolios) as numfolios, sum(nfolders) as numfolders " +
                        "from containers inner join staticcontents on containerid = id where parentid = '{0}' group by parentid",
                        container.Id);
                    IQuery query = session.CreateSQLQuery(querystring);
                    var result = query.List<String>()[0];
                    numCajas = result[0];
                    numDocs = result[1];
                    numFolios = result[2];
                    numFolders = result[3];

                    var hijos = container.Children;
                    if (hijos != null && hijos.Count > 0)
                    {
                        numCajas += hijos.Where(x => x.EntityType.Code == "05").Count();
                        numFolders += hijos.Where(x => x.EntityType.Code == "06").Count();
                    }

                    if (tipo.AllowsDocuments)
                    {
                        var documents = container.Documents;
                        numDocs += documents.Count();
                        numFolios += documents.Sum(x => Int32.Parse(x.GetFieldValue("Sop.Defecto.NumFolios").Value));
                    }

                    container.NCajas = numCajas;
                    container.NDocs = numDocs;
                    container.NFolios = numFolios;
                    container.NFolders = numFolders;
                    SaveContainer(container, false);
                }
            }
        }

        public bool CargarInformePorCantidad(int index, int cantidad)
        {
            
            var session = (new BurrowFramework().GetSession(typeof(Container)));
            int numDocs = 0;
            int numFolios = 0;
            int numCajas = 0;
            int numFolders = 0;

            var querystring = string.Format("select containerid from containersTemp where [Id]  BETWEEN " + index + " and " + (index + cantidad-1));
            IQuery query = session.CreateSQLQuery(querystring);
            var result = query.List<Guid>();

            var containers = ContainerRepository.FindAllQueryOver().AndRestrictionOn(x => x.Id).IsIn(result.ToArray()).List();
            
           
            foreach (var container in containers)
            {
                    
                     querystring = string.Format(
                        "select parentid, sum(ncajas) as numCajas, sum(ndocs) as numDocs, sum(nfolios) as numfolios, sum(nfolders) as numfolders " +
                        "from containers inner join staticcontents on containerid = id where parentid = '{0}' group by parentid",
                        container.Id);
                    query = session.CreateSQLQuery(querystring);
                    var result2 = query.List();
                    if (result2.Count > 0)
                    {
                        var valores =(Object[] ) result2[0];
                        numCajas = (int) valores[1];
                        numDocs = (int)valores[2];
                        numFolios = (int)valores[3];
                        numFolders = (int)valores[4];
                    }
                    else
                    {
                        numCajas = 0;
                        numDocs = 0;
                        numFolios = 0;
                        numFolders = 0; 
                    }

                    var hijos = container.Children;
                    if (hijos != null && hijos.Count > 0)
                    {
                        numCajas += hijos.Where(x => x.EntityType.Code == "05").Count();
                        numFolders += hijos.Where(x => x.EntityType.Code == "06").Count();
                    }

                    if (((ContainerType)container.EntityType).AllowsDocuments)
                    {
                        var documents = container.Documents;
                        numDocs += documents.Count();
                        numFolios += documents.Sum(x => Int32.Parse(x.GetFieldValue("Sop.Defecto.NumFolios").Value));
                    }

                    container.NCajas = numCajas;
                    container.NDocs = numDocs;
                    container.NFolios = numFolios;
                    container.NFolders = numFolders;
                    SaveContainer(container, false);
            }
            return containers.Last().Code.Equals("RootContainer");
        }

        public void SumarJerarquia(Container container, int numDocs, int numFolios, int numCajas, int numFolders)
        {
            //is not done
        }

        public void RestarJerarquia(Container container, int numDocs, int numFolios, int numCajas, int numFolders)
        {
            //is not done
        }

        public List<Container> GetJerarquia(Container container, List<Container> jerarquia)
        {
            //CORREGIRLO
            jerarquia.Add(container);
            if(container.Parent != null)
            {
                jerarquia = GetJerarquia(container.Parent, jerarquia);
            }
            return jerarquia;
        } 

        public string ListadoTipos()
        {
            var items = DocumentService.FindAllDocuments().Where(x => x.Code.Contains("EEB-123"));
            var serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();
            var serializer = serializerProvider.GetSerializer<Document>();
            return serializer.SerializeList(items);
        }
    }
}






