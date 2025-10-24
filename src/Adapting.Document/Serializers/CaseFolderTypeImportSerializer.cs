using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Adapting.Common.Culture;
using Adapting.Core.Contents;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Serializers
{
    using Adapting.Common.Interfaces;
    using Adapting.Common.Logging;
    using Adapting.Common.Serializers;
    using Adapting.Common.Util;
    using Common.Attributes;
    using Common.Interfaces;
    using Domain;
    using System.Text.RegularExpressions;

    [Importable(typeof(CaseFolderType))]
    class CaseFolderTypeImportSerializer : HubImportSerializer, IImportSerializer
    {

        //Variables para importador masivo
        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private int importCount = 0;
        private int importTotal = 1;
        private bool final;

        private readonly ILogger logger;

        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get
            {
                return this.documentService
                       ?? (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private IWorkflowService workflowService;

        private IWorkflowService WorkflowService
        {
            get
            {
                return this.workflowService ??
                       (this.workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>());
            }
        }

        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                return this.customFieldService ??
                       (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        private IContentService contentService;

        private IContentService ContentService
        {
            get
            {
                return this.contentService
                       ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        public IRepositoryService repositoryService { get; set; }
        private IRepositoryService RepositoryService
        {
            get
            {
                return this.repositoryService
                       ?? (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());
            }
        }
        private ITrdVersionService _trdVersionService;
        private ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }
        /// <summary>
        /// Indica si se trata de una prueba de importación. No modificará nada de la BD.
        /// </summary>
        private bool IsTest { get; set; }

        private IList<string> WarningMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Indica si el documento actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Contiene el identificador de la importación. Utilizado desde importadores externos
        /// </summary>        
        private string ImportCode { get; set; }

        /// <summary>
        /// Cache para las carpetas, de modo que si hay varios tipos documentales a importar a la misma carpeta por defecto solo hacemos 1 consulta a bd
        /// Key = Código de carpeta, Value = Carpeta
        /// </summary>
        private IDictionary<string, Folder> FoldersCache { get; set; }

        /// <summary>
        /// Cache para los tipos de expediente, de modo que si hay varios tipos de expedientes a importar como hija de otros tipos de expedientes solo hacemos 1 consulta a bd
        /// Key = Código del tipo de expediente, Value = Tipo de expediente
        /// </summary>
        private IDictionary<string, CaseFolderType> CaseFolderTypesCache { get; set; }

        /// <summary>
        /// Cache para los esquemas, de modo que si hay varios tipos documentales a importar con esquemas solo hacemos 1 consulta a bd
        /// Key = Código del esquema, Value = Esquema
        /// </summary>
        private IDictionary<string, Schema> SchemaCache { get; set; }


        public CaseFolderTypeImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(CaseFolderTypeImportSerializer));
        }

        /// <summary>
        /// Valida que el xml a deserializar es válido
        /// </summary>
        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            IsTest = true;
            ImportCode = importCode;
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportCaseFolderTypes(stream, overwrite);
        }

        /// <summary>
        /// Importa elementos a partir de un xml
        /// </summary>
        /// <param name="stream">Stream del fichero xml con los elementos a importar</param>
        /// <param name="overwrite">Indica si se actualizan los datos de los elementos ya existentes en la BD</param>
        /// <param name="importCode">Código para localizar los ficheros físicos a importar que deberán estar en el repositorio temporal</param>
        /// <returns></returns>
        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            IsTest = updateClosed;
            ImportCode = importCode;
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;

            return ImportCaseFolderTypes(stream, overwrite);
        }

        private ImportResult ImportCaseFolderTypes(Stream stream, bool overwrite)
        {
            if (this.FoldersCache != null)
            {
                this.FoldersCache.Clear();
            }

            if (this.CaseFolderTypesCache != null)
            {
                this.CaseFolderTypesCache.Clear();
            }

            if (this.SchemaCache != null)
            {
                this.SchemaCache.Clear();
            }

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlCaseFolderTypesSerializer));

            var reader = XmlReader.Create(stream);

            XmlCaseFolderTypesSerializer caseFolderTypesSerialized = null;
            try
            {
                caseFolderTypesSerialized = serializer.Deserialize(reader) as XmlCaseFolderTypesSerializer;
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

            int caseFolderTypeCount = 0;
            importCount = 0;

            if (caseFolderTypesSerialized != null)
            {
                importTotal = caseFolderTypesSerialized.CaseFolderTypes.Count;

                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");
                bool importItem = false;
                foreach (var caseFolderTypeSerialized in caseFolderTypesSerialized.CaseFolderTypes)
                {
                    importCount++;
                    //if (importItem)
                    //    break;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;

                    if (_fin != 0 && importCount > _fin) break;

                    importItem = true;

                    var totalWarningMessages = WarningMessages.Count;

                    IsValid = true;

                    string dateMessageImport = "(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ")";
                    this.SetMessage(string.Format("<p><strong>{0} - Entidad con codigo: {1}</strong></p>", dateMessageImport, caseFolderTypeSerialized.Code), true);

                    var caseFolderType = GetCaseFolderType(caseFolderTypeSerialized.Code);

                    bool isNew = caseFolderType == null;

                    if (isNew)
                    {
                        // El tipo documental no existe, se trata de un alta de documento
                        caseFolderType = GetNewCaseFolderTypeValidated(caseFolderTypeSerialized);
                    }
                    else
                    {
                        // El tipo documental ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización del tipo documental
                            /*documentType =*/
                            GetUpdatedCaseFolderTypeValidated(caseFolderTypeSerialized, caseFolderType);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un tipo documental con código {0} en el sistema.",
                                                              caseFolderTypeSerialized.Code));
                        }
                    }

                   bool modify = ValidateAndSetParent(caseFolderTypeSerialized, caseFolderType, isNew, caseFolderTypesSerialized.CaseFolderTypes);
                    
					//Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !caseFolderType.Code.Equals(caseFolderTypeSerialized.NewCode) && !string.IsNullOrEmpty(caseFolderTypeSerialized.NewCode))
                    {
                        var casefolderTypeWithCode = DocumentService.GetCaseFolderType(caseFolderTypeSerialized.NewCode);
                        if (casefolderTypeWithCode == null)
                        {
                            caseFolderType.Code = caseFolderTypeSerialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe una serie documental con código {1}.", caseFolderType.Code, caseFolderTypeSerialized.NewCode));
                            IsValid = false;
                        }
                    }

                   
                    // Finalmente actualizamos el documento en BD
                    if (IsValid)
                    {
                        caseFolderTypeCount++;

                        if (!IsTest)
                        {
                            DocumentService.SaveCaseFolderType(caseFolderType);
                            //Despues de guardado se asigna la imagen

                            #region SmallFilledCaseFolderImage
                            if (!string.IsNullOrEmpty(caseFolderTypeSerialized.SmallFilledCaseFolderImage))
                            {
                                try
                                {
                                    if (caseFolderTypeSerialized.SmallFilledCaseFolderImage.ToLower() == "[null]")
                                    {
                                        var baseId = caseFolderType.Id + "_"+ CaseFolderType.SmallFilledCaseFolderImage;

                                        var image = ContentService.GetFile(baseId);

                                        if (image != null)
                                        {
                                            // Borrado fisico
                                            RepositoryService.DeleteFile(FileRepository.ImageTypeRepository, image.Id);
                                            // Borrado lógico
                                            ContentService.DeleteFile(image);
                                        }
                                    }
                                    else
                                    {
                                        var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                                        FileRepository fileRepository = repositoryService.GetRepository(FileRepository.ImageTypeRepository);
                                        Stream imageFile = fileRepository.GetContent(caseFolderTypeSerialized.SmallFilledCaseFolderImage);

                                        if (imageFile == null)
                                        {
                                            if (System.IO.File.Exists(System.IO.Path.Combine(fileRepository.RootPath, caseFolderTypeSerialized.SmallFilledCaseFolderImage)))
                                            {

                                                string NameImage = string.Empty;
                                                string suffix = "_" + CaseFolderType.SmallFilledCaseFolderImage;
                                                string id = caseFolderType.Id.ToString();

                                                caseFolderTypeSerialized.SmallFilledCaseFolderImage = caseFolderTypeSerialized.SmallFilledCaseFolderImage.Replace("\\", "/").Replace("~", "..");
                                                if (caseFolderTypeSerialized.SmallFilledCaseFolderImage.Contains("/"))
                                                {
                                                    NameImage = caseFolderTypeSerialized.SmallFilledCaseFolderImage.Split('/').Last().ToString();
                                                }

                                                var ext = Path.GetExtension(!string.IsNullOrEmpty(NameImage) ? NameImage : string.Empty);
                                                var file = new Core.Contents.File
                                                {
                                                    Name = id + suffix,
                                                    Code = id + suffix,
                                                    Path = id + suffix + ext,
                                                    Size = 2296,
                                                    MimeType = MimeHelper.MimeType(!string.IsNullOrEmpty(NameImage) ? NameImage : "image/png"),
                                                    RepositoryName = FileRepository.ImageTypeRepository
                                                };


                                                ContentService.SaveFile(file, true);
                                                imageFile = fileRepository.GetContent(file.Code);
                                            }

                                        }
                                        Helpers.ContentExtensions.SaveImageTypeImport(caseFolderType, imageFile, CaseFolderType.SmallFilledCaseFolderImage, caseFolderTypeSerialized.SmallFilledCaseFolderImage);
                                        DocumentService.SaveCaseFolderType(caseFolderType);
                                    }
                                }
                                catch (Exception)
                                {
                                    IsValid = false;
                                    WarningMessages.Add(string.Format("No existe el file en la ruta especificada {0}.", caseFolderTypeSerialized.SmallFilledCaseFolderImage));
                                }
                                
                            }

                            #endregion

                            #region LargeFilledCaseFolderImage
                            if (!string.IsNullOrEmpty(caseFolderTypeSerialized.LargeFilledCaseFolderImage))
                            {
                                try
                                {

                                    if (caseFolderTypeSerialized.LargeFilledCaseFolderImage.ToLower() == "[null]")
                                    {
                                        var baseId = caseFolderType.Id + "_" + CaseFolderType.LargeFilledCaseFolderImage;

                                        var image = ContentService.GetFile(baseId);

                                        if (image != null)
                                        {
                                            // Borrado fisico
                                            RepositoryService.DeleteFile(FileRepository.ImageTypeRepository, image.Id);
                                            // Borrado lógico
                                            ContentService.DeleteFile(image);
                                        }
                                    }
                                    else
                                    {
                                        var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                                        FileRepository fileRepository = repositoryService.GetRepository(FileRepository.ImageTypeRepository);
                                        Stream imageFile = fileRepository.GetContent(caseFolderTypeSerialized.LargeFilledCaseFolderImage);

                                        if (imageFile == null)
                                        {
                                            if (System.IO.File.Exists(System.IO.Path.Combine(fileRepository.RootPath, caseFolderTypeSerialized.LargeFilledCaseFolderImage)))
                                            {
                                                string NameImage = string.Empty;
                                                string suffix = "_" + CaseFolderType.LargeFilledCaseFolderImage;
                                                string id = caseFolderType.Id.ToString();

                                                caseFolderTypeSerialized.LargeFilledCaseFolderImage = caseFolderTypeSerialized.LargeFilledCaseFolderImage.Replace("\\", "/").Replace("~", "..");
                                                if (caseFolderTypeSerialized.LargeFilledCaseFolderImage.Contains("/"))
                                                {
                                                    NameImage = caseFolderTypeSerialized.LargeFilledCaseFolderImage.Split('/').Last().ToString();
                                                }

                                                var ext = Path.GetExtension(!string.IsNullOrEmpty(NameImage) ? NameImage : string.Empty);
                                                var file = new Core.Contents.File
                                                {
                                                    Name = id + suffix,
                                                    Code = id + suffix,
                                                    Path = id + suffix + ext,
                                                    Size = 2296,
                                                    MimeType = MimeHelper.MimeType(!string.IsNullOrEmpty(NameImage) ? NameImage : "image/png"),
                                                    RepositoryName = FileRepository.ImageTypeRepository
                                                };


                                                ContentService.SaveFile(file, true);
                                                imageFile = fileRepository.GetContent(file.Code);

                                            }

                                        }

                                        Helpers.ContentExtensions.SaveImageTypeImport(caseFolderType, imageFile, CaseFolderType.LargeFilledCaseFolderImage, caseFolderTypeSerialized.LargeFilledCaseFolderImage);
                                    }
                                }
                                catch (Exception)
                                {
                                    IsValid = false;
                                    WarningMessages.Add(string.Format("No existe el file en la ruta especificada {0}.", caseFolderTypeSerialized.LargeFilledCaseFolderImage));
                                }
                                
                            }
                            #endregion
                            # region SmallEmptyCaseFolderImage
                            if (!string.IsNullOrEmpty(caseFolderTypeSerialized.SmallEmptyCaseFolderImage))
                            {
                                try
                                {
                                    if (caseFolderTypeSerialized.SmallEmptyCaseFolderImage.ToLower() == "[null]")
                                    {
                                        var baseId = caseFolderType.Id + "_" + CaseFolderType.SmallEmptyCaseFolderImage;

                                        var image = ContentService.GetFile(baseId);

                                        if (image != null)
                                        {
                                            // Borrado fisico
                                            RepositoryService.DeleteFile(FileRepository.ImageTypeRepository, image.Id);
                                            // Borrado lógico
                                            ContentService.DeleteFile(image);
                                        }
                                    }
                                    else
                                    {
                                        var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                                        FileRepository fileRepository = repositoryService.GetRepository(FileRepository.ImageTypeRepository);
                                        Stream imageFile = fileRepository.GetContent(caseFolderTypeSerialized.SmallEmptyCaseFolderImage);

                                        if (imageFile == null)
                                        {
                                            if (System.IO.File.Exists(System.IO.Path.Combine(fileRepository.RootPath, caseFolderTypeSerialized.SmallEmptyCaseFolderImage)))
                                            {
                                                string NameImage = string.Empty;
                                                string suffix = "_" + CaseFolderType.SmallEmptyCaseFolderImage;
                                                string id = caseFolderType.Id.ToString();

                                                caseFolderTypeSerialized.SmallEmptyCaseFolderImage = caseFolderTypeSerialized.SmallEmptyCaseFolderImage.Replace("\\", "/").Replace("~", "..");
                                                if (caseFolderTypeSerialized.SmallEmptyCaseFolderImage.Contains("/"))
                                                {
                                                    NameImage = caseFolderTypeSerialized.SmallEmptyCaseFolderImage.Split('/').Last().ToString();
                                                }

                                                var ext = Path.GetExtension(!string.IsNullOrEmpty(NameImage) ? NameImage : string.Empty);
                                                var file = new Core.Contents.File
                                                {
                                                    Name = id + suffix,
                                                    Code = id + suffix,
                                                    Path = id + suffix + ext,
                                                    Size = 2296,
                                                    MimeType = MimeHelper.MimeType(!string.IsNullOrEmpty(NameImage) ? NameImage : "image/png"),
                                                    RepositoryName = FileRepository.ImageTypeRepository
                                                };


                                                ContentService.SaveFile(file, true);
                                                imageFile = fileRepository.GetContent(file.Code);

                                            }

                                        }

                                        Helpers.ContentExtensions.SaveImageTypeImport(caseFolderType, imageFile, CaseFolderType.SmallEmptyCaseFolderImage, caseFolderTypeSerialized.SmallEmptyCaseFolderImage);

                                    }
                                }
                                catch (Exception)
                                {
                                    IsValid = false;
                                    WarningMessages.Add(string.Format("No existe el file en la ruta especificada {0}.", caseFolderTypeSerialized.SmallEmptyCaseFolderImage));
                                }

                            }
                            #endregion
                            #region LargeEmptyCaseFolderImage
                            if (!string.IsNullOrEmpty(caseFolderTypeSerialized.LargeEmptyCaseFolderImage))
                            {
                                try
                                {
                                    if (caseFolderTypeSerialized.LargeEmptyCaseFolderImage.ToLower() == "[null]")
                                    {
                                        var baseId = caseFolderType.Id + "_" + CaseFolderType.LargeEmptyCaseFolderImage;

                                        var image = ContentService.GetFile(baseId);

                                        if (image != null)
                                        {
                                            // Borrado fisico
                                            RepositoryService.DeleteFile(FileRepository.ImageTypeRepository, image.Id);
                                            // Borrado lógico
                                            ContentService.DeleteFile(image);
                                        }
                                    }
                                    else
                                    {
                                        var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                                        FileRepository fileRepository = repositoryService.GetRepository(FileRepository.ImageTypeRepository);
                                        Stream imageFile = fileRepository.GetContent(caseFolderTypeSerialized.LargeEmptyCaseFolderImage);

                                        if (imageFile == null)
                                        {
                                            if (System.IO.File.Exists(System.IO.Path.Combine(fileRepository.RootPath, caseFolderTypeSerialized.LargeEmptyCaseFolderImage)))
                                            {
                                                string NameImage = string.Empty;
                                                string suffix = "_" + CaseFolderType.LargeEmptyCaseFolderImage;
                                                string id = caseFolderType.Id.ToString();

                                                caseFolderTypeSerialized.LargeEmptyCaseFolderImage = caseFolderTypeSerialized.LargeEmptyCaseFolderImage.Replace("\\", "/").Replace("~", "..");
                                                if (caseFolderTypeSerialized.LargeEmptyCaseFolderImage.Contains("/"))
                                                {
                                                    NameImage = caseFolderTypeSerialized.LargeEmptyCaseFolderImage.Split('/').Last().ToString();
                                                }

                                                var ext = Path.GetExtension(!string.IsNullOrEmpty(NameImage) ? NameImage : string.Empty);
                                                var file = new Core.Contents.File
                                                {
                                                    Name = id + suffix,
                                                    Code = id + suffix,
                                                    Path = id + suffix + ext,
                                                    Size = 2296,
                                                    MimeType = MimeHelper.MimeType(!string.IsNullOrEmpty(NameImage) ? NameImage : "image/png"),
                                                    RepositoryName = FileRepository.ImageTypeRepository
                                                };


                                                ContentService.SaveFile(file, true);
                                                imageFile = fileRepository.GetContent(file.Code);

                                            }

                                        }

                                        Helpers.ContentExtensions.SaveImageTypeImport(caseFolderType, imageFile, CaseFolderType.LargeEmptyCaseFolderImage, caseFolderTypeSerialized.LargeEmptyCaseFolderImage);
                                    }
                                }
                                catch (Exception)
                                {
                                    IsValid = false;
                                    WarningMessages.Add(string.Format("No existe el file en la ruta especificada {0}.", caseFolderTypeSerialized.LargeEmptyCaseFolderImage));
                                }
                                
                            }
                            #endregion


                            if (caseFolderType.Parent != null && modify)
                            {
                                var parent = caseFolderType.Parent as CaseFolderType ?? documentService.GetCaseFolderType(caseFolderType.Parent.Code);
                                DocumentService.UpdateCaseFolderType(parent);
                            }
                        }
                    }

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Documento " + caseFolderType.Code + ". " + WarningMessages.LastOrDefault());
                        this.logger.Error("(" + importCount + "/" + importTotal + ") Documento " + caseFolderType.Code + ". " + WarningMessages.LastOrDefault());
                    }
                }

                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;
                this.SetMessage("Error = " + WarningMessages.LastOrDefault());
                this.logger.Error(WarningMessages.LastOrDefault());
            }

            timer.Stop();

            var seconds = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }
            this.SetMessage("Tiempo total: (" + totalTime + ")", true);
            this.logger.Info("Tiempo total: (" + totalTime + ")", true);
            if (importTotal == _init)
            {
                if (!IsTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} un total de {1} tipos de expedientes ({2}).", overwrite ? "importado/actualizado" : "importado", caseFolderTypeCount, totalTime));
                    ImportMessages.Add(string.Format("Se han {0} un total de {1} tipos de expedientes ({2}).", overwrite ? "importado/actualizado" : "importado", caseFolderTypeCount, totalTime));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} tipos de expedientes", overwrite ? "importado/actualizado" : "importado", caseFolderTypeCount, totalTime));
                    ImportMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} tipos de expedientes", overwrite ? "importado/actualizado" : "importado", caseFolderTypeCount, totalTime));
                }
            }
            bool succesImport = false;
            if (IsValid)
            {
                succesImport = true;
            }

            var result = new ImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = true,
                final = final
            };

            if (succesImport)
            {
                result.IsSuccess = true;
            }

            return result;
        }

        private CaseFolderType GetNewCaseFolderTypeValidated(XmlCaseFolderTypeSerializer CaseFolderTypeSerialized)
        {
            var caseFolderType = CaseFolderTypeSerialized.GetCaseFolderType();

            CommonOperations(CaseFolderTypeSerialized, caseFolderType);
            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(CaseFolderTypeSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(CaseFolderTypeSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        caseFolderType.TrdVersionId = versionTrd.Id;
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(CaseFolderTypeSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(CaseFolderTypeSerialized.TrdVersion);
                    if (versionTrd == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", CaseFolderTypeSerialized.TrdVersion));
                    }
                }

            }
            // Si el tipo y la carpeta son válidos, obtenemos el código
            if (IsValid)
            {
                if ((string.IsNullOrEmpty(CaseFolderTypeSerialized.Code) || GetCaseFolderType(CaseFolderTypeSerialized.Code) != null) && !IsTest)
                {
                    caseFolderType.Code = documentService.GenerateCaseFolderTypeCode(caseFolderType.Parent);
                }
            }

            return caseFolderType;
        }

        /// <summary>
        /// Obtiene toda la información del tipo de expediente actualizada, ya validada
        /// </summary>
        private void GetUpdatedCaseFolderTypeValidated(XmlCaseFolderTypeSerializer caseFolderTypeSerialized, CaseFolderType caseFolderType)
        {
            // Modificar el nombre del tipo de expediente
            if (!string.IsNullOrWhiteSpace(caseFolderTypeSerialized.Name) &&
                caseFolderType.Name.ToString(Thread.CurrentThread.CurrentUICulture.Name) != caseFolderTypeSerialized.Name &&
                !IsTest)
            {
                caseFolderType.Name = new CultureString(Thread.CurrentThread.CurrentUICulture.Name,
                                                      caseFolderTypeSerialized.Name);
            }

            // Modificar la descripción del tipo de expediente
            if (!string.IsNullOrWhiteSpace(caseFolderTypeSerialized.Description) &&
                caseFolderType.Description != caseFolderTypeSerialized.Description &&
                !IsTest)
            {
                caseFolderType.Description = caseFolderTypeSerialized.Description;
            }

            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(caseFolderTypeSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(caseFolderTypeSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        caseFolderType.TrdVersionId = versionTrd.Id;
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(caseFolderTypeSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(caseFolderTypeSerialized.TrdVersion);
                    if (versionTrd == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", caseFolderTypeSerialized.TrdVersion));
                    }
                }
            }
            CommonOperations(caseFolderTypeSerialized, caseFolderType);
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlCaseFolderTypeSerializer caseFolderTypeSerialized, CaseFolderType caseFolderType)
        {
            if (!string.IsNullOrWhiteSpace(caseFolderTypeSerialized.IsNoInheritWorkflow))
            {
                try
                {
                    if (!IsTest)
                        caseFolderType.NoInheritWorkflow = Boolean.Parse(caseFolderTypeSerialized.IsNoInheritWorkflow);
                }
                catch (Exception)
                {
                    if (caseFolderTypeSerialized.IsNoInheritWorkflow.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            caseFolderType.NoInheritWorkflow = true;
                    }
                    else
                    {
                        if (caseFolderTypeSerialized.IsNoInheritWorkflow.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                caseFolderType.NoInheritWorkflow = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format(
                                        "El valor {0} del campo NoInheritWorkflow, no tiene un formato Booleano.",
                                        caseFolderTypeSerialized.IsNoInheritWorkflow));
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(caseFolderTypeSerialized.IsLocked))
            {
                try
                {
                    if (!IsTest)
                        caseFolderType.IsLocked = Boolean.Parse(caseFolderTypeSerialized.IsLocked);
                }
                catch (Exception)
                {
                    if (caseFolderTypeSerialized.IsLocked.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            caseFolderType.IsLocked = true;
                    }
                    else
                    {
                        if (caseFolderTypeSerialized.IsLocked.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                caseFolderType.IsLocked = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format("El valor {0} del campo IsLocked, no tiene un formato Booleano.",
                                                  caseFolderTypeSerialized.IsLocked));
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(caseFolderTypeSerialized.IsProtected))
            {
                try
                {
                    if (!IsTest)
                        caseFolderType.IsProtected = Boolean.Parse(caseFolderTypeSerialized.IsProtected);
                }
                catch (Exception)
                {
                    if (caseFolderTypeSerialized.IsProtected.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            caseFolderType.IsProtected = true;
                    }
                    else
                    {
                        if (caseFolderTypeSerialized.IsProtected.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                caseFolderType.IsProtected = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format("El valor {0} del campo IsProtected, no tiene un formato Booleano.",
                                                  caseFolderTypeSerialized.IsProtected));
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(caseFolderTypeSerialized.Workflow))
            {
                var workflow = WorkflowService.GetWorkflow(caseFolderTypeSerialized.Workflow);
                if (workflow == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe el workflow {0}.", caseFolderTypeSerialized.Workflow));
                }
                else
                {
                    if(!IsTest)
                        caseFolderType.Workflow = workflow;
                }
            }

            if (string.IsNullOrEmpty(caseFolderTypeSerialized.Folder))
            {
                if (!IsTest)
                    caseFolderType.DefaultFolder = this.GetFolder(Folder.RootCode);
            }
            else
            {
                var folder = this.GetFolder(caseFolderTypeSerialized.Folder);

                if (folder == null)
                {
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format("No existe ninguna carpeta con código {0}.", caseFolderTypeSerialized.Folder));
                }
                else
                {
                    if (!IsTest)
                        caseFolderType.DefaultFolder = folder;
                }                
            }

            if (!string.IsNullOrEmpty(caseFolderTypeSerialized.Schemas))
            {
                if (caseFolderTypeSerialized.Schemas.Split(',').Any())
                {
                    if (!IsTest)
                        caseFolderType.Schemas.Clear();
                    foreach (var schemaCode in caseFolderTypeSerialized.Schemas.Split(','))
                    {
                        if (!string.IsNullOrWhiteSpace(schemaCode))
                        {
                            if (schemaCode.ToString() == "[null]")
                            {
                                var consulta = documentService.GetCaseFolderType(caseFolderType.Code);
                                var lista = consulta.Schemas;
                                lista.Clear();
                            }
                            else
                            {
                                var schema = GetSchema(schemaCode);
                                if (schema == null)
                                {
                                    IsValid = false;
                                    WarningMessages.Add(
                                        string.Format("No existe ningún esquema con código {0}.", schemaCode));
                                }
                                else if (!schema.Entity.ToLower().Equals("casefolder"))
                                {
                                    IsValid = false;
                                    WarningMessages.Add(
                                        string.Format("El esquema con código {0} no es de expedientes.", schemaCode));
                                }
                                else
                                {
                                    var a = caseFolderType.Schemas.FirstOrDefault(x => x.Code == schemaCode);
                                    if (a == null && !IsTest)
                                        caseFolderType.AddSchema(schema);
                                }
                            }
                        }
                    }

                }
            }

            

            if (string.IsNullOrWhiteSpace(caseFolderType.Code) || string.IsNullOrWhiteSpace(caseFolderType.Name.ToString(Thread.CurrentThread.CurrentUICulture.Name)))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio el nombre de la serie documental y su código"));
            }
        }

        /// <summary>
        /// Valida que exista el tipo de expediente padre, o en su defecto asigna un tipo de expediente padre que corresponda
        /// </summary>
        /// <returns>
        /// The validate and set parent.
        /// </returns>
        private bool ValidateAndSetParent(XmlCaseFolderTypeSerializer caseFolderTypeSerialized, CaseFolderType caseFolderType, bool isNew, List<XmlCaseFolderTypeSerializer> listCfTypes)
        {
            bool isValid = false;

            if (string.IsNullOrEmpty(caseFolderTypeSerialized.ParentCaseFolderType))
            {
                if (isNew && !IsTest)
                {
                    caseFolderType.Parent = this.GetCaseFolderType(DocumentType.RootCode);
                    return true;
                }
            }
            else
            {
                var parent = this.GetCaseFolderType(caseFolderTypeSerialized.ParentCaseFolderType);

                if (parent == null)
                {
                    if (!string.IsNullOrEmpty(caseFolderTypeSerialized.ParentCaseFolderType))
                    {
                        if (listCfTypes.Where(x => x.Code.ToLower() == caseFolderTypeSerialized.ParentCaseFolderType.ToLower()).Any())
                        {
                            isValid = true;
                        }
                    }

                    if (!isValid)
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format("No existe ningúna serie documental con código {0}.", caseFolderTypeSerialized.ParentCaseFolderType));
                    }
           
                }
                else
                {
                    if (!IsTest && IsValid)
                    {
                        if (caseFolderType.Parent == null || caseFolderType.Parent.Code != parent.Code)
                        {
                            parent.Children.Add(caseFolderType);
                            caseFolderType.Parent = parent;
                            return true;
                        }

                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Busca el tipo de expediente en la caché, si no está la busca en BD
        /// </summary>
        private CaseFolderType GetCaseFolderType(string code)
        {
            if (CaseFolderTypesCache == null)
            {
                CaseFolderTypesCache = new Dictionary<string, CaseFolderType>();
            }

            if (CaseFolderTypesCache.ContainsKey(code))
            {
                return CaseFolderTypesCache[code];
            }

            var caseFolderType = DocumentService.GetCaseFolderType(code);

            if (caseFolderType != null)
            {
                CaseFolderTypesCache.Add(code, caseFolderType);
            }

            return caseFolderType;
        }

        /// <summary>
        /// Busca la carpeta en la caché, si no está la busca en BD
        /// </summary>
        private Folder GetFolder(string code)
        {
            if (FoldersCache == null)
            {
                FoldersCache = new Dictionary<string, Folder>();
            }

            if (FoldersCache.ContainsKey(code))
            {
                return FoldersCache[code];
            }

            var folder = DocumentService.GetFolder(code);

            if (folder != null)
            {
                FoldersCache.Add(code, folder);
            }

            return folder;
        }

        /// <summary>
        /// Busca el esquema en la caché, si no está la busca en BD
        /// </summary>
        private Schema GetSchema(string code)
        {
            if (SchemaCache == null)
            {
                SchemaCache = new Dictionary<string, Schema>();
            }

            if (SchemaCache.ContainsKey(code))
            {
                return SchemaCache[code];
            }

            var schema = CustomFieldService.GetSchema(code);

            if (schema != null)
            {
                SchemaCache.Add(code, schema);
            }

            return schema;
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
            var isLast = elementIndex == elementsSize;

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
