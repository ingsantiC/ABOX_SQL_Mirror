using Adapting.Common.Culture;
using Adapting.Common.Interfaces;
using Adapting.Common.NH;
using Adapting.Common.Util;
using Adapting.Common.Validation;
using Adapting.Common.XmlRpc;
using Adapting.Common.XmlRpc.Tools;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Settings;
using Adapting.Core.Workflow;
using Adapting.Document.Domain;
using Adapting.Document.Services;
using Adapting.Document.WebServices.FormData;
using Adapting.Network.Services;
using Microsoft.Practices.ServiceLocation;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Dynamic;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Authentication;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Http;
using System.Xml;
using File = Adapting.Core.Contents.File;
using System.Net;
using System.Net.Http;
using Adapting.Core.Interfaces;
using Adapting.Core.Web.Contents;
using Adapting.Common.Data;
using Adapting.Document.WebServices.Impl;
using NHibernate.Criterion;
using NHibernate;
using Adapting.Document.Domain.Compress;
using iTextSharp.text.pdf;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocToPDFConverter;

namespace Adapting.Document.WebServices.Controllers
{
#pragma warning disable CS1591 // Falta el comentario XML para el tipo o miembro visible públicamente
    public class DocumentWebServicesController : ApiController
    {
        #region Services

        private IDocumentService documentService;
        private IWorkflowService workflowService;
        private IUserService userService;
        private IContentService contentService;
        private IRepositoryService repositoryService;
        private IAuthorizationService authorizationService;
        private ICommonWebServices _commonWebServices;
        private IDbSession dbSession;

        /// <summary>
        /// Obtiene o establece la sesión con la bd
        /// </summary>
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }

        private IUserService UserService
        {
            get { return this.userService ?? (this.userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }


        private ICommonWebServices CommonWebServices
        {
            get
            {
                return this._commonWebServices ??
                       (this._commonWebServices = ServiceLocator.Current.GetInstance<ICommonWebServices>());
            }
        }

        private IDocumentService DocumentService
        {
            get
            {
                return this.documentService ??
                       (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService
        {
            get { return _customFieldService ?? ServiceLocator.Current.GetInstance<ICustomFieldService>(); }
        }



        private IWorkflowService WorkflowService
        {
            get
            {
                return this.workflowService ??
                       (this.workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>());
            }
        }

        private IContentService ContentService
        {
            get
            {
                return this.contentService ??
                       (this.contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        private IRepositoryService RepositoryService
        {
            get
            {
                return this.repositoryService ??
                       (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());
            }
        }


        private IAuthorizationService AuthorizationService
        {
            get
            {
                return this.authorizationService ??
                       (this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>());
            }
        }

        private IRepository<Field> FieldRepository { get; set; }


        private ICompressService compressService;
        private ICompressService CompressService
        {
            get { return this.compressService ?? (this.compressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }


        #endregion


        #region Utils

        private static XmlRpcResult<T> ErrorMessage<T>(T exitValue, string message)
        {
            return CommonApi.XmlRpcResult(exitValue, message);
        }

        private XmlRpcResult<int> FileValidate(Stream stream, string nombre)
        {
            // Validamos el tamaño del archivo
            if (stream.Length > GlobalSettings.Current.MaxFileSize)
            {
                return ErrorMessage((int)ErrorCodes.FileSizeExceeded, string.Format(ApiCommonErrors.FileSizeExceeded, GlobalSettings.Current.MaxFileSize.ParseFileSize()));
            }

            // Validamos extensión del archivo
            if (!ValidationHelpers.IsSupportedExtension(nombre, DocumentSettings.Current.SupportedDocumentExtensions))
            {
                return ErrorMessage((int)ErrorCodes.NotSupportedFileFormat, ApiCommonErrors.NotSupportedFileFormat);
            }

            // Validamos nombre del fichero, por si queda algún carácter invalido no controlado con SanetizeFileName
            if (!nombre.IsValidFileName())
            {
                return ErrorMessage((int)ErrorCodes.InvalidFileName, ApiCommonErrors.InvalidFileName);
            }

            return ErrorMessage(0, string.Empty);
        }


        /// <summary>
        /// Obtiene un FieldValue con la Ip de la máquina que ha llamado al webservice
        /// </summary>
        /// <returns></returns>
        private FieldValue GetRemoteIpFieldValue()
        {
            var remoteIpField = CustomFieldService.GetField("captureIp");

            if (remoteIpField != null)
            {
                return new FieldValue
                {
                    Field = remoteIpField,
                    Value = System.Web.HttpContext.Current.Request.RealUserHostAddress()
                };
            }

            return null;
        }

        /// <summary>
        /// Devuelve un listado de palabras clave
        /// </summary>
        /// <param name="keywords">Ids o códigos separados por comas</param>
        /// <returns></returns>
        private IList<Keyword> GetKeywords(string keywords)
        {
            var serializedKeywords = new List<Keyword>();

            if (string.IsNullOrEmpty(keywords))
                return serializedKeywords;

            var keywordList = keywords.Trim(' ').Split(',');

            foreach (var id in keywordList)
            {
                if (string.IsNullOrEmpty(id)) continue;

                var keyword = id.IsGuid()
                    ? DocumentService.GetKeyword(new Guid(id))
                    : DocumentService.GetKeyword(id);

                if (keyword != null)
                {
                    serializedKeywords.Add(keyword);
                }
            }

            return serializedKeywords;
        }

        /// <summary>
        /// Obtiene un FieldValue con la Mac de la máquina que ha llamado al webservice
        /// </summary>
        /// <returns></returns>
        private FieldValue GetRemoteMacFieldValue()
        {
            var remoteMacField = CustomFieldService.GetField("captureMac");

            if (remoteMacField != null)
            {
                return new FieldValue
                {
                    Field = remoteMacField,
                    Value = NetworkHelper.GetMAC(NetworkHelper.GetIP(System.Web.HttpContext.Current.Request.RealUserHostAddress()))
                };
            }

            return null;
        }

        /// <summary>
        /// Obtiene un FieldValue con el generador de códigos utilizado
        /// </summary>
        /// <returns></returns>
        private FieldValue GetCodeGeneratorFieldValue()
        {
            var codeGenerator = CustomFieldService.GetField("codeGenerator");

            if (codeGenerator != null)
            {
                return new FieldValue
                {
                    Field = codeGenerator,
                    Value = DocumentSettings.Current.DocumentsCodeGenerator
                };
            }

            return null;
        }

        /// <summary>
        /// Obtiene un FieldValue con el dispositivo utilizado en la sesión.
        /// </summary>
        /// <returns></returns>
        private FieldValue GetRegistryDeviceFieldValue(string deviceToLogin)
        {
            var codeGenerator = CustomFieldService.GetField("registryDevice");

            if (codeGenerator != null)
            {
                return new FieldValue
                {
                    Field = codeGenerator,
                    Value = deviceToLogin
                };
            }

            return null;
        }
        /// <summary>
        /// Añade al contenido metadatos que se actualizarán al guardarlo
        /// </summary>
        /// <param name="token"></param>
        /// <param name="content"></param>
        internal void GetMetadata(string token, StaticContent content)
        {
            var fieldValues = ClientCache.Instance.GetFieldValues(token);

            if (fieldValues != null)
            {
                foreach (var cacheFieldValue in fieldValues)
                {
                    var field = CustomFieldService.GetField(cacheFieldValue.Key);

                    if (field != null)
                    {

                        content.SetFieldValue(field, cacheFieldValue.Value);
                    }
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="documentcodes"></param>
        /// <returns></returns>
        private string RelateBetweenDocuments(Domain.Document doc, string documentcodes)
        {
            //validando parametro
            var relationsTypeGroup = ContentService.FindAllRelationsTypesGroup();
            var listCode = new List<string>();

            if (documentcodes.IsNullOrEmpty()) return string.Empty;//error

            if (documentcodes.Contains(','))
            {
                listCode.AddRange(documentcodes.Split(','));
            }
            else
            {
                listCode.Add(documentcodes);
            }
            var relationtypes = new List<RelationTypeGroup>();
            var documents = new List<Domain.Document>();

            foreach (var code in listCode)
            {
                if (code.Contains('#'))
                {
                    var document = documentService.GetDocument(code.Split('#')[0]);
                    if (document != null) documents.Add(document);
                    if (!string.IsNullOrEmpty(code.Split('#')[1]))
                    {
                        var relation = contentService.FindAllRelationsTypesGroup().Where(x => x.Name == code.Split('#')[1]).FirstOrDefault();
                        relationtypes.Add(relation);
                    }
                    else
                    {
                        var relation = contentService.FindAllRelationsTypesGroup().Where(x => x.Name.ToLower() == "bidirectionalrelation").FirstOrDefault();
                        relationtypes.Add(relation);
                    }

                }
                else
                {
                    var document = documentService.GetDocument(code);
                    if (document != null) documents.Add(document);
                    var relation = contentService.FindAllRelationsTypesGroup().Where(x => x.Name.ToLower() == "bidirectionalrelation").FirstOrDefault();
                    relationtypes.Add(relation);
                }


            }

            if (documents.Count > 0)
            {

                for (int i = 0; i < documents.Count; i++)
                {
                    if (ContentService.FindAllContentRelations(doc).Where(x => x.Target == documents[i]).Count() == 0) ;
                    {
                        ContentService.SaveContentRelation(new ContentRelation { Source = doc, Target = documents[i], RelationType = relationtypes[i]?.RelationTypeForSourceContent });
                    }
                    // Si la relación docRel-doc ya existía no la duplico
                    if (ContentService.FindAllContentRelations(documents[i]).Where(x => x.Target == doc).Count() == 0)
                    {
                        ContentService.SaveContentRelation(new ContentRelation { Source = documents[i], Target = doc, RelationType = relationtypes[i].RelationTypeIdForTargetContent });
                    }
                }

                //Se actualiza el documento indicando que tiene relaciones
                if (!doc.HasRelations)
                {
                    doc.HasRelations = true;
                    DocumentService.SaveDocument(doc, false);
                }
                return string.Empty;//mensaje de ok
            }
            else
            {
                return string.Empty;//mensaje de error
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <param name="filename"></param>
        /// <param name="fileDescription"></param>
        /// <param name="fileBytearray"></param>
        /// <param name="document"></param>
        private void UploadFile(string token, string filename, string fileDescription, string fileBytearray, Domain.Document document)
        {
            // Limpiamos caracteres inválidos
            filename = filename.SanitizeFileName();
            var stream = new MemoryStream(Convert.FromBase64String(fileBytearray));

            // Validación del fichero


            // NewFile
            var extension = Path.GetExtension(filename);
            filename = filename.Length > 100 ? filename.Substring(0, 100) + extension : filename;
            var file = NewFile(filename, stream, fileDescription, document);

            var setAsSecundaryAnnex = false;

            if (document.MainFile != null)
            {
                var _guid = Guid.NewGuid();
                file.Path = string.Format("{0}_{1}_{2}", _guid, document.Id, filename);
                file.AuthorName = UserService.GetUser(ClientCache.Instance.GetSessionUser(token)).Name;
                //Siempre mueve a secundario cuando el principal esta lleno
                setAsSecundaryAnnex = true;

            }

            // Guardamos fichero físico
            var savedPhisicalFileResult = SavePhysicalFile(stream, file);

            if (file != null)
                file.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(file);

            // Guardadmos fichero lógico
            ContentService.SaveFile(file, false);

            // Si es el 1er anexo será el principal
            if (document.MainFile == null)
            {
                SetMainAnnex(token, document, file);
            }

            // Asigna como anexo secundario para records
            if (setAsSecundaryAnnex)
            {
                document.AddChildren(file);
                DocumentService.CountPagesAnnexesSecondary(document, file, true);
                DocumentService.SaveDocument(document, true);
            }

            // Guardamos fichero lógico de nuevo (sino no se heredan los permisos del padre)
            ContentService.SaveFile(file, true);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nombre"></param>
        /// <param name="stream"></param>
        /// <param name="descripcion"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        private File NewFile(string nombre, Stream stream, string descripcion, Domain.Document document)
        {
            var mimeType = MimeHelper.MimeType(nombre);

            var file = new File
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = descripcion,
                Name = nombre,
                Size = stream.Length,
                RepositoryName = DocumentModule.DocumentRepository,
                MimeType = mimeType,
                Code = string.Format("{0}_{1}", document.Code, DateTime.Now.Ticks),
                Path = string.Format("{0}_{1}", document.Id, nombre)
            };

            return file;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <param name="document"></param>
        /// <param name="metadataValues"></param>
        private void UpdateMetadataValues(string token, Domain.Document document, MetadataValue[] metadataValues)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);

                // Se busca el contenido
                StaticContent content = document;

                UpdateMetadataValues(metadataValues, content, token);
            }
            catch (InvalidCredentialException)
            {
                return;
            }
            catch (XmlException)
            {
                return;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="metadataValues"></param>
        /// <param name="content"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private XmlRpcResult<string> UpdateMetadataValues(MetadataValue[] metadataValues, StaticContent content, string token)
        {
            try
            {
                var errors = new StringBuilder();

                foreach (var item in metadataValues)
                {
                    UpdateMetadata(item.metadataCode, item.metadataValue, content, errors, token);
                }

                ContentService.SaveContent(content, true);

                if (errors.Length >= 1)
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidFieldValue).ToString(), string.Format("No se pudo Actualizar: {0}\n", errors.ToString()));
                }

                return new XmlRpcResult<string> { exitvalue = "0" };
            }
            catch (XmlException e)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.NotSupportedFileFormat).ToString(), e.Message);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldCode"></param>
        /// <param name="value"></param>
        /// <param name="content"></param>
        /// <param name="errors"></param>
        /// <param name="token"></param>
        private void UpdateMetadata(string fieldCode, string value, StaticContent content, StringBuilder errors, string token)
        {
            FieldValue fieldValue = GetStandarFieldValue(content, fieldCode);

            if (fieldValue != null)
            {
                var field = fieldValue.Field;

                if (field.Type == FieldType.Image || field.Type == FieldType.File || field.Type == FieldType.Video)
                {
                    try
                    {
                        if (value.Contains(';'))
                        {
                            var fileName = value.Split(';')[0];
                            var base64 = value.Split(';')[1];

                            // Limpiamos caracteres inválidos
                            fileName = fileName.SanitizeFileName();

                            var messageError = field.ValidateValue(fileName, content);
                            if (!string.IsNullOrEmpty(messageError))
                            {
                                errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, messageError));
                            }
                            else
                            {
                                var bytesFromBase64 = System.Convert.FromBase64String(base64);
                                if (bytesFromBase64 != null && bytesFromBase64.Any())
                                {
                                    //Validación del fichero
                                    var fileValidateResult = FileMetadataValidate(new MemoryStream(bytesFromBase64), fileName, field);
                                    if (!string.IsNullOrEmpty(fileValidateResult.errormsg))
                                    {
                                        errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, fileValidateResult.errormsg));
                                    }
                                    else
                                    {
                                        UploadFileMetadata(token, fileName, base64, content, fieldValue);
                                    }
                                }
                                else
                                {
                                    errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, "La cadena no corresponde a un fichero en Base 64."));
                                }
                            }
                        }
                        else
                        {
                            errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, "Debe escribir el nombre del fichero con la extensión y el string Base 64 separados por ';'. Ejemplo: fichero.jpg;Base64"));
                        }

                    }
                    catch (Exception e)
                    {
                        errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, e.Message));
                    }
                }
                else
                {
                    var messageError = field.ValidateValue(value, content);
                    if (!string.IsNullOrEmpty(messageError))
                    {
                        errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, messageError));
                    }
                    else
                    {
                        content.SetFieldValue(field, value);
                    }
                }
            }
            else
            {
                errors.AppendLine(string.Format("El metadato \"{0}\" no se encontró en el documento", fieldCode));
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sc"></param>
        /// <param name="fieldCode"></param>
        /// <returns></returns>
        private FieldValue GetStandarFieldValue(StaticContent sc, string fieldCode)
        {
            var result = sc.GetFieldValue(fieldCode);
            if (result != null) return result;

            var field = CustomFieldService.GetField(fieldCode);
            var obj = sc.GetType().GetProperties().SingleOrDefault(x => x.Name.ToLower() == "entitytype");
            if (obj == null || field == null) return null;

            var entityType = obj.GetValue(sc, null) as EntityTypeBase;
            if (entityType == null) return null;

            var schemas = CustomFieldService.FindAllSchemas(entityType);
            if (schemas.Any(x => x.Code == field.Schema.Code))
            {
                var fieldValue = new FieldValue { Field = field, Value = null };
                sc.FieldValues.Add(fieldValue);
                return fieldValue;
            }
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="nombre"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        private XmlRpcResult<int> FileMetadataValidate(Stream stream, string nombre, Field field)
        {
            // Validamos el tamaño del archivo
            if (stream.Length > GlobalSettings.Current.MaxFileSize)
            {
                return ErrorMessage((int)ErrorCodes.FileSizeExceeded, string.Format(ApiCommonErrors.FileSizeExceeded, GlobalSettings.Current.MaxFileSize.ParseFileSize()));
            }

            // Validamos nombre del fichero, por si queda algún carácter invalido no controlado con SanetizeFileName
            if (!nombre.IsValidFileName())
            {
                return ErrorMessage((int)ErrorCodes.InvalidFileName, ApiCommonErrors.InvalidFileName);
            }


            // Validamos extensión del archivo
            if (field.Type == FieldType.Image)
            {
                if (!ValidationHelpers.IsSupportedExtension(nombre, GlobalSettings.Current.SupportedImageExtensions))
                {
                    return ErrorMessage((int)ErrorCodes.NotSupportedFileFormat, ApiCommonErrors.NotSupportedFileFormat);
                }
            }
            else
            {
                if (!ValidationHelpers.IsSupportedExtension(nombre, GlobalSettings.Current.SupportedExtensions))
                {
                    return ErrorMessage((int)ErrorCodes.NotSupportedFileFormat, ApiCommonErrors.NotSupportedFileFormat);
                }
            }

            return ErrorMessage(0, string.Empty);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        private XmlRpcResult<int> SavePhysicalFile(Stream stream, File file)
        {
            var repository = RepositoryService.GetRepository(DocumentModule.DocumentRepository);

            try
            {
                repository.SaveContent(stream, file);
            }
            catch (Exception ex)
            {
                return ErrorMessage((int)ErrorCodes.SaveFileError, string.Format(ApiCommonErrors.SaveFileError, ex.Message));
            }

            return ErrorMessage(0, string.Empty);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <param name="filename"></param>
        /// <param name="fileBytearray"></param>
        /// <param name="content"></param>
        /// <param name="fv"></param>
        private void UploadFileMetadata(string token, string filename, string fileBytearray, StaticContent content, FieldValue fv)
        {
            var stream = new MemoryStream(Convert.FromBase64String(fileBytearray));

            // Esto se hace así para que se modifique la fecha de modificación del content cuando sólo se actualizan los metadatos.
            content.DateModified = DateTime.Now.ToUniversalTime();

            if (content.DateCreated == DateTime.MinValue)
            {
                content.DateCreated = DateTime.Now.ToUniversalTime();
            }

            var fieldName = "field" + fv.Field.Id + "_" + fv.Field.Schema.Id;

            var guid = Guid.NewGuid();

            var mimeType = MimeHelper.MimeType(filename);

            if (mimeType.IsNullOrEmpty())
            {
                mimeType = MimeHelper.getMimeFromFile(stream);
            }

            var file = new File
            {
                Name = filename,
                Code = "field_" + fieldName + "_" + DateTime.Now.Ticks,
                Path = guid + "_" + filename,
                Size = stream.Length,
                MimeType = mimeType,
                AuthorName = UserService.GetUser(ClientCache.Instance.GetSessionUser(token)).Name,
                Parent = content
            };

            // Guardamos fichero físico
            var savedPhisicalFileResult = SavePhysicalFileMetadata(stream, file);

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            // Guardamos fichero lógico
            contentService.SaveFile(file, true);

            fv.Value = file.Id.ToString();
            fv.AuditWithReference(content, "Actualización de metadatos.");
            //Guadamos el nuevo valor del metadato
            CustomFieldService.SaveFieldValue(fv);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        private XmlRpcResult<int> SavePhysicalFileMetadata(Stream stream, File file)
        {
            var repository = RepositoryService.GetRepository(FileRepository.CustomFileRepository);

            try
            {
                repository.SaveContent(stream, file);
            }
            catch (Exception ex)
            {
                return ErrorMessage((int)ErrorCodes.SaveFileError, string.Format(ApiCommonErrors.SaveFileError, ex.Message));
            }

            return ErrorMessage(0, string.Empty);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <param name="document"></param>
        /// <param name="file"></param>
        /// <param name="isOnlyReplace"></param>
        private void SetMainAnnex(string token, Domain.Document document, File file, bool isOnlyReplace = false)
        {
            if (!isOnlyReplace)
            {
                file.Parent = document;
            }
            document.MainFile = file;

            // Marcamos un documento como record si el tipo acepta records
            SetDocumentToRecord(token, document);

            // Indicamos metadato con el formato del fichero   
            SetDocumentFormatField(document);

            documentService.CountPagesAnnexe(document);

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <param name="document"></param>
        private void SetDocumentToRecord(string token, Domain.Document document)
        {
            if (DocumentSettings.Current.HasRecords && ((DocumentType)document.EntityType).Record)
            {
                document.IsRecord = true;
                document.RecordDateCreated = DateTime.Now.ToUniversalTime();
                document.RecordAuthor = ClientCache.Instance.GetSessionUser(token);
                document.RecordDateHashChecked = DateTime.Now.ToUniversalTime();
            }
        }

        private void SetDocumentFormatField(Domain.Document document)
        {
            var originalFormat = document.FieldValues.SingleOrDefault(x => x.Field.Code == DocumentCaptureMetadata.OriginalFormat);
            Field field;
            if (originalFormat == null)
            {

                try
                {
                    field = CustomFieldService.FindAllFields().FirstOrDefault(
                                        x => x.Code == DocumentCaptureMetadata.OriginalFormat);
                }
                catch (Exception)
                {
                    return;
                }

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = document.MainFile.MimeType });
                }
            }
        }
        /// <summary>
        /// Este metodo obtiene informacion de un documento 
        /// </summary>
        /// <param name="codeOrId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        private Domain.Document GetDocument(string codeOrId, string version = null)
        {
            Domain.Document doc = null;
            Guid id;
            if (Guid.TryParse(codeOrId, out id))
            {
                doc = DocumentService.GetDocument(id);
                if (doc != null)
                {
                    codeOrId = doc.Code;
                }
            }

            if (!string.IsNullOrEmpty(version))
            {
                return DocumentService.GetDocument(codeOrId, version);
            }
            return id == Guid.Empty ? DocumentService.GetDocument(codeOrId) : doc;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <param name="codigo"></param>
        /// <returns></returns>
        private XmlRpcResult<int> AnexarArchivoValidate(string token, string codigo)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage((int)ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession);
            }

            if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Query)
            {
                return ErrorMessage((int)ErrorCodes.InvalidLevelAccess, ApiCommonErrors.InvalidLevelAccess);
            }

            if (string.IsNullOrEmpty(codigo))
            {
                return ErrorMessage((int)ErrorCodes.MissingDocumentCode, ApiCommonErrors.MissingDocumentCode);
            }

            return ErrorMessage(0, string.Empty);
        }
        #endregion


        /// <summary>
        /// Obtiene información básica del servidor con el formato "campo1=valor1;campo2=valor2"
        /// campos: DateTime, Culture, AboxVersion
        /// </summary>
        [HttpGet()]
        public string GetServerInfo()
        {
            var version = new AssemblyName(Assembly.LoadFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"bin\Adapting.Common.dll")).FullName).Version;

            var result = string.Format("DateTime={0};Culture={1};AboxVersion={2}", DateTime.Now, Thread.CurrentThread.CurrentCulture.Name, version);

            return result;
        }

        /// <summary>
        /// La llamada a esta función es necesaria para la ejecución de todas las funciones del servicio web
        /// excepto la anterior (IdentServidor). Devuelve una cadena si la autorización es correcta que será
        /// utilizada para llamar al resto de funciones. En caso de error o que el usuario no disponga de
        /// acceso para realizar la operación solicitada, devuelve el valor -1.
        /// 
        /// El parámetro acceso puede tomar los siguientes valores:
        /// <ul>
        /// <li>{Create} - Para solicitar acceso a dar de alta una entidad</li>
        /// <li>{Query} - Para solicitar acceso a realizar consultas al gestor.</li>
        /// <li>Código de una entidad - Si se especifica un código de entidad existente se permitirá el acceso a realizar cambios en dicha entidad.</li>
        /// </ul>
        /// </summary>
        /// <param name="usuario">El login del usuario.</param>
        /// <param name="clave">La clave del usuario.</param>
        /// <param name="acceso">El parámetro acceso. Si se trata de un código, se puede indicar el tipo de entidad de la forma "folder#51321". Por defecto será "document".</param>        
        /// <param name="rememberMe">Indica si alargará la sesión actual para que no caduque en el timeout por defecto de la sesión</param>
        /// <param name="deviceToLogin">Sistema desde el cual se esta conectado</param>
        /// <returns>Un token de sesión para realizar el resto de llamadas.</returns>
        [AcceptVerbs("POST")]
        public XmlRpcResult<string> IniciaSesion(IniciaSesionFormData param)
        {
            return CommonWebServices.IniciaSesion(param.usuario, param.clave, param.acceso, param.rememberMe, param.deviceToLogin);
        }

        /// <summary>
        /// Esta funcion busca carga Paises, departamentos y ciudades
        /// Nota: en dado caso no se envien los parametros de esta funcion solo va a cargar los paises, departamentos o cuidades
        /// </summary>
        /// <param name="country">Pais</param>
        /// <param name="dep">Departamento</param>
        /// <param name="token">Token de autenticacion que genera la funcion "IniciaSesion"</param>
        /// <returns></returns>
        [AcceptVerbs("POST")]
        public XmlRpcResult<object> GetMasterList(MasterlistFormData param)
        {

            try
            {
                ClientCache.Instance.ValidateSession(param.token);
            }
            catch (InvalidCredentialException ex)
            {
                return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = ex.Message };
            }

            var masterList = new MasterList();
            List<object> result = new List<object>();
            masterList = CustomFieldService.GetMasterList("Countries");
            string errorMessage = string.Empty;
            var copCountries = masterList.ListElements;
            bool show = true;


            if (param != null)
            {
                if (!string.IsNullOrEmpty(param.country))
                {
                    copCountries = copCountries.Where(x => x.Code == param.country).ToList();

                    if (copCountries.Count() > 0)
                    {
                        if (copCountries.FirstOrDefault().ChildList != null)
                        {
                            copCountries = copCountries.FirstOrDefault().ChildList.ListElements;
                        }
                        else
                        {
                            show = false;
                        }

                    }


                }

                if (!string.IsNullOrEmpty(param.dep))
                {
                    copCountries = copCountries.Where(x => x.Code == param.dep).ToList();
                    if (copCountries.Count() > 0)
                    {
                        if (copCountries.FirstOrDefault().ChildList != null)
                        {
                            copCountries = copCountries.FirstOrDefault().ChildList.ListElements;
                        }
                        else
                        {
                            show = false;
                        }
                    }

                }
            }

            if (copCountries.Count() > 0 && show)
            {
                foreach (var element in copCountries)
                {
                    result.Add(new { id = element.Id.ToString(), code = element.Code.ToString(), name = element.Value.ToString() });
                }
            }
            else
            {
                errorMessage = "No se encuentra datos en la búsqueda dada. Se sugiere revisar sus listas maestras";
            }


            return new XmlRpcResult<object>
            {
                exitvalue = (result != null) ? result : null,
                errormsg = errorMessage
            };
        }

        /// <summary>
        /// La llamada de esta funcion es necesaria para la creacion de documentos
        /// </summary>
        /// <param name="token">Token de autenticacion que genera la funcion "IniciaSesion"</param>
        /// <param name="title">Titulo a mostrar</param>
        /// <param name="codigo"></param>
        /// <param name="documentTypeCode">Codigo de tipo documental</param>
        /// <param name="folderCode">Codigo de la carpeta</param>
        /// <param name="keywords">Palabras claves</param>
        /// <param name="filename">Nombre del archivo</param>
        /// <param name="fileDescription">Descripcion del archivo a cargar</param>
        /// <param name="fileBase64">Archivo convertido en Base64</param>
        /// <param name="metadataValues">Array de objetos que tiene 2 propiedades que son: metadataCode, metadataValue</param>
        /// <returns></returns>
        [AcceptVerbs("POST")]
        public XmlRpcResult<string> CreateDocument(CreateDocumentFormData param)
        {
            try
            {
                try
                {
                    ClientCache.Instance.ValidateSession(param.token);
                }
                catch (InvalidCredentialException ex)
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
                }

                if (ClientCache.Instance.GetSessionLevel(param.token) == ClientCache.AccessLevel.Query)
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
                }

                var userName = string.Empty;
                try
                {
                    userName = ClientCache.Instance.GetSessionUser(param.token);
                }
                catch (InvalidCredentialException ex)
                {
                    ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
                }

                try
                {
                    userName = ClientCache.Instance.GetSessionUser(param.token);
                }
                catch (InvalidCredentialException ex)
                {
                    ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
                }

                Domain.Document document;

                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(param.token), new[] { "Document_Edit" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "modificar documentos"));
                }



                // Validamos nombre del fichero, por si queda algún carácter invalido no controlado con SanetizeFileName
                if (param.filename != null && !param.filename.IsValidFileName())
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode, ApiCommonErrors.InvalidFileName);
                }
                // El idioma del documento será el idioma del usuario
                string documentCulture = string.Empty;

                if (param.fileBase64 != null)
                {
                    try
                    {
                        byte[] fileBytearray = Convert.FromBase64String(param.fileBase64);
                        string extension = string.Empty;

                        if (fileBytearray[0] == 0x25 && fileBytearray[1] == 0x50 && fileBytearray[2] == 0x44 && fileBytearray[3] == 0x46)
                        {
                            extension = ".pdf";
                        }
                        else if (IsDocx(fileBytearray))
                        {
                            extension = ".docx";
                        }


                        switch (extension.ToLower())
                        {
                            case ".pdf":
                                using (var stream = new MemoryStream(fileBytearray))
                                {
                                    PdfReader pdfReader = new PdfReader(stream);
                                    // Leer propiedades
                                    int numberOfPages = pdfReader.NumberOfPages;
                                    string author = pdfReader.Info.ContainsKey("Author") ? pdfReader.Info["Author"] : "Desconocido";
                                    pdfReader.Close();

                                }

                                break;
                            case ".docx":
                                int numeroPaginas = 0;
                                using (var stream = new MemoryStream(fileBytearray))
                                {
                                    // Abrir documento Word desde stream
                                    WordDocument wordDocx = new WordDocument(stream, Syncfusion.DocIO.FormatType.Docx);
                                    // Convertir a PDF
                                    DocToPDFConverter converter = new DocToPDFConverter();
                                    Syncfusion.Pdf.PdfDocument pdfDoc = converter.ConvertToPDF(wordDocx);
                                    // Contar páginas
                                    numeroPaginas = pdfDoc.Pages.Count;
                                    // Cerrar documentos
                                    pdfDoc.Close();
                                    wordDocx.Close();
                                }
                                break;

                        }
                    }
                    catch (Exception e)
                    {
                        return ErrorMessage("0", "No se ha podido crear el documento, posible archivo corrupto " + e.Message);
                    }
                }
                

                var codeDoc = string.Empty;

                var guidDoc = Guid.Empty;

                var user = UserService.GetUser(userName);

                if (user != null)
                {
                    documentCulture = user.DefaultLanguage;
                }

                //Validación del fichero en caso de existir
                if (param.fileBase64 != null && param.fileBase64.Any() && !string.IsNullOrEmpty(param.filename))
                {
                    var fileValidateResult = FileValidate(new MemoryStream(Convert.FromBase64String(param.fileBase64)), param.filename);
                    if (!string.IsNullOrEmpty(fileValidateResult.errormsg))
                    {
                        return ErrorMessage(fileValidateResult.exitvalue.ToString(), fileValidateResult.errormsg);
                    }
                }

                //*** ALTA DOCUMENTO ***//)
                if (ClientCache.Instance.GetSessionLevel(param.token) == ClientCache.AccessLevel.Create)
                {
                    if (string.IsNullOrEmpty(param.title))
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingDocumentTitle).ToString(), ApiCommonErrors.MissingDocumentTitle);
                    }

                    var documentType = this.DocumentService.GetDocumentType(!string.IsNullOrEmpty(param.documentTypeCode) ? param.documentTypeCode : DocumentType.RootCode);

                    if (documentType == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingDocumentType).ToString(), ApiCommonErrors.MissingDocumentType);
                    }

                    if (documentType.IsLocked)
                    {
                        return ErrorMessage(((int)ErrorCodes.LockedDocumentType).ToString(), ApiCommonErrors.LockedDocumentType);
                    }


                    Folder folder;
                    var caseFolderElementCode = string.Empty;
                    if (!string.IsNullOrEmpty(param.folderCode))
                    {
                        if (param.folderCode.Contains("#"))
                        {
                            caseFolderElementCode = param.folderCode.Split('#')[1];
                            param.folderCode = param.folderCode.Split('#')[0];
                        }

                        folder = this.DocumentService.GetFolder(param.folderCode);

                        if (folder == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, param.folderCode));
                        }



                        //Validamos que el expediente exista, que el hueco exista y que el hueco tenga espacio disponible
                        if (!string.IsNullOrWhiteSpace(caseFolderElementCode))
                        {
                            var cs = DocumentService.GetCaseFolder(folder.Id);

                            //El folder no es un expediente ( Expediente no encontrado ).
                            if (cs == null || cs.CaseFolderHolders == null) return ErrorMessage(((int)ErrorCodes.MissingCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, param.folderCode));

                            var cfe = documentService.GetCaseFolderElement(caseFolderElementCode);

                            //No coincide el tipo documental del hueco con el del documento ( Hueco no encontrado ).
                            if (cfe == null || !cfe.DocumentType.Code.Equals(param.documentTypeCode)) return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);

                            //El hueco no es del tipo de expediente
                            if (cfe.CaseFolderType != cs.EntityType)
                                return ErrorMessage(((int)ErrorCodes.MissingHolderOnCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingHolderOnCaseFolder, caseFolderElementCode, param.folderCode));

                            var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == param.folderCode && x.CaseFolderElement.Code == caseFolderElementCode);

                            //Si el hueco ya tiene documentos asignados se valida la cardinalidad
                            if (caseFolderHolder != null)
                            {
                                var cfh = cs.CaseFolderHolders.Where(x => x.CaseFolderElement.Code.Equals(caseFolderElementCode));
                                if (cfe.Cardinality > 0 && cfe.Cardinality == cfh.Count())
                                {
                                    return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString()
                                        , ApiCommonErrors.AllCaseFolderLocationsFilled);
                                }
                            }
                        }


                    }
                    else
                    {
                        folder = documentType.DefaultFolder ?? this.DocumentService.GetFolder(Folder.InboxCode);
                    }

                    if (folder.IsClosed)
                    {
                        return ErrorMessage(((int)ErrorCodes.FolderIsClosed).ToString(), ApiCommonErrors.FolderIsClosed);
                    }

                    // Hay que tener en cuenta el modo de entrada del documento si está establecido.
                    DocumentRegistryMode mode = DocumentRegistryMode.Normal;

                    var modeValue = ClientCache.Instance.GetValue(param.token, CommonApi.ModeKey);

                    if (!string.IsNullOrEmpty(modeValue))
                    {
                        if (modeValue.ToLower() == "input")
                        {
                            mode = DocumentRegistryMode.In;
                        }
                        else
                        {
                            if (modeValue.ToLower() == "output")
                            {
                                mode = DocumentRegistryMode.Out;
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(param.code))
                    {
                        //Por prevensión, se quitan los espacios
                        param.code = param.code.Replace(" ", "");

                        if (DocumentService.ExistDocument(param.code))
                        {
                            return ErrorMessage(((int)ErrorCodes.DuplicateDocumentCode).ToString(), string.Format(ApiCommonErrors.DuplicateDocumentCode, param.code));
                        }
                    }
                    else
                    {
                        param.code = DocumentService.GenerateDocumentCode(documentType, folder, mode, true);
                    }

                    document = new Domain.Document
                    {
                        Author = userName,
                        Code = param.code,
                        Description = new CultureString(documentCulture, param.description),
                        EntityType = documentType,
                        Folder = folder,
                        Title = new CultureString(documentCulture, param.title),
                        VersionDetail = "Original version",
                        VersionSerieId = Guid.NewGuid(),
                        IsActiveVersion = true,
                        VersionLabel = "1.0",
                        Keywords = GetKeywords(param.keywords),
                        Language = documentCulture,
                        Mode = mode,
                        WorkflowStateDate = DateTime.Now.ToUniversalTime()
                    };

                    // Comprobamos si habían metadatos para actualizar
                    this.GetMetadata(param.token, document);

                    // Obtenemos Ip remota
                    FieldValue remoteIpFieldValue = GetRemoteIpFieldValue();

                    if (remoteIpFieldValue != null)
                    {
                        document.FieldValues.Add(remoteIpFieldValue);
                    }

                    // Obtenemos MAC remota
                    var remoteMacFieldValue = GetRemoteMacFieldValue();

                    if (remoteMacFieldValue != null)
                    {
                        document.FieldValues.Add(remoteMacFieldValue);
                    }

                    // Obtenemos el generador de código utilizado
                    var codeGeneratorFieldValue = GetCodeGeneratorFieldValue();

                    if (codeGeneratorFieldValue != null)
                    {
                        document.FieldValues.Add(codeGeneratorFieldValue);
                    }

                    // Obtenemos el dispositivo utilizado
                    var registryDeviceFieldValue = GetRegistryDeviceFieldValue(ClientCache.Instance.GetSessionDeviceToLogin(param.token));

                    if (registryDeviceFieldValue != null)
                    {
                        document.FieldValues.Add(registryDeviceFieldValue);
                    }

                    // TODO : se podría dar el caso de agregar campos que no pertenecen al tipo del documento, se deberían quitar o devolver un error                                                            

                    CommonWebServices.SetCurrentUserNameLog(param.token, document.Code);

                    DocumentService.SetCaptureValues(document, "webService", "CreateDocumentRest");
                    DocumentService.SetRegistryCaptureValues(document, "webService", document.Code);

                    document = this.DocumentService.SaveDocument(document, false);

                    document.DateCreated = DateTime.Now.ToUniversalTime();
                    document.DateModified = DateTime.Now.ToUniversalTime();

                    // Hacemos esto porque puede que en el AfterSave cambien el código 
                    if (document != null)
                    {

                        codeDoc = document.Code;
                        guidDoc = document.Id;
                    }

                    if (param.fileBase64 != null && param.fileBase64.Any() && !string.IsNullOrEmpty(param.filename))
                    {
                        UploadFile(param.token, param.filename, param.fileDescription, param.fileBase64, document);
                    }

                    if (param.metadataValues != null && param.metadataValues.Any())
                    {
                        UpdateMetadataValues(param.token, document, param.metadataValues);
                    }

                    // Si va a un hueco de un expediente, lo asociamos al hueco
                    if (!string.IsNullOrEmpty(caseFolderElementCode))
                    {
                        try
                        {
                            var cs = DocumentService.GetCaseFolder(folder.Id);
                            DocumentService.AssignDocumentToHolder(cs, document, caseFolderElementCode);
                        }
                        catch (Exception)
                        {
                            return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);
                        }
                    }

                    try
                    {
                        if (document.EntityType != null && document.EntityType.AssociatedWorkflow != null)
                        {
                            var username = ClientCache.Instance.GetSessionUser(param.token);

                            if (!string.IsNullOrEmpty(username))
                            {
                                if (user != null)
                                {
                                    var workflowStates = this.WorkflowService.GetAllPossibleInitialStates(document);

                                    if (workflowStates != null && workflowStates.Count > 0)
                                    {
                                        document.WorkflowState = workflowStates[0].StateName;
                                    }

                                    document.WorkflowStateDate = DateTime.Now.ToUniversalTime();

                                    var context = new WorkflowContextBase()
                                    {
                                        Content = document,
                                        User = new UserPrincipal(user),
                                        Comments = new CultureString("es-ES", "Nuevo documento desde webservice")
                                    };

                                    WorkflowService.OnCreateItemWithWorkflow(document, context);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //Código para capturar excepción
                        return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message.ToString());
                    }
                }
                else
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.MissingDocumentTitle);
                }

                return new XmlRpcResult<string>() { errormsg = "", exitvalue = codeDoc, guidvalue = guidDoc };

            }
            catch (Exception e)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, e.Message.ToString());
            }

        }

        /// <summary>
        /// Esta funcion sube anexos secundarios a un documento.
        /// </summary>
        /// <param name="token">Token de autenticacion que genera la funcion "IniciaSesion"</param>
        /// <param name="codigo">Codigo del documento secundario</param>
        /// <param name="nombre">nombre del documento secundario</param>
        /// <param name="descripcion">Descripcion del documento secundario</param>
        /// <param name="fileBase64">Archivo convertido en Base64</param>
        /// <param name="updatemode">Modo en que se va a subir el documento secundario</param>
        /// <returns></returns>
        [AcceptVerbs("POST")]
        public XmlRpcResult<int> AnexarArchivo(AnnexFileFormData param)
        {
            try
            {
                byte[] fileBytearray = Convert.FromBase64String(param.fileBase64);
                string extension = string.Empty;

                // Validacion de ficheros pdf y Word entrados por Ws Soap
                if (fileBytearray.Length >= 4)
                {

                    if (fileBytearray[0] == 0x25 && fileBytearray[1] == 0x50 && fileBytearray[2] == 0x44 && fileBytearray[3] == 0x46)
                    {
                        extension = ".pdf";
                    }
                    else if (IsDocx(fileBytearray))
                    {
                        extension = ".docx";
                    }


                    switch (extension.ToLower())
                    {
                        case ".pdf":
                            using (var stream = new MemoryStream(fileBytearray))
                            {
                                PdfReader pdfReader = new PdfReader(stream);
                                // Leer propiedades
                                int numberOfPages = pdfReader.NumberOfPages;
                                string author = pdfReader.Info.ContainsKey("Author") ? pdfReader.Info["Author"] : "Desconocido";
                                pdfReader.Close();

                            }

                            break;
                        case ".docx":
                            int numeroPaginas = 0;
                            using (var stream = new MemoryStream(fileBytearray))
                            {
                                // Abrir documento Word desde stream
                                WordDocument wordDocx = new WordDocument(stream, Syncfusion.DocIO.FormatType.Docx);
                                // Convertir a PDF
                                DocToPDFConverter converter = new DocToPDFConverter();
                                Syncfusion.Pdf.PdfDocument pdfDoc = converter.ConvertToPDF(wordDocx);
                                // Contar páginas
                                numeroPaginas = pdfDoc.Pages.Count;
                                // Cerrar documentos
                                pdfDoc.Close();
                                wordDocx.Close();
                            }
                            break;

                    }
                }
            }
            catch (Exception e)
            {
                return new XmlRpcResult<int>
                {
                    exitvalue = 1,
                    errormsg = "No se ha podido crear el documento, posible archivo corrupto " + e.Message
                };
            }

            string codigo = param.codigo;
            string nombre = param.nombre;
            string descripcion = param.descripcion;
            string updatemode = param.updatemode;
            //validacion de parametro updatemodel
            if (!updatemode.IsNullOrEmpty() && !updatemode.Equals("update"))
            {
                if (!updatemode.Equals("onlyreplace"))
                    return new XmlRpcResult<int>
                    {
                        exitvalue = 1,
                        errormsg = "El parametro updatemode solo admite \"update\" y \"onlyreplace\" en su contenido"
                    };
            }

            // Validate required params
            var result = AnexarArchivoValidate(param.token, param.codigo);

            if (!string.IsNullOrEmpty(result.errormsg))
            {
                return result;
            }

            try
            {
                // Open DbSession
                DbSession.OpenDbSession();

                // Validate user access
                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(param.token), new[] { "Document_Edit" }))
                {
                    return ErrorMessage((int)ErrorCodes.InvalidPermissions, string.Format(ApiCommonErrors.InvalidPermissions, "modificar documentos"));
                }

                // Get code and version
                var version = string.Empty;

                if (param.codigo.Contains("#version"))
                {
                    var codeVersion = param.codigo.Replace("version", "").Split('#');
                    codigo = codeVersion[0];
                    version = codeVersion[1];
                }

                // Validate empty code
                if (string.IsNullOrEmpty(codigo))
                {
                    return ErrorMessage((int)ErrorCodes.MissingDocumentCode, ApiCommonErrors.MissingDocumentCode);
                }

                // GetDocument
                var document = GetDocument(codigo, version);

                // Validate null Document
                if (document == null)
                {
                    return ErrorMessage((int)ErrorCodes.DocumentNotFound, string.Format(ApiCommonErrors.DocumentNotFound, codigo));
                }

                // Validate lockedDocument
                if (document.IsLocked)
                {
                    return ErrorMessage((int)ErrorCodes.LockedDocument, ApiCommonErrors.LockedDocumentError);
                }

                // Limpiamos caracteres inválidos
                nombre = nombre.SanitizeFileName();
                var stream = new MemoryStream(Convert.FromBase64String(param.fileBase64));

                // Validación del fichero
                var fileValidateResult = FileValidate(stream, nombre);

                if (!string.IsNullOrEmpty(fileValidateResult.errormsg))
                {
                    return fileValidateResult;
                }

                // NewFile
                var extension = Path.GetExtension(nombre);
                nombre = nombre.Length > 100 ? nombre.Substring(0, 100) + extension : nombre;
                var file = NewFile(nombre, stream, descripcion, document);

                var setAsSecundaryAnnex = false;
                var guid = Guid.Empty;
                
                if (updatemode.IsNullOrEmpty())
                {
                    if (document.MainFile != null)
                    {
                        guid = Guid.NewGuid();
                        file.Path = string.Format("{0}_{1}_{2}", guid, document.Id, nombre);
                        file.AuthorName = UserService.GetUser(ClientCache.Instance.GetSessionUser(param.token)).Name;
                        //Siempre mueve a secundario cuando el principal esta lleno
                        setAsSecundaryAnnex = true;
                    }
                }
                else
                {
                    guid = Guid.NewGuid();
                    file.Path = string.Format("{0}_{1}_{2}", guid, document.Id, nombre);
                }


                // Guardamos fichero físico
                var savedPhisicalFileResult = SavePhysicalFile(stream, file);

                if (!string.IsNullOrEmpty(savedPhisicalFileResult.errormsg))
                {
                    return savedPhisicalFileResult;
                }

                // Guardadmos fichero lógico
                ContentService.SaveFile(file, false);
                file.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(file);
                if (!updatemode.IsNullOrEmpty())
                {
                    switch (updatemode)
                    {
                        case "update":

                            if (document.IsRecord && document.MainFile != null)
                            {
                                var userName = string.Empty;
                                try
                                {
                                    userName = ClientCache.Instance.GetSessionUser(param.token);
                                }
                                catch (InvalidCredentialException ex)
                                {
                                    ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
                                }

                                file.AuthorName = userName;
                                file.Parent = document;
                                document.AddChildren(file);
                                ContentService.SaveFile(file, true, true);
                                return new XmlRpcResult<int> { exitvalue = 1, errormsg = "El documento es record, por lo tanto, el arhivo se guardo como anexo secundario" };
                            }
                            document.AddChildren(document.MainFile);
                            SetMainAnnex(param.token, document, file);
                            break;
                        case "onlyreplace":
                            if (document.IsRecord)
                            {
                                return new XmlRpcResult<int> { exitvalue = 1, errormsg = "El documento que intento sustituir es record, por lo tanto, el arhivo no se ha subido" };
                            }
                            SetMainAnnex(param.token, document, file, true);
                            break;
                    }
                }
                else
                {
                    // Si es el 1er anexo será el principal
                    if (document.MainFile == null)
                    {
                        SetMainAnnex(param.token, document, file);
                    }

                    // Asigna como anexo secundario para records
                    if (setAsSecundaryAnnex)
                    {
                        document.AddChildren(file);
                        DocumentService.CountPagesAnnexesSecondary(document, file, true);
                        DocumentService.SaveDocument(document, true);
                    }
                }

                // Guardamos fichero lógico de nuevo (sino no se heredan los permisos del padre)
                ContentService.SaveFile(file, true);

                if (updatemode.IsNullOrEmpty() && setAsSecundaryAnnex)
                {
                    return new XmlRpcResult<int> { exitvalue = 1, errormsg = "El anexo secundario ha sido cargado con exito." };
                }

                return new XmlRpcResult<int> { exitvalue = 0, errormsg = string.Empty };

            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        bool IsDocx(byte[] fileBytes)
        {
            try
            {
                using (var stream = new MemoryStream(fileBytes))
                {
                    using (var doc = new WordDocument(stream, Syncfusion.DocIO.FormatType.Docx))
                    {
                        return true; // Se abrió como Word, es un DOCX válido
                    }
                }
            }
            catch
            {
                return false; // No se puede abrir como Word → no es DOCX
            }
        }


        /// <summary>
        /// Establece el modo de alta. Los valores admitidos actualmente son "input", "output" o en blanco
        /// para el modo normal por defecto.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="mode">El código del modo de alta.</param>
        /// <returns>0 si se usa un modo correcto, -2 si el modo no es válido y -1 si no se está en modo alta de documento.</returns>
        [AcceptVerbs("POST")]
        public XmlRpcResult<int> SetMode(string token, string mode)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage((int)ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession);
            }

            if (ClientCache.Instance.GetSessionLevel(token) != ClientCache.AccessLevel.Create)
            {
                return ErrorMessage((int)ErrorCodes.InvalidLevelAccess, ApiCommonErrors.InvalidLevelAccess);
            }

            if (mode != "input" && mode != "output" && mode != "normal" && !string.IsNullOrEmpty(mode))
            {
                return ErrorMessage((int)ErrorCodes.InvalidDocumentMode, ApiCommonErrors.InvalidDocumentMode);
            }

            ClientCache.Instance.AddValue(token, CommonApi.ModeKey, mode);

            return new XmlRpcResult<int> { exitvalue = 0, errormsg = string.Empty };
        }

        /// <summary>
        /// Esta funcion verifica que el es estado del token
        /// </summary>
        /// <param name="token">Token de autenticacion que genera la funcion "IniciaSesion"</param>
        /// <returns></returns>
        [AcceptVerbs("POST")]
        public XmlRpcResult<int> IsValidSession(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return CommonApi.XmlRpcResult((int)ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession + " " + ex.Message.ToString());
            }

            return new XmlRpcResult<int> { exitvalue = 1, errormsg = string.Empty };
        }

        public XmlRpcResult<string> UploadPendingDocumentCode(UploadPendingDocumentCodeFormData param)
        {
            try
            {
                try
                {
                    ClientCache.Instance.ValidateSession(param.token);
                }
                catch (InvalidCredentialException ex)
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
                }

                if (string.IsNullOrEmpty(param.codigoDocument))
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode, $"Parámetro codigoDocument vacío");
                }

                if (!param.codigoDocument.Contains("pending"))
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode, $"El código del documento no está pendiente por asignar");
                }

                DbSession.OpenDbSession();

                var doc = DocumentService.GetActiveDocumentVersionByCode(param.codigoDocument);

                if (doc == null)
                    return ErrorMessage(CommonApi.DefaultErrorCode, $"No se encontró documento con el código: {param.codigoDocument}");

                var newCode = DocumentService.GenerateDocumentCode(doc.EntityType, doc.Folder, doc.Mode, true);

                if (string.IsNullOrEmpty(newCode))
                    return ErrorMessage(CommonApi.DefaultErrorCode, "No está configurado el generador de código en esta instalación");

                doc.Code = newCode;


                SetRegistryCaptureValues(doc, DocumentCaptureMetadata.FormNewCode, doc.Code);
                DocumentService.SaveDocument(doc, false);

                DbSession.CloseDbSession();

                return new XmlRpcResult<string> { exitvalue = doc.Code, guidvalue = doc.Id, errormsg = $"" };
            }
            catch (Exception ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }
        }

        private void SetRegistryCaptureValues(Domain.Document document, string deviceCode, string previousDocumentCode)
        {
            // Código del documento antes del registro
            var registryPreviousCodeFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.RegistryPreviousCode);
            if (registryPreviousCodeFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.RegistryPreviousCode);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = previousDocumentCode });
                }
            }
            else
            {
                registryPreviousCodeFieldValue.Value = previousDocumentCode;
            }

        }

        public XmlRpcResult<string> CreateAnnexesInServer(AnnexesInServerFormData param)
        {

            DbSession.OpenDbSession();

            try
            {
                try
                {
                    ClientCache.Instance.ValidateSession(param.token);
                }
                catch (InvalidCredentialException ex)
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
                }

                string initialRootExternal = ConfigurationManager.AppSettings["PathInitAnnexesMetadataExternalDoc"];
                string BasePath = ConfigurationManager.AppSettings["RootAnnexesMetadataExternal"];
                Domain.Document doc = GetDocument(param.codigo);
                string userName = ClientCache.Instance.GetSessionUser(param.token);
                Field field = CustomFieldService.GetField("fileExplorer");

                var result = ContentService.GetContent(doc.Id);

                var elFinderUrl = field.MinValue.ToString().Split('|')[0];


                if (string.IsNullOrEmpty(initialRootExternal))
                {
                    return new XmlRpcResult<string> { exitvalue = "0", errormsg = $"No existe la llave en el archivo de configuracion PathInitAnnexesMetadataExternal" };
                }

                if (string.IsNullOrEmpty(BasePath))
                {
                    return new XmlRpcResult<string> { exitvalue = "0", errormsg = $"No existe la llave en el archivo de configuracion RootAnnexesMetadataExternal" };
                }


                if (field == null)
                {
                    return new XmlRpcResult<string> { exitvalue = "", errormsg = $"No existe el metadato de multimedia con codigo fileExplorer" };

                }

                var _minValue = field.MinValue;

                var route = GetPosition(_minValue, 1);
                if (string.IsNullOrEmpty(route))
                {

                    return new XmlRpcResult<string> { exitvalue = "", errormsg = $" Ruta no encontrada, error Route." };

                }

                var sectionsRoute = route.Replace('\\', '/').Split('/');
                string routeString = "";
                DateTime fechaActual = DateTime.Now;
                INode parentCaseFolder;
                string[] n;

                foreach (var subfolder in sectionsRoute)
                {
                    if (string.IsNullOrEmpty(subfolder)) continue;
                    var tempKeywordArray = Regex.Matches(subfolder, @"\[(.*?)\]").OfType<Match>().Select(m => m.Groups[0].Value).ToArray();
                    if (tempKeywordArray.Length == 0)
                    {
                        tempKeywordArray = new String[] { subfolder };
                    }
                    var tempRouteString = subfolder;
                    foreach (string tempKeyword in tempKeywordArray)
                    {
                        switch (tempKeyword)
                        {
                            case "[Year]":
                                tempRouteString = tempRouteString.Replace(tempKeyword, fechaActual.Year.ToString());
                                break;
                            case "[Month]":
                                tempRouteString = tempRouteString.Replace(tempKeyword, string.Format("{0:00}", fechaActual.Month));
                                break;
                            case "[CasefolderCode]":
                                parentCaseFolder = doc.Parent;
                                if (((CaseFolder)parentCaseFolder).EntityDiscriminator != "caseFolder")
                                {
                                    tempRouteString = tempRouteString.Replace(tempKeyword, ((CaseFolder)parentCaseFolder).Id.ToString());
                                }
                                break;
                            case "[CasefolderName]":
                                parentCaseFolder = doc.Parent;
                                if (((CaseFolder)parentCaseFolder).EntityDiscriminator != "caseFolder")
                                {
                                    tempRouteString = tempRouteString.Replace(tempKeyword, ((CaseFolder)parentCaseFolder).Name.ToString());
                                }
                                break;
                            case "[EntityCode]":
                                tempRouteString = tempRouteString.Replace(tempKeyword, doc.Id.ToString());
                                break;
                            case "[EntityName]":
                                tempRouteString = tempRouteString.Replace(tempKeyword, doc.Name.ToString());
                                break;
                            case var str:
                                if (str.Contains("ParentFolderCode"))
                                {
                                    n = (Regex.Match(str, @"\d+,\d+").Value).Split(',');
                                    var parentFolder = doc.Parent;
                                    while (parentFolder != null && ((Folder)parentFolder).EntityDiscriminator != "folder")
                                    {
                                        parentFolder = parentFolder.Parent;
                                    }
                                    string codeParent = ((Folder)parentFolder).Code;
                                    tempRouteString = tempRouteString.Replace(str, codeParent.Substring(int.Parse(n[0]), int.Parse(n[1])));
                                }
                                break;
                        }
                    }

                    routeString += tempRouteString + "/";
                    routeString = routeString.Replace("\"", "/").Replace("\\", "/");
                }

                string root = Path.Combine(initialRootExternal, routeString);

                if (!Directory.Exists(root))
                {
                    Directory.CreateDirectory(root);

                    DateTime currentTime = DateTime.Now;
                    string time = ((long)(currentTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds).ToString();

                    var elfinder = GetApi(elFinderUrl.Replace("iframeElfinder.html", "php/connector.minimal.php"), Encode($"{BasePath}{routeString}"));

                    List<Dictionary<string, object>> record = new List<Dictionary<string, object>>();
                    JObject jsonNew = JObject.Parse(elfinder);

                    /*var infoRecord = new Dictionary<string, object>
                    {
                        { "date",time },
                        { "user",userName },
                        { "noDir","1" },
                        { "noFile",param.fileCount },
                        { "isClose", "true" }
                    };*/

                    string info = $"date:'{time}',user:'{userName}',noDir:'1',noFile:'{param.fileCount}',size:'{param.folderSize}',isClose:true";
                    string infoRecord = "{" + info + "}";
                    foreach (var item in jsonNew)
                    {
                        if (item.Key.ToString() == "cwd")
                        {
                            var obj = new Dictionary<string, object>()
                            {
                                { "hash", (string)item.Value["hash"] },
                                { "ts", (string)item.Value["ts"] },
                                { "size", (string)item.Value["size"] },
                                { "isroot", (string)jsonNew[item.Key]["isroot"] }
                            };
                            record.Add(obj);
                        }
                    }

                    var value = new Dictionary<string, object>
                    {
                        { "Author", userName },
                        { "DateCreation", DateTime.Now.ToUniversalTime() },
                        { "Name", $"Ruta {routeString} en webService" },
                        { "Path",routeString },
                        { "Record", $"{JsonConvert.SerializeObject(record)}" },
                        { "InfoRecord", infoRecord },
                        { "HashYes", true}

                    };

                    var valueField = ObjectToJson(value);

                    doc.SetFieldValue(field, valueField);

                    return new XmlRpcResult<string> { exitvalue = routeString, errormsg = string.Empty };
                }
            }
            catch (Exception e)
            {
                return new XmlRpcResult<string> { exitvalue = "", errormsg = e.Message };
            }

            DbSession.CloseDbSession();

            return new XmlRpcResult<string> { exitvalue = "", errormsg = "Ha ocurrido un error" };
        }
        public XmlRpcResult<bool> DoWorkflowAction(WorkFlowFormData param)
        {
            try
            {
                try
                {
                    ClientCache.Instance.ValidateSession(param.token);
                }
                catch (InvalidCredentialException ex)
                {
                    return CommonApi.XmlRpcResult(false, ApiCommonErrors.InvalidSession + " " + ex.Message.ToString());
                }

                DbSession.OpenDbSession();

                var user = UserService.GetUser(ClientCache.Instance.GetSessionUser(param.token));

                var principal = new UserPrincipal(user);

                var contentStatic = (StaticContent)DocumentService.GetDocument(ClientCache.Instance.GetSessionEntityCode(param.token)) ?? DocumentService.GetCaseFolder(ClientCache.Instance.GetSessionEntityCode(param.token));

                var content = (IWorkflableContent)contentStatic;

                if (content == null)
                    return ErrorMessage(false, string.Format(ApiCommonErrors.DocumentNotFound, param.action));

                if (param.action.Equals("[ResetWorkflow]"))
                {
                    DocumentService.ResetWorkflow(contentStatic, content.Id, principal);
                }
                else
                {
                    var transitions =
                        WorkflowService.GetWorkflowTransitions(principal, content, null)
                            .Where(x => new Regex(@"^" + param.action + "$").IsMatch(x.TransitionName))
                            .ToList();
                    if (transitions.Any())
                    {
                        var transitionsInfo = transitions.Where(x => !x.GuardFails);
                        if (transitionsInfo.Any())
                        {
                            var transitionInfo = transitionsInfo.First();
                            var context = new WorkflowContextBase(content.WorkflowState, transitionInfo.TransitionName,
                                principal)
                            {
                                Comments = new CultureString(Thread.CurrentThread.CurrentCulture.Name, string.Empty),
                                Content = content
                            };
                            var result = WorkflowService.ExecuteWorkflow(content, context);

                            if (!result.IsSuccess)
                            {
                                /* return ErrorMessage((int)ErrorCodes.NotExecutedAction,
                                     ApiCommonErrors.NotExecutedAction);*/

                                return new XmlRpcResult<bool> { exitvalue = false, errormsg = ApiCommonErrors.NotExecutedAction };
                            }
                        }
                        else
                        {
                            /* return ErrorMessage((int)ErrorCodes.GuardFailMessage,
                                 string.Format(ApiCommonErrors.GuardFailMessage, transitions.First().GuardFailMessage));*/

                            return new XmlRpcResult<bool> { exitvalue = false, errormsg = string.Format(ApiCommonErrors.GuardFailMessage, transitions.First().GuardFailMessage) };
                        }
                    }
                    else
                    {
                        /* return ErrorMessage((int)ErrorCodes.InvalidTransitionName,
                             string.Format(ApiCommonErrors.InvalidTransitionName, action));*/
                        return new XmlRpcResult<bool> { exitvalue = false, errormsg = string.Format(ApiCommonErrors.InvalidTransitionName, param.action) };
                    }
                }
                return new XmlRpcResult<bool>
                {
                    exitvalue = true,
                    errormsg = string.Empty
                };
            }
            catch (Exception ex)
            {
                /*return ErrorMessage((int)ErrorCodes.NotExecutedAction, ex.ToString());*/
                return new XmlRpcResult<bool> { exitvalue = false, errormsg = ex.ToString() };

            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public static string ObjectToJson(Dictionary<string, object> value)
        {
            var result = string.Empty;
            if (value != null)
            {
                var json = JsonConvert.SerializeObject(value);
                result = Encode(json);
            }

            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string Encode(string text)
        {
            byte[] mybyte = Encoding.UTF8.GetBytes(text);
            string returntext = Convert.ToBase64String(mybyte);
            return returntext;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="pos"></param>
        /// <returns></returns>
        private string GetPosition(string value, int pos)
        {
            return value.Split('|').Length > pos ? value.Split('|')[pos] : "";
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [AcceptVerbs("POST")]
        public XmlRpcResult<object> GetML(GetMLFormData param)
        {
            try
            {
                ClientCache.Instance.ValidateSession(param.token);
            }
            catch (InvalidCredentialException ex)
            {
                return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = ex.Message };
            }

            var masterList = new MasterList();
            List<object> result = new List<object>();
            masterList = CustomFieldService.GetMasterList(param.code);

            string errorMessage = string.Empty;
            var masterListChildrens = masterList.ListElements;

            if (masterListChildrens.Count() > 0)
            {
                foreach (var children in masterListChildrens)
                {
                    result.Add(new { id = children.Id.ToString(), code = children.Code.ToString(), name = children.Value.ToString() });
                }
            }
            else
            {
                errorMessage = "No se encuentra datos en la búsqueda dada. Se sugiere revisar sus listas maestras";
            }

            return new XmlRpcResult<object>
            {
                exitvalue = (result != null) ? result : null,
                errormsg = errorMessage
            };
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="urlBase"></param>
        /// <param name="path"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        private string GetApi(string urlBase, string path, bool size = false)
        {
            var client = new WebClient();


            var command = "cmd=open&target=1&init=1&tree=1";
            if (size)
            {
                command = "cmd=size&targets[0]=l1_Lw";
            }

            string url = $"{urlBase}?d={path}&{command}";
            string result = client.DownloadString(url);
            client.Dispose();
            return result;
        }
        [AcceptVerbs("POST")]
        public XmlRpcResult<object> GetAnnexAndMetadataInfo(MultimediaInfo param)
        {
            try
            {
                ClientCache.Instance.ValidateSession(param.token);
            }
            catch (InvalidCredentialException ex)
            {
                return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = ex.Message };
            }

            if (param.code == null)
            {
                return new XmlRpcResult<object>
                {
                    exitvalue = "",
                    errormsg = "    Solo se pueden consultar documentos publicos"
                };
            }

            Encryption Encryted = new Encryption();
            bool.TryParse(param.isEncrypted, out bool isvalid);
            string code = isvalid ? Encryted.Decrypt(param.code, 128) : param.code;

            //dynamic result2 = new object();
            if (code == null)
            {
                return new XmlRpcResult<object>
                {
                    exitvalue = ApiCommonErrors.DocumentNotFound,
                    errormsg = "no existe documento con este codigo"
                };
            }
            var document = DocumentService.GetDocument(code);
            if (document == null)
            {
                return new XmlRpcResult<object>
                {
                    exitvalue = ApiCommonErrors.DocumentNotFound,
                    errormsg = "no existe documento con este codigo"
                };
            }
            ResultDetailsDocument result = getAnnexesDatails(document, param.metadataValues);
            if (document.Mode == DocumentRegistryMode.In)
            {
                if (!string.IsNullOrEmpty(document.RiskLevelInformation) && document.RiskLevelInformation != "100")
                {
                    return new XmlRpcResult<object>
                    {
                        exitvalue = "",
                        errormsg = "Solo se pueden consultar documentos publicos"
                    };
                }
            }

            result.id = document.Id.ToString();
            result.service = "GetAnnexAndMetadataInfo";
            result.name = document.Name;
            result.entityType = document.EntityType.Code;
            result.entityTypeName = document.EntityType.Name.SingleString;
            result.Historical = GetHistoricalByDocument(document);
            result.code = document.Code;

            FieldValue fieldValue = document.GetFieldValue("Doc.DatosRetDisp.Ofiprod");
            result.date = document.DateCreated.AddHours(-5).ToString();
            Organization organization = null;
            if (!string.IsNullOrEmpty(fieldValue?.RawValue) && Guid.TryParse(fieldValue.RawValue, out Guid guid))
            {
                organization = UserService.GetOrganization(guid);
            }
            result.dependenceName = organization != null ? organization.Name : "";
            var state = GetStateByXml(document.Code);
            result.state = state.Response.exitvalue.ToString();
            //validamos si el Abox tiene el metadato contact, de no contenerlo nos vamos por organizaciones. 
            FieldValue searchMetadataContent = document.FieldValues.Where(x => x.Field.Code == "Doc.DatosRegSalida.OrganizExt").FirstOrDefault(); 
            if (searchMetadataContent != null && searchMetadataContent.Field.Type.ToString() ==  "ContactDataBaseLink")
            {
                //Aquí consultamos el nombre de los contactos, en caso de requerir otra propiedad se debe pedir por miror
                result.siteName = GetNameOfContact(document, "Doc.DestExt.CliPredio");//predio
                result.companyName = GetNameOfContact(document, "Doc.DestExt.Empresa");//empresa
                result.senderOfName = GetNameOfContact(document, "Doc.DatosRegSalida.OrganizExt");//remintente
            }
            else
            {
                //Aquí consultamos el nombre de la organizacion, en caso de requerir otra propiedad se debe pedir por miror
                result.siteName = GetNameOfOrganization(document, "Doc.Remitente.Remitente3");//informativo
                result.companyName = GetNameOfOrganization(document, "Doc.Remitente.Remitente");//peticionario
                result.senderOfName = GetNameOfOrganization(document, "Doc.Remitente.OrgRemitente");//remintente
            }
            return new XmlRpcResult<object>
            {
                exitvalue = result,
                errormsg = string.Empty
            };
        }

        /// <summary>
        /// Funcion para la busqueda de documentos
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [AcceptVerbs("POST")]
        public XmlRpcResult<object> SearchDocuments(SearchDocumentsParameters param)
        {
            try
            {
                ClientCache.Instance.ValidateSession(param.token);
            }
            catch (InvalidCredentialException ex)
            {
                return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = ex.Message };
            }

            if (param == null)
            {
                return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = "No hay documentos" };
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(param.token), new[] { "Document_View" }))
                {
                    return new XmlRpcResult<object> { exitvalue = ((int)ErrorCodes.InvalidPermissions).ToString(), errormsg = string.Format(ApiCommonErrors.InvalidPermissions, "consultar documentos") };
                }

                SearchDocumentsParameters objParameters = null;
                try
                {
                    objParameters = param;
                }
                catch (FormatException ex)
                {
                    return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = $"Error en el formato de los datos: {ex.Message}" };
                }
                catch (XmlException ex)
                {
                    return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = $"Error procesando el fichero xml: {ex.Message}" };

                }
                catch (InvalidOperationException ex)
                {
                    var exceptionMessage = ex.Message;

                    if (ex.InnerException.Message.StartsWith("Carácter no válido"))
                    {
                        exceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                    }
                    return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = $"Error procesando el fichero xml: {exceptionMessage}" };
                }

                if (objParameters == null)
                    return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = $"Empty" };

                #region ACTIVE DOCUMENT
                var documentsQuery = DocumentService.FindAllDocumentsQueryOver();

                if (!string.IsNullOrEmpty(objParameters.Id) &&  objParameters.Id != "string" && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (Guid.TryParse(objParameters.Id, out var guid))
                        return SearchDocumentResult(documentsQuery.Where(x => x.Id == guid).ReadOnly(), objParameters.Parameters);
                    return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = $"id: Formato invalido" };
                }

                if (!string.IsNullOrEmpty(objParameters.Code) && objParameters.Code != "string" && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (!string.IsNullOrEmpty(objParameters.Version) && objParameters.Version != "string")
                        return SearchDocumentResult(documentsQuery.Where(x => x.Code == objParameters.Code && x.VersionLabel == objParameters.Version).ReadOnly(), objParameters.Parameters);
                    return SearchDocumentResult(documentsQuery.Where(x => x.Code == objParameters.Code && x.IsActiveVersion).ReadOnly(), objParameters.Parameters);
                }

                if (!string.IsNullOrEmpty(objParameters.Version) && objParameters.Version != "string" && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    documentsQuery = documentsQuery.Where(x => x.VersionLabel == objParameters.Version);
                }

                if (!string.IsNullOrEmpty(objParameters.Author) && objParameters.Author != "string" && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    documentsQuery = documentsQuery.Where(x => x.Author == objParameters.Author);
                }

                if (!string.IsNullOrEmpty(objParameters.EntityType)  && objParameters.EntityType != "string" && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    EntityTypeBase entityType = null;
                    documentsQuery = documentsQuery.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(() => entityType.Code == objParameters.EntityType);
                }

                if (!string.IsNullOrEmpty(objParameters.Folder) && objParameters.Folder != "string" && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    Folder folder = new Folder();
                    folder = null;
                    documentsQuery = documentsQuery.Inner.JoinAlias(x => x.Parent, () => folder).Where(() => folder.Code == objParameters.Folder);
                }

                if (!string.IsNullOrEmpty(objParameters.FromCreatedDate) && objParameters.FromCreatedDate != "string" &&  objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (DateTime.TryParse(objParameters.FromCreatedDate, out var createdDateFrom))
                        documentsQuery = documentsQuery.Where(x => x.DateCreated >= createdDateFrom);
                    else
                        return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = "FromCreatedDate: Formato inválido" };
                }

                if (!string.IsNullOrEmpty(objParameters.ToCreatedDate)  && objParameters.ToCreatedDate != "string" && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (DateTime.TryParse(objParameters.ToCreatedDate, out var createdDateTo))
                        documentsQuery = documentsQuery.Where(x => x.DateCreated <= createdDateTo);
                    else
                        return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = "ToCreatedDate: Formato inválido" };
                }

                if (!string.IsNullOrEmpty(objParameters.Keywords) && objParameters.Keywords != "string" && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    Keyword keyword = new Keyword();
                    keyword = null;
                    var keywords = objParameters.Keywords.Split(',');
                    documentsQuery = documentsQuery.Inner.JoinAlias(x => x.Keywords, () => keyword).WhereRestrictionOn(() => keyword.Code).IsIn(keywords);
                }

                if (objParameters.metadataValues != null && objParameters.metadataValues.Any() && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    foreach (var metadataValue in objParameters.metadataValues)
                    {
                        if (CustomFieldService.GetField(metadataValue.metadataCode) != null)
                        {
                            var field = CustomFieldService.GetField(metadataValue.metadataCode);

                            var topicSubQuery = QueryOver.Of<FieldValue>()
                                .Where(x => x.Field.Id == field.Id && x.RawValue == metadataValue.metadataValue).Select(
                                    Projections.SqlProjection("contentId", new[] { "contentId" },
                                        new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                                );
                            documentsQuery = documentsQuery.WithSubquery.WhereProperty(x => x.Id).In(topicSubQuery);

                        }
                    }
                }

                #endregion

                if (objParameters.Parameters == null) objParameters.Parameters = new Parameters() { MetadataCodesToShow = "", PageNumber = "1", PageSize = "50", State = null };

                if (objParameters.Parameters.State?.ToLower() == "activo")
                {
                    return SearchDocumentResult(documentsQuery.Where(x => x.IsActiveVersion).ReadOnly(), objParameters.Parameters);
                }

                //Aquí se comprueba si el tamaño de la paginación se cubre con los documentos activos y no se hace la busqueda de los documentos inactivos.
                if (objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (!int.TryParse(objParameters.Parameters.PageNumber, out var pageNumber)) pageNumber = 1;
                    if (!int.TryParse(objParameters.Parameters.PageSize, out var pageSize)) pageSize = 50;

                    var resultCount = documentsQuery.Where(x => x.IsActiveVersion).ReadOnly().Skip((pageNumber - 1) * pageSize).Take(pageSize).RowCount();

                    if (resultCount == pageSize)
                    {
                        return SearchDocumentResult(documentsQuery.ReadOnly(), objParameters.Parameters);
                    }
                }

                #region INACTIVE DOCUMENT
                var inactiveDocuments = CompressService.FindAllDocumentsCompressed();

                if (!string.IsNullOrEmpty(objParameters.Id) && objParameters.Id != "string" && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    if (Guid.TryParse(objParameters.Id, out var guid))
                        return SearchDocumentResult(null, inactiveDocuments.Where(x => x.AboxId == guid), objParameters.Parameters);
                    return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = "id: Formato invalido" };
                }

                if (!string.IsNullOrEmpty(objParameters.Code) && objParameters.Code != "string" && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    return SearchDocumentResult(null, inactiveDocuments.Where(x => x.Code == objParameters.Code), objParameters.Parameters);
                }

                if (!string.IsNullOrEmpty(objParameters.Author) && objParameters.Author != "string" && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    inactiveDocuments = inactiveDocuments.Where(x => x.Author == objParameters.Author);
                }

                if (!string.IsNullOrEmpty(objParameters.EntityType) && objParameters.EntityType != "string" && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    inactiveDocuments = inactiveDocuments.Where(x => x.DocumentTypeCompressed.Code == objParameters.EntityType);
                }

                if (!string.IsNullOrEmpty(objParameters.Folder) && objParameters.Folder != "string" && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    inactiveDocuments = inactiveDocuments.Where(x => x.FolderCompressed.Code == objParameters.Folder);
                }

                if (!string.IsNullOrEmpty(objParameters.FromCreatedDate) && objParameters.FromCreatedDate != "string" && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    if (DateTime.TryParse(objParameters.FromCreatedDate, out var createdDateFrom))
                        inactiveDocuments = inactiveDocuments.Where(x => x.DateCreated >= createdDateFrom);
                    else
                        return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = "FromCreatedDate: Formato inválido" };
                }

                if (!string.IsNullOrEmpty(objParameters.ToCreatedDate) && objParameters.ToCreatedDate != "string" && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    if (DateTime.TryParse(objParameters.ToCreatedDate, out var createdDateTo))
                        inactiveDocuments = inactiveDocuments.Where(x => x.DateCreated <= createdDateTo);
                    else
                        return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = "ToCreatedDate: Formato inválido" };
                }

                if (objParameters.metadataValues != null && objParameters.metadataValues.Any() && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    foreach (var metadataValue in objParameters.metadataValues)
                    {
                        if (metadataValue.metadataCode == "string") continue;
                        inactiveDocuments = inactiveDocuments.Where(d => d.DocumentFieldValuesCompressed.Any(f => f.FieldCompressed.Code == metadataValue.metadataCode && f.RawValue == metadataValue.metadataValue));
                    }
                }

                if (objParameters.Parameters?.State?.ToLower() == "inactivo")
                {
                    return SearchDocumentResult(null, inactiveDocuments, objParameters.Parameters);
                }

                #endregion

                return SearchDocumentResult(documentsQuery.ReadOnly(), inactiveDocuments, objParameters.Parameters);
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        private XmlRpcResult<object> SearchDocumentResult(IQueryOver<Domain.Document> documents, Parameters parameters)
        {
            if (parameters == null) parameters = new Parameters() { MetadataCodesToShow = "", PageNumber = "1", PageSize = "50" };

            if (!int.TryParse(parameters.PageNumber, out var pageNumber)) pageNumber = 1;
            if (!int.TryParse(parameters.PageSize, out var pageSize)) pageSize = 50;

            var documentsSerialized = SerializableDocumentList.BuildFromDocumentList(documents.Skip((pageNumber - 1) * pageSize).Take(pageSize).List(), parameters.MetadataCodesToShow);

            if (documentsSerialized == null)
            {
                return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = $"Empty" };
            }

            string xmlString = CommonApi.Serialize(documentsSerialized);
            var listDocs = ExtractDocuments(xmlString);


            return new XmlRpcResult<object> { exitvalue = listDocs, errormsg = "No errors, total found: " + documents.RowCount() };
        }

        public List<Dictionary<string, object>> ExtractDocuments(string xmlString)
        {
            var documentList = new List<Dictionary<string, object>>();

            var xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;
            xmlDoc.LoadXml(xmlString);

            foreach (XmlNode documentNode in xmlDoc.SelectNodes("//Documents"))
            {
                var document = new Dictionary<string, object>();

                foreach (XmlNode childNode in documentNode.ChildNodes)
                {
                    if (childNode.Name == "mainAnnex" || childNode.Name == "relations" || childNode.Name == "metadataValues")
                    {
                        document[childNode.Name] = CombineChilds(childNode);
                    }
                    else if (childNode.Name == "annexes")
                    {
                        document[childNode.Name] = ExtractAnnexes(childNode);
                    }
                    else if (childNode.Name == "versions")
                    {
                        document[childNode.Name] = ExtractVersions(childNode);
                    }
                    else
                    {
                        document[childNode.Name] = childNode.InnerText;
                    }
                }

                documentList.Add(document);
            }

            return documentList;
        }

        private List<Dictionary<string, string>> CombineChilds(XmlNode childNode)
        {
            var childDetails = new List<Dictionary<string, string>>();

            var childDict = new Dictionary<string, string>();

            foreach (XmlNode nodeChild in childNode.ChildNodes)
            {
                childDict[nodeChild.Name] = nodeChild.InnerText;
            }

            childDetails.Add(childDict);
            return childDetails;
        }

        private List<Dictionary<string, string>> ExtractAnnexes(XmlNode annexesNode)
        {
            var annexList = new List<Dictionary<string, string>>();

            foreach (XmlNode annexNode in annexesNode.SelectNodes("annex"))
            {
                var annexDetails = new Dictionary<string, string>();

                foreach (XmlNode annexChildNode in annexNode.ChildNodes)
                {
                    annexDetails[annexChildNode.Name] = annexChildNode.InnerText;
                }

                annexList.Add(annexDetails);
            }

            return annexList;
        }

        private List<Dictionary<string, string>> ExtractVersions(XmlNode versionsNode)
        {
            var versionList = new List<Dictionary<string, string>>();

            foreach (XmlNode versionNode in versionsNode.SelectNodes("version"))
            {
                var versionDetails = new Dictionary<string, string>();

                foreach (XmlNode versionChildNode in versionNode.ChildNodes)
                {
                    versionDetails[versionChildNode.Name] = versionChildNode.InnerText;
                }

                versionList.Add(versionDetails);
            }

            return versionList;
        }


        private XmlRpcResult<object> SearchDocumentResult(IQueryOver<Domain.Document> activeDocuments, IQueryable<DocumentCompressed> inactiveDocuments, Parameters parameters)
        {
            if (parameters == null) parameters = new Parameters() { MetadataCodesToShow = "", PageNumber = "1", PageSize = "50" };

            if (!int.TryParse(parameters.PageNumber, out var pageNumber)) pageNumber = 1;
            if (!int.TryParse(parameters.PageSize, out var pageSize)) pageSize = 50;

            SerializableDocumentList documentsSerialized = null;
            var totalDocs = 0;

            if (activeDocuments != null)
            {
                var actives = activeDocuments.Skip((pageNumber - 1) * pageSize).Take(pageSize).List();

                var skipInactivo = 0;
                int takeInactivo;

                if (actives.Count > 0)
                {
                    takeInactivo = pageSize - actives.Count;
                }
                else
                {
                    skipInactivo = ((pageNumber - 1) * pageSize) - activeDocuments.RowCount();
                    takeInactivo = pageSize;
                }

                var inactives = inactiveDocuments.Skip(skipInactivo).Take(takeInactivo);

                totalDocs += activeDocuments.RowCount() + inactiveDocuments.Count();

                documentsSerialized = SerializableDocumentList.BuildFromDocumentList(actives, inactives, parameters.MetadataCodesToShow);
            }
            else
            {
                totalDocs += inactiveDocuments.Count();
                var inactives = inactiveDocuments.Skip((pageNumber - 1) * pageSize).Take(pageSize);

                documentsSerialized = SerializableDocumentList.BuildFromDocumentList(null, inactives, parameters.MetadataCodesToShow);
            }

            if (documentsSerialized == null)
            {
                return new XmlRpcResult<object> { exitvalue = CommonApi.DefaultErrorCode, errormsg = $"Empty" };
            }

            string xmlString = CommonApi.Serialize(documentsSerialized);
            var listDocs = ExtractDocuments(xmlString);

            return new XmlRpcResult<object> { exitvalue = listDocs, errormsg = "No errors, total found: " + totalDocs };
        }


        private string AttachmentSizeScale(decimal BodyLength)
        {
            var size = BodyLength;
            var sizeKb = size / 1024;
            var sizeMb = sizeKb / 1024;
            return (sizeMb > 1.0m) ? sizeMb.ToString("#,##0.0Mb") : ((sizeKb > 1.0m) ? sizeKb.ToString("#,##0.0Kb") : size.ToString("#,##0B"));
        }


        private List<DetailsHistoricalResult> GetHistoricalByDocument(Domain.Document document)
        {
            var logs = WorkflowService.FindWorkflowLogs(document);

            List<Core.Application.WorkflowLog> listLog = logs.ToList();
            List<DetailsHistoricalResult> DetailsHistoricalResultList = new List<DetailsHistoricalResult>();
            Dictionary<string, string> Orgdictionary = new Dictionary<string, string>();
            foreach (var itemLog in listLog)
            {
                string valueMetadataOrg = String.Empty;
                var itemHistorical = new DetailsHistoricalResult();
                if (Orgdictionary.ContainsKey(itemLog.UserName))
                {
                    var orgSplit = Orgdictionary[itemLog.UserName].Split(';');
                    itemHistorical.dependenceCode = orgSplit[0];
                    itemHistorical.dependenceName = orgSplit[1];
                }
                else
                {
                    User user = UserService.GetUser(itemLog.UserName);
                    if (user != null)
                    {
                        KeyValuePair<IProperty, IPropertyValue> fieldValuePair = user.Metadata.FirstOrDefault(x => x.Key.Code == "Usu.CodBandOfi");
                        if (fieldValuePair.Key != null)
                        {
                            FieldValue field = null;
                            field = fieldValuePair.Value as FieldValue;
                            //field;
                            valueMetadataOrg = fieldValuePair.Value.Value;
                        }
                    }

                    if (Guid.TryParse(valueMetadataOrg, out Guid resultGuid))
                    {
                        var organization = UserService.GetOrganization(resultGuid);
                        Orgdictionary[itemLog.UserName] = organization.Code +
                                                              ";" + organization.Name;
                        itemHistorical.dependenceName = organization.Name;
                        itemHistorical.dependenceCode = organization.Code;
                    }
                    else
                    {
                        itemHistorical.dependenceName = "";
                        itemHistorical.dependenceCode = "";
                        Orgdictionary[itemLog.UserName] = ";";
                    }
                }
                itemHistorical.User = itemLog.UserName;
                itemHistorical.Date = itemLog.DateState.ToString();
                itemHistorical.transaction = itemLog.CurrentState;
                itemHistorical.comentarios = itemLog.Comments.SingleString;
                DetailsHistoricalResultList.Add(itemHistorical);
            }

            return DetailsHistoricalResultList;
        }

        private ResultDetailsDocument getAnnexesDatails(Domain.Document document, MetadataValueMultimedia[] metadataValues)
        {
            List<DetailsAnnexes> detailsAnnexesList = new List<DetailsAnnexes>();
            List<DetailsMetadataResult> metadataList = new List<DetailsMetadataResult>();

            ResultDetailsDocument result = new ResultDetailsDocument();
            var mainFile = document.MainFile;
            if (mainFile != null)
            {
                DetailsAnnexes annexeMain = new DetailsAnnexes
                {
                    idFile = mainFile.Id.ToString(),
                    name = mainFile.Name,
                    size = mainFile.Size.ToString(),
                    MimeType = mainFile.MimeType,
                    isMainFile = true
                };
                detailsAnnexesList.Add(annexeMain);
            }


            //Anexos Del documento Llamado
            foreach (var file in document.Files)
            {

                DetailsAnnexes annexes = new DetailsAnnexes
                {
                    idFile = file.Id.ToString(),
                    name = file.Name,
                    size = file.Size.ToString(),
                    MimeType = file.MimeType,
                    isMainFile = false
                };
                detailsAnnexesList.Add(annexes);
            }

            if (metadataValues != null && metadataValues.Any())
            {
                foreach (var metadata in metadataValues)
                {
                    if (!string.IsNullOrEmpty(metadata.metadataCode))
                    {
                        var codesMetadata = metadata.metadataCode.Split(',');
                        foreach (var fieldCode in codesMetadata)
                        {
                            if (!string.IsNullOrEmpty(fieldCode))
                            {
                                FieldValue fieldV = document.GetFieldValue(fieldCode);
                                if (fieldV != null)
                                {
                                    if (fieldV.Field.Type.ToString().ToLower() ==  "mirrorfield")
                                    {
                                        var valueFieldMiror = fieldV.Field.ViewValue(null, fieldV.Value, document);
                                        DetailsMetadataResult metadatas = new DetailsMetadataResult
                                        {
                                            code = fieldV.Field.Code,
                                            value = valueFieldMiror != null ? valueFieldMiror.ToString() :string.Empty
                                        };
                                        metadataList.Add(metadatas);
                                    }
                                    else
                                    {
                                        DetailsMetadataResult metadatas = new DetailsMetadataResult
                                        {
                                            code = fieldV.Field.Code,
                                            value = fieldV.RawValue
                                        };
                                        metadataList.Add(metadatas);
                                    }
                                }
                                else
                                {
                                    DetailsMetadataResult metadatas = new DetailsMetadataResult
                                    {
                                        code = "Advertencia:",
                                        value = $"Verifique que el metadato: '{fieldCode}' exista en este documento."
                                    };
                                    metadataList.Add(metadatas);
                                }
                            }
                        }

                    }

                }
            }

            if (metadataList.Any())
                result.metadatas = metadataList;

            result.Files = detailsAnnexesList;
            return result;
        }

        private static XmlNode LoadConfXml(string dataXml)
        {
            if (string.IsNullOrEmpty(dataXml))
            {
                const string key = "StateService";
                var appSettings = ConfigurationManager.AppSettings;
                string fileName = ValidationXml(appSettings, key);

                try
                {
                    var xmlDocument = new XmlDocument();
                    xmlDocument.XmlResolver = null;
                    var xmlReaderSettings = new XmlReaderSettings();
                    xmlReaderSettings.IgnoreComments = true;
                    var xmlReader = XmlReader.Create(fileName, xmlReaderSettings);
                    xmlDocument.Load(xmlReader);
                    return xmlDocument["StateService"];
                }
                catch (XmlException xmlException)
                {
                    throw new XmlException("El archivo xml tiene inconsistencia");
                }
                catch (Exception exception)
                {
                    throw new XmlException(exception.Message);
                }
            }
            else
            {
                try
                {
                    var xmlDocument = new XmlDocument();
                    xmlDocument.XmlResolver = null;
                    var xmlReaderSettings = new XmlReaderSettings();
                    xmlReaderSettings.IgnoreComments = true;
                    xmlDocument.LoadXml(dataXml);
                    return xmlDocument["StateService"];
                }
                catch (XmlException xmlException)
                {
                    throw new XmlException("El archivo xml tiene inconsistencia");
                }
                catch (Exception exception)
                {
                    throw new XmlException(exception.Message);
                }
            }
        }

        private static string ValidationXml(System.Collections.Specialized.NameValueCollection appSettings, string key)
        {
            if (!appSettings.HasKeys())
            {
                throw new ConfigurationErrorsException("No existen entradas de configuración");
            }

            var keyvalues = appSettings.GetValues(key);
            if (keyvalues == null)
            {
                throw new ConfigurationErrorsException(string.Format("No existe una entrada de configuración en appSettings.config para la clave {0}", key));
            }

            var customSetting = keyvalues[0];
            if (customSetting == null)
            {
                throw new ConfigurationErrorsException(string.Format("No existe una entrada de configuración en appSettings.config para la clave {0}", key));
            }

            var isurlexternal = Regex.IsMatch(customSetting, @"\\\\[^\\]+");
            var fileName = isurlexternal ? customSetting : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, customSetting);
            if (!System.IO.File.Exists(fileName))
            {
                throw new FileNotFoundException("El fichero de configuración no existe en Config", fileName);
            }
            return fileName;
        }

        private IDictionary<string, string> LoadParametersContingency(string content, string dataXml)
        {
            XmlNode xmlStateService = LoadConfXml(dataXml);
            IDictionary<string, string> dictionary = new Dictionary<string, string>();
            if (xmlStateService != null)
            {
                if (xmlStateService[content] != null)
                {
                    string codefield = string.Empty;
                    string regex = string.Empty;
                    foreach (XmlAttribute xmlAttribute in xmlStateService[content].Attributes)
                    {
                        if (xmlAttribute.Name != null && xmlAttribute.Name == "codefield")
                        {
                            dictionary["codefield"] = xmlAttribute.Value;
                        }

                        if (xmlAttribute.Name != null && xmlAttribute.Name == "regex")
                        {
                            dictionary["regex"] = xmlAttribute.Value;
                        }
                    }
                    return dictionary;
                }
            }
            return dictionary;
        }

        private List<RuleState> LoadRulesStates(string content, string dataXml)
        {
            XmlNode xmlStateService = LoadConfXml(dataXml);
            List<RuleState> rules = new List<RuleState>();

            if (xmlStateService != null)
            {
                if (xmlStateService[content] != null)
                {
                    foreach (XmlElement xmlElement in xmlStateService[content]["rules"].ChildNodes)
                    {
                        RuleState rule = new RuleState();

                        if (xmlElement.Name.Equals("default_state") && xmlElement.InnerText != null)
                        {
                            rule.LastDefaultValue = xmlElement.InnerText;
                            rule.State = xmlElement.InnerText;
                        }

                        if (content.Contains("document") && xmlElement.Name.Equals("rule") && xmlElement.HasAttributes)
                        {
                            rule.DocumentState = xmlElement.Attributes["documentState"].InnerText;
                            rule.State = xmlElement.Attributes["state"].InnerText;
                            rule.RuleFields = xmlElement.Attributes["RuleFields"]?.InnerText;
                            rule.stateRelation = xmlElement.Attributes["stateRelation"]?.InnerText;
                            rule.EntityTypeRelation = xmlElement.Attributes["EntityTypeRelation"]?.InnerText;
                        }

                        if (content.Contains("casefolder") && xmlElement.Name.Equals("rule") && xmlElement.HasAttributes)
                        {
                            rule.CasefolderState = xmlElement.Attributes["casefolderState"].InnerText;
                            rule.State = xmlElement.Attributes["state"].InnerText;
                            rule.RuleFields = xmlElement.Attributes["RuleFields"]?.InnerText;
                            rule.stateRelation = xmlElement.Attributes["stateRelation"]?.InnerText;
                            rule.EntityTypeRelation = xmlElement.Attributes["EntityTypeRelation"]?.InnerText;
                        }
                        rules.Add(rule);
                    }
                }
            }

            return rules;
        }

        private ResultState GetStateByXml(string CodeOrId)
        {
            //string CodeOrId = model.CodeOrId;
            var typeParent = string.Empty;
            var result = new ResultState();
            /*try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }*/
            try
            {
                /*if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Workflow_View" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar roles"));
                }*/
                var dic = LoadParametersContingency("contingencystructure", string.Empty);

                bool consult = Regex.IsMatch(CodeOrId, @dic["regex"]);
                var field = CustomFieldService.GetField(dic["codefield"]);
                Domain.Document document = null;
                CaseFolder casefolder = null;


                if (!consult)
                {
                    document = DocumentService.GetDocument(CodeOrId);
                }
                else
                {
                    try
                    {
                        document = DocumentService.FindAllDocumentsByFieldAndValue(field, CodeOrId).List<Domain.Document>().First();
                    }
                    catch (Exception ex)
                    {
                        //result.Response = Resultok(new { error = "-1", msgerror = "No hay documentos con el valor de metadatos de codigo contigencia" });
                        result.Response = new XmlRpcResult<object>
                        {
                            exitvalue = "-1",
                            errormsg = "No hay documentos con el valor de metadatos de codigo contigencia"
                        };
                        return result;
                        //ResultXml("-1", "No hay documentos con el valor de metadatos de codigo contigencia", Guid.Empty);
                    }
                }
                if (document == null)
                {
                    Guid.TryParse(CodeOrId, out Guid id);
                    var content = DocumentService.GetDocument(id);
                    document = content;
                    if (content == null)
                    {
                        casefolder = DocumentService.GetCaseFolder(CodeOrId);
                    }
                }
                if (casefolder == null && document == null)
                {
                    Guid.TryParse(CodeOrId, out Guid id);
                    var content2 = DocumentService.GetCaseFolder(id);
                    casefolder = content2;
                }


                if (document != null)
                {
                    var parent = document.Folder;
                    typeParent = (parent.EntityDiscriminator.ToLower() == "casefolder") ? "casefolder" : "folder";
                    if (typeParent.Equals("casefolder"))
                    {
                        List<RuleState> items = LoadRulesStates("document", string.Empty);// se cambio por autorizacion de alejandra casefolder to document
                        result = SearchState(items, document, document.GetType());
                    }
                    if (typeParent.Equals("folder"))
                    {
                        List<RuleState> items = LoadRulesStates("document", string.Empty);
                        result = SearchState(items, document, document.GetType());
                    }
                }
                else if (casefolder != null)
                {
                    List<RuleState> items = LoadRulesStates("casefolder", string.Empty);
                    result = SearchState(items, casefolder, casefolder.GetType());
                }
                else
                {
                    //result.Response = Resultok(new { error = "-1", msgerror = "Documento o Expediente no existe" });
                    result.Response = new XmlRpcResult<object>
                    {
                        exitvalue = "-1",
                        errormsg = "Documento o Expediente no existe"
                    };
                    return result;
                    //ResultXml("-1", "Documento o Expediente no existe", Guid.Empty);
                }

                return result;
            }
            catch (Exception ex)
            {
                //result.Response = Resultok(new { error = "-1", msgerror = ex.Message });
                result.Response = new XmlRpcResult<object>
                {
                    exitvalue = "-1",
                    errormsg = ex.Message
                };
                return result;
                //ResultXml("-1", ex.Message, Guid.Empty);
            }
        }

        private ResultState SearchState(List<RuleState> items, object Obj, Type typeObject)
        {
            var result = new ResultState();
            Domain.Document document = new Domain.Document();
            CaseFolder casefolder = new CaseFolder();
            var valuedefault = string.Empty;
            if (typeObject.Equals(document.GetType()))
            {//CASO PASA DOCUMENTO
                document = Obj as Domain.Document;
                casefolder = document.Parent as CaseFolder;
            }
            else if (typeObject.Equals(casefolder.GetType()))
            {//CASO PARA EXPEDIENTE
                casefolder = Obj as CaseFolder;
            }

            if (casefolder != null || document != null)
            {
                foreach (var rule in items)
                {
                    var exprRegular = false;
                    try
                    {
                        if (rule.CasefolderState != null)
                        {
                            if (casefolder.WorkflowState != null)
                            {
                                exprRegular = new Regex(@"^" + rule.CasefolderState + "$").IsMatch(casefolder.WorkflowState);
                            }
                            else
                            {
                                //result.Response = Resultok(new { error = "-1", msgerror = "El Expediente no tiene estado" });

                                result.Response = new XmlRpcResult<object>
                                {
                                    exitvalue = "-1",
                                    errormsg = "El Expediente no tiene estado"
                                };
                                return result;
                                //ResultXml("-1", "El Expediente no tiene estado", Guid.Empty);
                            }

                        }

                        bool rulemetadata1 = false;
                        bool rulemetadata2 = false;
                        bool ruleStateRelation = false;
                        bool ruleEntityTypeRelation = false;
                        List<string> codeList = new List<string>();
                        List<Domain.Document> selectDocuments = new List<Domain.Document>();

                        if (rule.DocumentState != null)
                        {
                            if (document.WorkflowState != null)
                            {
                                exprRegular = new Regex(@"^" + rule.DocumentState + "$").IsMatch(document.WorkflowState);
                            }
                            else
                            {
                                //result.Response = Resultok(new { error = "-1", msgerror = "El Documento no tiene estado" });
                                result.Response = new XmlRpcResult<object>
                                {
                                    exitvalue = rule.State,
                                    errormsg = "El Documento no tiene estado"
                                };
                                return result;
                                //ResultXml("-1", "El Documento no tiene estado", Guid.Empty);
                            }
                            if (rule.RuleFields != null)
                            {
                                bool respuestaRealizada1 = false;
                                codeList = rule.RuleFields.Split(',').ToList();
                                foreach (var itemMetadata in codeList)
                                {
                                    FieldValue fieldValue = document.GetFieldValue(itemMetadata);
                                    if (codeList.IndexOf(itemMetadata) == 0)
                                    {
                                        bool.TryParse(fieldValue.Value, out respuestaRealizada1);
                                        if (respuestaRealizada1)
                                        {
                                            rulemetadata1 = true;
                                        }
                                    }
                                    if (codeList.IndexOf(itemMetadata) == 1)
                                    {
                                        if (!fieldValue.Value.Contains("N/A"))
                                        {
                                            rulemetadata2 = true;
                                        }
                                    }

                                    //customFieldService.GetFieldValueContent(document, itemMetadata);
                                }

                            }

                            if (rule.stateRelation != null && rule.EntityTypeRelation != null)
                            {
                                IList<Domain.Document> documents = DocumentService.GetRelatedDocuments(document);
                                foreach (var itemDocument in documents)
                                {
                                    ruleEntityTypeRelation = new Regex(@"^" + rule.EntityTypeRelation + "$").IsMatch(itemDocument.EntityType.Code);
                                    ruleStateRelation = new Regex(@"^" + rule.stateRelation + "$").IsMatch(itemDocument.WorkflowState);
                                    if (ruleEntityTypeRelation && ruleStateRelation)
                                    {
                                        selectDocuments.Add(itemDocument);
                                    }
                                }
                                //ruleStateRelation = new Regex(@"^" + rule.stateRelation + "$").IsMatch(document.WorkflowState);
                            }

                        }
                        //caso 5
                        if (exprRegular && !string.IsNullOrEmpty(rule.RuleFields)
                                        && !string.IsNullOrEmpty(rule.stateRelation)
                                        && !string.IsNullOrEmpty(rule.EntityTypeRelation))
                        {
                            if (exprRegular && rulemetadata1 && selectDocuments.Count >= 1/* ruleStateRelation &&ruleEntityTypeRelation*/&& codeList.Count == 1)
                            {
                                result.Response = new XmlRpcResult<object>
                                {
                                    exitvalue = rule.State,
                                    errormsg = string.Empty
                                };
                                result.result = rule.State;
                                return result;
                            }
                            //ResultXml(rule.State, string.Empty, Guid.Empty);
                        }
                        //Caso 4
                        if (exprRegular
                            && !string.IsNullOrEmpty(rule.RuleFields)
                            && string.IsNullOrEmpty(rule.stateRelation)
                            && string.IsNullOrEmpty(rule.EntityTypeRelation))
                        {
                            if (exprRegular && codeList.Count == 2 && rulemetadata1 && rulemetadata2)
                            {
                                result.Response = new XmlRpcResult<object>
                                {
                                    exitvalue = rule.State,
                                    errormsg = string.Empty
                                };
                                result.result = rule.State;
                                return result;
                            }
                            //ResultXml(rule.State, string.Empty, Guid.Empty);
                        }
                        //caso 3
                        if (exprRegular
                            && !string.IsNullOrEmpty(rule.RuleFields)
                            && string.IsNullOrEmpty(rule.stateRelation)
                            && string.IsNullOrEmpty(rule.EntityTypeRelation))
                        {
                            if (exprRegular && codeList.Count == 1 && !rulemetadata1)
                            {
                                // result.Response = Resultok(new { result = rule.State, msgerror = string.Empty });
                                result.Response = new XmlRpcResult<object>
                                {
                                    exitvalue = rule.State,
                                    errormsg = ""
                                };
                                result.result = rule.State;
                                return result;
                            }

                            //ResultXml(rule.State, string.Empty, Guid.Empty);
                        }
                        if (exprRegular
                            && string.IsNullOrEmpty(rule.RuleFields)
                            && string.IsNullOrEmpty(rule.stateRelation)
                            && string.IsNullOrEmpty(rule.EntityTypeRelation))
                        {
                            result.Response = new XmlRpcResult<object>
                            {
                                exitvalue = rule.State,
                                errormsg = string.Empty
                            };
                            return result;
                            //ResultXml(rule.State, string.Empty, Guid.Empty);
                        }
                        if (rule.LastDefaultValue != null)
                        {
                            valuedefault = rule.LastDefaultValue;
                        }
                    }
                    catch (Exception e)
                    {
                        result.Response = new XmlRpcResult<object>
                        {
                            exitvalue = "-1",
                            errormsg = "Error al evaluar la expresión regular de las reglas O" + e
                        };
                        return result;
                        //ResultXml(string.Empty, "Error al evaluar la expresión regular de las reglas O" + e, Guid.Empty);
                    }
                }
            }

            result.Response = new XmlRpcResult<object>
            {
                exitvalue = valuedefault,
                errormsg = ""
            };
            //result.result = valuedefault;
            return result;
            //ResultXml(valuedefault, string.Empty, Guid.Empty);
        }

        private string GetNameOfContact(Domain.Document document, string codeMedatada)
        {
            FieldValue fieldValueContact = document.GetFieldValue(codeMedatada);
            BaseContact baseContact = null;
            if (!string.IsNullOrEmpty(fieldValueContact?.RawValue))
            {
                baseContact = CustomFieldService.GetValueMetadataContactDataBaseLink(fieldValueContact);
            }

            return baseContact != null ? baseContact.Name : "";
        }
        private string GetNameOfOrganization(Domain.Document document, string codeMedatada)
        {
            FieldValue fieldValueOrganization= document.GetFieldValue(codeMedatada);
            Organization organization = null;
            if (!string.IsNullOrEmpty(fieldValueOrganization?.RawValue))
            {
                Guid.TryParse(fieldValueOrganization.RawValue, out Guid id);
                organization = userService.GetOrganization(id);
            }

            return organization != null ? organization.Name : "";
        }
        [AcceptVerbs("POST")]
        public XmlRpcResult<object> GetFile(string id)
        {
            File file;
            object object_ = null;
            var boolParse = Guid.TryParse(id, out Guid result);
            if (boolParse)
            {
                file = ContentService.GetFile(result);
                //file.
                if (file != null)
                {
                    if (file.IsAnnexRemoved != true) //Si esta "Eliminado" 
                    {
                        try
                        {
                            string base64 = Convert.ToBase64String(GetBytes(GetStream(file)));
                            object_ = new
                            {
                                id = file.Id.ToString(),
                                name = file.Name,
                                type = file.MimeType,
                                base64stream = base64
                            };
                            /*var steam = GetStream(file);
                            HttpResponse response = HttpContext.Current.Response;
                            response.Clear();
                            response.ContentType = MimeHelper.MimeType(file.Name);
                            response.AppendHeader("content-disposition", "attachment; filename=" + file.Name);
                            steam.CopyTo(response.OutputStream);
                            return Request.CreateResponse(HttpStatusCode.OK);*/
                            // devuelve el contenido completo

                        }
                        catch (Exception e)
                        {
                            //return Request.CreateResponse(HttpStatusCode.OK, new { method = "GetFile", error = e.ToString(), Id = model.id });
                            return new XmlRpcResult<object>
                            {
                                exitvalue = new { method = "GetFile", error = e.ToString(), Id = id },
                                errormsg = string.Empty
                            };
                        }
                    }
                    else
                    {
                        //return Request.CreateResponse(HttpStatusCode.OK, new { method = "GetFile", error = "FileDeleted", Id = model.id });
                        return new XmlRpcResult<object>
                        {
                            exitvalue = new { method = "GetFile", error = "FileDeleted", Id = id },
                            errormsg = string.Empty
                        };
                    }
                }
                else
                {
                    // return Request.CreateResponse(HttpStatusCode.OK, new { method = "GetFile", error = "FileInvalid", Id = model.id });

                    return new XmlRpcResult<object>
                    {
                        exitvalue = new { method = "GetFile", error = "FileInvalid", Id = id },
                        errormsg = string.Empty
                    };
                }
            }
            else
            {
                //return Request.CreateResponse(HttpStatusCode.OK, new { method = "GetFile", error = "IdOrIdFormatInvalid", Id = model.id });
                return new XmlRpcResult<object>
                {
                    exitvalue = new { method = "GetFile", error = "IdOrIdFormatInvalid", Id = id },
                    errormsg = string.Empty
                };
            }

            // return Request.CreateResponse(HttpStatusCode.OK, object_);
            return new XmlRpcResult<object>
            {
                exitvalue = object_,
                errormsg = string.Empty
            };


        }

        private byte[] GetBytes(Stream file)
        {
            byte[] myBinary = new byte[] { };
            if (file != null)
            {
                myBinary = new byte[file.Length];
                file.Read(myBinary, 0, (int)file.Length);
                return myBinary;
            }
            return myBinary;
        }

        private Stream GetStream(File fileContent)
        {
            if (fileContent != null)
            {
                var file = RepositoryService.GetRepository(fileContent.RepositoryName).GetContent(fileContent.Path);
                if (file != null) return file;
            }
            return null;
        }

    }

#pragma warning restore CS1591 // Falta el comentario XML para el tipo o miembro visible públicamente
}
