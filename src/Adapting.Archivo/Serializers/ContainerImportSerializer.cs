using System.Linq;
using Adapting.Common.Serializers;
using Adapting.Core.Membership;

namespace Adapting.Archivo.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Threading;
    using System.Xml;
    using System.Xml.Serialization;
    using Adapting.Common.Interfaces;
    using Common.Attributes;
    using Common.Culture;
    using Core.Contents;
    using Core.Metadata;
    using Core.Portal;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    [Importable(typeof(Container))]
    public class ContainerImportSerializer : HubImportSerializer, IImportSerializer
    {
        private IArchivoService archivoService;
        private IArchivoService ArchivoService
        {
            get
            {
                return this.archivoService
                       ?? (this.archivoService = ServiceLocator.Current.GetInstance<IArchivoService>());
            }
        }

        private IUserService userService;
        private IUserService UserService
        {
            get
            {
                return this.userService
                       ?? (this.userService = ServiceLocator.Current.GetInstance<IUserService>());
            }
        }

        private ICustomFieldService customFieldService;
        private ICustomFieldService CustomFieldService
        {
            get
            {
                return this.customFieldService
                       ?? (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }


        private ICustomFieldService _FieldService;
        private ICustomFieldService FieldService
        {
            get { return _FieldService ?? (_FieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); }
        }

        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private bool final;
        private string _htmlMessage = "";
        private int importCount = 0;
        private int importTotal = 1;


        private IList<string> WarningMessages { get; set; }
        private IList<string> Summary { get; set; }
        private IList<string> ImportMessages { get; set; }
        /// <summary>
        /// Indica si el contenedor actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }
        /// <summary>
        /// Indica si se trata de una prueba de importación. No modificará nada de la BD.
        /// </summary>
        private bool IsTest { get; set; }
        /// <summary>
        /// Contiene el identificador de la importación. Utilizado desde importadores externos
        /// </summary>        
        private string ImportCode { get; set; }
        /// <summary>
        /// Cache para los contenedores, de modo que si hay varios contenedors a importar a la misma contenedor solo hacemos 1 consulta a bd
        /// Key = Código de contenedor, Value = Carpeta
        /// </summary>
        private IDictionary<string, Container> ContainersCache { get; set; }

        public ContainerImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            IsTest = true;

            _init = init;

            _fin = init + batchSize - 1;

            _batchSize = batchSize;

            return ImportContainers(stream, overwrite);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            IsTest = false;
            ImportCode = importCode;

            _init = init;

            _fin = init + batchSize - 1;

            _batchSize = batchSize;

            return ImportContainers(stream, overwrite);
        }
        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode)
        {
            IsTest = false;
            ImportCode = importCode;

            return ImportContainers(stream, overwrite);
        }

        /// <summary>
        /// Ejecuta la lógica de la importación de contenedores
        /// </summary>
        /// <returns>
        /// Resultado de la importación
        /// </returns>
        private ImportResult ImportContainers(Stream stream, bool overwrite)
        {
            if (this.ContainersCache != null)
            {
                this.ContainersCache.Clear();
            }

            importCount = 0;
            _htmlMessage = "";
            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlContainersSerializer));
            var reader = XmlReader.Create(stream);

            XmlContainersSerializer ContainersSerialized = null;
            try
            {
               ContainersSerialized = serializer.Deserialize(reader) as XmlContainersSerializer;
            }
            catch (FormatException ex)
            {
                WarningMessages.Add(string.Format("Error en el formato de los datos: {0}", ex.Message));
            }
            catch (XmlException ex)
            {
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message));
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;
                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage));
            }
            finally
            {
                reader.Close();
            }

            int containersCount = 0;

            if (ContainersSerialized != null)
            {
                importTotal = ContainersSerialized.Containers.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                
                foreach (var containerSerialized in ContainersSerialized.Containers)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count; 
                    IsValid = true;
                    var padreActual = new Container();
                    if (string.IsNullOrEmpty(containerSerialized.Code))
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("Es obligatorio indicar el código."));
                        continue;
                    }
                    var container = GetContainer(containerSerialized.Code);
                    bool isNew = container == null;

                    if (!isNew)
                    {
                        bool validation = false;
                        if (((ContainerType)container.EntityType).Name.SingleString.ToLower() == "caja")
                        {
                            MasterList ListMaster = FieldService.GetMasterList("CodeTiposdeCaja");
                            if (ListMaster == null)
                            {
                                WarningMessages.Add(string.Format("No existe lista maestra para asignar medidas a las cajas.", containerSerialized.Code));
                                IsValid = false;
                            }
                            foreach (var itemList in ListMaster.ListElements)
                            {
                                if (itemList.Code == containerSerialized.TypeBox)
                                {
                                    validation = true;
                                }
                            }
                            if (string.IsNullOrEmpty(containerSerialized.TypeBox))
                            {
                                WarningMessages.Add(string.Format("Indique el tipo de caja que desea crear en abox.", containerSerialized.Code));
                                IsValid = false;
                            }
                            else
                            {
                                if (validation)
                                {
                                    var newbox = double.Parse(containerSerialized.TypeBox, CultureInfo.InvariantCulture) / 100;
                                    if ((container.Parent.OcupationML - container.CapacityML) + newbox > container.Parent.CapacityML)
                                    {
                                        WarningMessages.Add(string.Format("La capacidad del contenedor supera la del padre"));
                                        IsValid = false;
                                    }
                                    if (IsValid)
                                    {
                                        container.Parent.OcupationML = (container.Parent.OcupationML - container.CapacityML) + newbox;
                                        container.Parent.AvailableML = (container.Parent.CapacityML - container.Parent.OcupationML);
                                        container.CapacityML = newbox;
                                        container.AvailableML = container.CapacityML - container.OcupationML;
                                    }
                                }
                                else
                                {
                                    WarningMessages.Add(string.Format("Codigo de lista maestra invalido.", containerSerialized.Code));
                                    IsValid = false;
                                }
                            }
                        }
                        else if (((ContainerType)container.EntityType).LinearMeters)
                        {
                            if (((ContainerType)container.Parent.EntityType).LinearMeters)
                            {
                                if (string.IsNullOrEmpty(containerSerialized.Capacity))
                                {
                                    containerSerialized.Capacity = ((ContainerType)container.EntityType).CapacityContainer.ToString();
                                }

                                if ((container.Parent.OcupationML - container.CapacityML) + double.Parse(containerSerialized.Capacity, CultureInfo.InvariantCulture) > container.CapacityML)
                                {
                                    WarningMessages.Add(string.Format("la nueva capacidad no puede ser menor a la disponibilidad"));
                                    IsValid = false;
                                }
                                if (IsValid)
                                {
                                    container.Parent.OcupationML = (container.Parent.OcupationML - container.CapacityML) + double.Parse(containerSerialized.Capacity, CultureInfo.InvariantCulture);
                                    container.Parent.AvailableML = (container.Parent.CapacityML - container.Parent.OcupationML);
                                    container.CapacityML = double.Parse(containerSerialized.Capacity, CultureInfo.InvariantCulture);
                                    container.AvailableML = container.CapacityML - container.OcupationML;
                                }
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(containerSerialized.Capacity))
                                {
                                    containerSerialized.Capacity = ((ContainerType)container.EntityType).CapacityContainer.ToString();
                                }

                                if (double.Parse(containerSerialized.Capacity, CultureInfo.InvariantCulture) < container.AvailableML)   /*((container.Parent.OcupationML - container.CapacityML) + double.Parse(containerSerialized.Capacity, CultureInfo.InvariantCulture) > container.CapacityML)*/
                                {
                                    WarningMessages.Add(string.Format("la nueva capacidad no puede ser menor a la disponibilidad"));
                                    IsValid = false;
                                }
                                if (IsValid)
                                {
                                    container.Parent.OcupationML = (container.Parent.OcupationML - container.CapacityML) + double.Parse(containerSerialized.Capacity, CultureInfo.InvariantCulture);
                                    container.Parent.AvailableML = (container.Parent.CapacityML - container.Parent.OcupationML);
                                    container.CapacityML = double.Parse(containerSerialized.Capacity, CultureInfo.InvariantCulture);
                                    container.AvailableML = container.CapacityML - container.OcupationML;
                                }
                            }
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(containerSerialized.Capacity))
                            {
                                container.CapacityElem = ((ContainerType)container.EntityType).CapacityContainer;
                            }
                            if (IsValid)
                            {
                                if (string.IsNullOrEmpty(containerSerialized.Capacity))
                                {
                                    container.CapacityElem = container.CapacityElem;
                                }
                                else
                                {
                                    container.CapacityElem = int.Parse(containerSerialized.Capacity);
                                }
                                container.AvailableElem = container.CapacityElem - container.OcupationElem;
                            }
                        }
                    }

                    bool rebuildPermissions = false;
                    if (isNew)
                    {
                        // La contenedor no existe, se trata de un alta
                        container = GetNewContainerValidated(containerSerialized);
                        if (((ContainerType)container.EntityType).Name.SingleString.ToLower() == "caja")
                        {
                            if (string.IsNullOrEmpty(containerSerialized.TypeBox))
                            {
                                WarningMessages.Add(string.Format("Indique el tipo de caja que desea crear en abox.", containerSerialized.Code));
                                IsValid = false;
                               
                            }
                            else
                            {
                                double OcupationBrother = 0;
                                var BrotherContainer = container.Parent.Children;
                                if (((ContainerType)container.Parent.EntityType).LinearMeters)
                                {
                                    foreach (var Brother in BrotherContainer)
                                    {
                                        OcupationBrother += Brother.CapacityML;
                                    }
                                    OcupationBrother += double.Parse(containerSerialized.TypeBox, CultureInfo.InvariantCulture) / 100;
                                    if (OcupationBrother > container.Parent.CapacityML)
                                    {
                                        WarningMessages.Add(string.Format("Indique el tipo de caja que desea crear en abox {0}", containerSerialized.Code));
                                        IsValid = false;
                                    }
                                    if (IsValid)
                                    {
                                        container.Parent.OcupationML = OcupationBrother;
                                        container.Parent.AvailableML = container.Parent.CapacityML - container.Parent.OcupationML;
                                        container.CapacityML = double.Parse(containerSerialized.TypeBox, CultureInfo.InvariantCulture) / 100;
                                        container.Parent.RegistrationDate = DateTime.Now.ToString();
                                        container.AvailableML = container.CapacityML - container.OcupationML;
                                    }
                                }
                                else
                                {
                                    if (container.Parent.OcupationElem + 1 > container.Parent.CapacityElem)
                                    {
                                        
                                        WarningMessages.Add(string.Format("La capacidad del contenedor supera la del padre {0}", containerSerialized.Code));
                                        IsValid = false;
                                    }
                                    if (IsValid)
                                    {
                                        container.Parent.OcupationElem += 1;
                                        container.Parent.AvailableElem = container.Parent.CapacityElem - container.Parent.OcupationElem;
                                        container.Parent.RegistrationDate = DateTime.Now.ToString();
                                        container.CapacityML = double.Parse(containerSerialized.TypeBox, CultureInfo.InvariantCulture) / 100;
                                        container.AvailableML = container.CapacityML - container.OcupationML;
                                    }
                                }
                            }
                        }
                        else if (((ContainerType)container.EntityType).LinearMeters)
                        {
                            if (string.IsNullOrEmpty(containerSerialized.Capacity))
                            {
                                containerSerialized.Capacity = ((ContainerType)container.EntityType).CapacityContainer.ToString();
                            }
                            var BrotherContainer = container.Parent.Children;
                            container.CapacityML = double.Parse(containerSerialized.Capacity, CultureInfo.InvariantCulture);
                            if (((ContainerType)container.Parent.EntityType).LinearMeters)
                            {
                                double OcupationBrother = 0;
                                foreach (var Brother in BrotherContainer)
                                {
                                    OcupationBrother += Brother.CapacityML;
                                }
                                
                                OcupationBrother += container.CapacityML;
                                if (OcupationBrother > container.Parent.CapacityML)
                                {
                                    WarningMessages.Add(string.Format("La capacidad del contenedor supera la del padre {0}", containerSerialized.Code));
                                    IsValid = false;
                                }
                                else
                                {
                                    if (IsValid)
                                    {
                                        container.Parent.OcupationML = OcupationBrother;
                                        container.Parent.AvailableML = container.Parent.CapacityML - container.Parent.OcupationML;
                                        container.Parent.RegistrationDate = DateTime.Now.ToString();
                                        container.OcupationML = 0;
                                        container.AvailableML = container.CapacityML - container.OcupationML;
                                    }
                                }
                            }
                            else
                            {

                                if (BrotherContainer.Count + 1 > container.Parent.CapacityElem)
                                {
                                    WarningMessages.Add(string.Format("La capacidad del contenedor supera la del padre {0}", containerSerialized.Code));
                                    IsValid = false;
                                }
                                else
                                {
                                    if (IsValid)
                                    {
                                        container.OcupationML = 0;
                                        container.AvailableML = container.CapacityML - container.OcupationML;
                                        container.Parent.OcupationElem = BrotherContainer.Count + 1;
                                        container.Parent.AvailableElem = container.Parent.CapacityElem - container.Parent.OcupationElem;
                                        container.Parent.RegistrationDate = DateTime.Now.ToString();
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (container.Parent.EntityType.Name.SingleString.ToLower().Contains("raíz"))//TypeContainer.ToLower().Contains("bodega"))
                            {
                                if (string.IsNullOrEmpty(containerSerialized.Capacity))
                                {
                                    containerSerialized.Capacity = ((ContainerType)container.EntityType).CapacityContainer.ToString();
                                }
                                container.CapacityElem = int.Parse(containerSerialized.Capacity);
                                container.OcupationElem = 0;
                                container.AvailableElem = container.CapacityElem - container.OcupationElem;
                                container.Parent.RegistrationDate = DateTime.Now.ToString();
                            }
                            else
                            {
                                var BrotherContainer = container.Parent.Children.Count + 1;
                                if (string.IsNullOrEmpty(containerSerialized.Capacity))
                                {
                                    containerSerialized.Capacity = ((ContainerType)container.EntityType).CapacityContainer.ToString();
                                }
                                container.CapacityElem = int.Parse(containerSerialized.Capacity);
                                if (BrotherContainer > container.Parent.CapacityElem)
                                {
                                    WarningMessages.Add(string.Format("La capacidad del contenedor supera la del padre {0}", containerSerialized.Code));
                                    IsValid = false;
                                }
                                else
                                {
                                    if (IsValid)
                                    {
                                        container.OcupationElem = 0;
                                        container.AvailableElem = container.CapacityElem - container.OcupationElem;
                                        container.Parent.OcupationElem = BrotherContainer;
                                        container.Parent.AvailableElem = container.Parent.CapacityElem - container.Parent.OcupationElem;
                                        container.Parent.RegistrationDate = DateTime.Now.ToString();
                                    }
                                }
                            }
                        }

                        rebuildPermissions = true;
                    }
                    else
                    {
                        // La contenedor ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            padreActual = container.Parent;
                            // Actualización de el contenedor
                            rebuildPermissions = GetUpdatedContainerValidated(containerSerialized, container);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un contenedor con código {0} en abox.", containerSerialized.Code));
                        }
                    }

                    // Validamos y actualizamos Metadatos
                    if (IsValid && (isNew || overwrite))
                    {
                        // Metadatos
                        if (!IsTest)
                        {
                            var resultMetadata = CustomFieldService.SetSerializedMetadata(containerSerialized.Metadata, container, container.EntityType.Code, IsTest);
                            if (!resultMetadata.IsValid)
                            {
                                IsValid = false;
                            }

                            foreach (var message in resultMetadata.WarningMessages)
                            {
                                WarningMessages.Add(message);
                            }
                        }
                    }

                    //Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !container.Code.Equals(containerSerialized.NewCode) && !string.IsNullOrEmpty(containerSerialized.NewCode))
                    {
                        var contanierWithCode = ArchivoService.GetContainer(containerSerialized.NewCode);
                        if (contanierWithCode == null)
                        {
                            container.Code = containerSerialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe un contenedor con código {1}.", container.Code, containerSerialized.NewCode));
                            IsValid = false;
                        }
                    }

                    // Finalmente actualizamos el contenedor en BD
                    if (IsValid)
                    {
                        containersCount++;
                        if(!IsTest)
                        {
                            ArchivoService.SaveContainer(container, false);
                        }
                    }
                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Contenedor " + container.Code + ". " + WarningMessages.LastOrDefault());
                    }
                }
                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;
                this.SetMessage("Error = " + WarningMessages.LastOrDefault());
            }

            timer.Stop();
            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);
            this.SetMessage("Tiempo total: (" + totalTime + ")", true);
            if (importTotal == _init)
            {
                if (!IsTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} un total de {1} contenedores ({2}).", overwrite ? "importado/actualizado" : "importado", containersCount, totalTime));
                    ImportMessages.Add(string.Format("Se han {0} un total de {1} contenedores ({2}).", overwrite ? "importado/actualizado" : "importado", containersCount, totalTime));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} contenedores", overwrite ? "importado/actualizado" : "importado", containersCount, totalTime));
                    ImportMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} contenedores", overwrite ? "importado/actualizado" : "importado", containersCount, totalTime));
                }
            }
           
            var result = new ImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                IsValid = true,
                final = final,
                ImportMessages = ImportMessages
            };
            if (WarningMessages.Count == 1)
            {
                result.IsSuccess = true;
            }
            return result;
        }

       private Container GetNewContainerValidated(XmlContainerSerializer containerSerialized)
        {
            var container = containerSerialized.GetContainer();
            container.EntityType = ArchivoService.GetContainerType(containerSerialized.ContainerType);

            if (container.EntityType == null)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No existe el tipo de contenedor {0}.", containerSerialized.ContainerType));
            }
            else
            {
                if (container.EntityType.IsLocked)
                {
                    IsValid = false;
                    WarningMessages.Add( string.Format("No se puede dar de alta contenedores en el tipo bloqueado {0}.", container.EntityType.Name));
                }
                else
                {
                    if(((ContainerType)container.EntityType).AllowsDocuments && string.IsNullOrEmpty(containerSerialized.Organization))
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("Es obligatorio indicar la organización para tipos que permiten papel."));
                    }
                }
            }
            if (string.IsNullOrEmpty(containerSerialized.SignaturaTopografica))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar la signatura topográfica."));
            }
            if (string.IsNullOrEmpty(containerSerialized.ParentContainer))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el padre."));
            }

            CommonOperations(containerSerialized, container);
            // Parent
            ValidateAndSetParent(containerSerialized, container);
            // Si el tipo y el contenedor son válidos, obtenemos el código
            if (IsValid)
            {
                var content = ArchivoService.GetContainer(containerSerialized.Code);
                if (content != null
                    || string.IsNullOrEmpty(containerSerialized.Code))
                {
                        container.Code = archivoService.GenerateContainerCode(container.Parent, "");
                }
            }
            return container;
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlContainerSerializer containerSerialized, Container container)
        {
            // Título
            if (string.IsNullOrEmpty(containerSerialized.Name))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el nombre de el contenedor."));
            }
            else
            {
                if (!IsTest)
                {
                    if (container.Title == null)
                    {
                        container.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, containerSerialized.Name);
                    }
                    else
                    {
                        container.Title.AddValue(Thread.CurrentThread.CurrentUICulture.Name, containerSerialized.Name);
                    }
                }
            }

            if (!IsTest)
            {
                // Descripción
                container.Description = containerSerialized.Description;
                container.SignaturaTopografica = containerSerialized.SignaturaTopografica;
                container.Organizations = UserService.GetOrganization(containerSerialized.Organization);
                container.capacidadContenedores = Int32.TryParse(containerSerialized.CapacidadContenedores, out int capConte) ? capConte:0;
                container.PorcetajeUso = Double.TryParse(containerSerialized.PorcetajeUso, out double porcUso) ? porcUso : 0;
                container.DateModified = DateTime.Now.ToUniversalTime();

                if (container.MetaTitle == null)
                {
                    container.MetaTitle = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, containerSerialized.MetaTitle);
                }
                else
                {
                    container.MetaTitle.AddValue(Thread.CurrentThread.CurrentUICulture.Name, containerSerialized.MetaTitle);
                }

                if (container.MetaDescription == null)
                {
                    container.MetaDescription = new CultureString( Thread.CurrentThread.CurrentUICulture.Name, containerSerialized.MetaDescription);
                }
                else
                {
                    container.MetaDescription.AddValue(Thread.CurrentThread.CurrentUICulture.Name, containerSerialized.MetaDescription);
                }

                if (container.MetaKeyWords == null)
                {
                    container.MetaKeyWords = new List<MetaTagListElement>();
                }
                else
                {
                    // TODO :: actualizar las metakeywords actuales
                }
            }
            // Keywords
            SetContainerKeywords(containerSerialized, container);
        }

        /// <summary>
        /// Busca el contenedor en la caché, si no está la busca en BD
        /// </summary>
        private Container GetContainer(string code)
        {
            if (ContainersCache == null)
            {
                ContainersCache = new Dictionary<string, Container>();
            }

            if (ContainersCache.ContainsKey(code))
            {
                return ContainersCache[code];
            }

            var container = ArchivoService.GetContainer(code);
            if (container != null)
            {
                ContainersCache.Add(code, container);
            }
            return container;
        }

        /// <summary>
        /// Obtiene toda la información del contenedor actualizada, ya validada
        /// </summary>
        /// <returns>True si es una contenedor valida</returns>
        private bool GetUpdatedContainerValidated(XmlContainerSerializer containerSerialized, Container container)
        {
            // ContainerType
            if (container.EntityType != null && container.EntityType.Code != containerSerialized.ContainerType)
            {
                var newContainerType = ArchivoService.GetContainerType(containerSerialized.ContainerType);
                if (newContainerType == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe el tipo de contenedor {0}.", containerSerialized.ContainerType));
                }
                else
                {
                    // Solo permitimos editar a tipos de contenedor hijos
                    if (newContainerType.IsEqualsOrIsChildType((container.EntityType)))
                    {
                        if (!IsTest)
                        {
                            container.EntityType = newContainerType;
                        }
                    }
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format(
                                "Solo se puede editar el tipo de contenedor a tipos de contenedor hijos (contenedor {0})",
                                containerSerialized.Code));
                    }
                }
            }
            CommonOperations(containerSerialized, container);
            return ValidateAndSetParent(containerSerialized, container);
        }

        /// <summary>
        /// Establece las palabras clave si existen en el sistema
        /// </summary>
        private void SetContainerKeywords(XmlContainerSerializer containerSerialized, Container container)
        {
            
            
        }

        /// <summary>
        /// Valida que exista el contenedor padre, o en su defecto asigna el contenedor padre que corresponda
        /// Si se ha cambiado el contenedor padre, se indica que se ha de reconstruir la caché
        /// </summary>
        /// <returns>
        /// The validate and set parent.
        /// </returns>
        private bool ValidateAndSetParent(XmlContainerSerializer containerSerialized, Container container)
        {
            var rebuildPermissions = false;
            Container newParentContainer = null;
            if (containerSerialized.Code == Container.RootCode)
            {
                if (!string.IsNullOrEmpty(containerSerialized.ParentContainer))
                {
                    IsValid = false;
                    WarningMessages.Add("El padre del RootContainer no puede ser modificado.");
                }
                else
                {
                    rebuildPermissions = true;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(containerSerialized.ParentContainer))
                {
                    newParentContainer = this.GetContainer(Container.RootCode);
                }
                else
                {
                    newParentContainer = this.GetContainer(containerSerialized.ParentContainer);
                    if (newParentContainer != container.Parent)
                    {
                        rebuildPermissions = true;
                    }

                    if (newParentContainer == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe ningún contenedor con código {0}.", containerSerialized.ParentContainer));
                    }
                    else
                    {
                        if (newParentContainer.Code == containerSerialized.Code)
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("El código del contenedor no puede ser igual al código del padre.  Código del contenedor: {0} - Código del padre: {1}.",container.Code, containerSerialized.ParentContainer));
                        }
                        else
                        {
                            //Comprobar si el contenedor actual tiene algun hijo igual al nuevo padre
                            var ChildIsEqualToParent = false;
                            HasChildEqualToParent(container, newParentContainer.Code, ref ChildIsEqualToParent);
                            if (ChildIsEqualToParent)
                            {
                                IsValid = false;
                                WarningMessages.Add(string.Format("El código del padre no puede ser igual al de los hijos del contenedor actual. Código del contenedor: {0} - Código del padre: {1}.", container.Code, containerSerialized.ParentContainer));
                            }
                        }
                    }
                }

                if (container.Parent != null && container.Parent.IsClosed)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No se puede dar de alta contenedores en el contenedor cerrada {0}.",container.Parent.Name));
                }

                if (IsValid && !IsTest)
                {
                    container.Parent = newParentContainer;
                    container.ParentContainer = newParentContainer;
                }
            }
            return rebuildPermissions;
        }

        private void HasChildEqualToParent(Container container, string parentCode, ref bool isChildEqualToParent)
        {
            foreach (var child in container.Children)
            {
                if (isChildEqualToParent)
                {
                    return;
                }

                if (child.Code == parentCode)
                {
                    isChildEqualToParent = true;
                    return;
                }

                if (child.Children.Any())
                {
                    HasChildEqualToParent(child, parentCode, ref isChildEqualToParent);
                }
            }
        }

        private string GetTotalTime(long miliseconds)
        {
            return new Document.Serializers.DocumentImportSerializer().GetTotalTime(miliseconds);
        }

        private void SetMessage(string message, bool total = false)
        {
            SendMessageWithMoreInfo(message, _batchSize, _init, importTotal, importCount, IsTest, total ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement);
        }


        private void SendMessageWithMoreInfo(string message, int batchSize, int initialElement, int elementsSize, int elementIndex, bool isTest, SerializerFormatMessage formatMessage)
        {
            var batchNumber = 0;
            // Se valida si se le esta entregando lotes para validar si el mensaje es uno a uno o por lotes entregados Ticket #27961.
            if (batchSize == 1)
            {
                batchNumber = (batchSize != 0) ? (initialElement / batchSize) : 0;
            }
            else
            {
                batchNumber = (batchSize != 0) ? ((initialElement == batchSize) ? (initialElement / batchSize) : (initialElement / batchSize) + 1) : 0;
            }
            var htmlMessage = string.Empty;
            var date = DateTime.Now.ToLocalTime();

            switch (formatMessage)
            {
                case SerializerFormatMessage.MessageByElement:
                    htmlMessage = string.Format("{0:s} - ({1}/{2}) {3}", date, elementIndex, elementsSize, message);
                    break;
                case SerializerFormatMessage.MessageByBatch:
                    htmlMessage = string.Format("{0:s} - Lote #{1}: {2}", date, batchNumber, message);
                    break;
            }
            htmlMessage = "<p>" + htmlMessage + "</p>";
            ImportMessages.Add(htmlMessage);
        }

        public AdvancedImportResult ValidateDeserializationAdvancedImport(Stream stream, bool overwrite, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }

        public AdvancedImportResult AdvancedImportDeserialize(Stream stream, bool overwrite, string importCode, int init, int range, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }
    }
}