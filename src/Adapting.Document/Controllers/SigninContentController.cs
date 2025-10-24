using System.IO.Packaging;
using System.Security.Cryptography;
using Adapting.Common.Interfaces;
using Adapting.Document.Services;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Pkcs;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.security;

namespace Adapting.Document.Controllers
{
    using System.Security.Cryptography.Pkcs;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Xml;
    using Common.Culture;
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Newtonsoft.Json;
    using Domain;
    using DotNetUtils = Org.BouncyCastle.Security.DotNetUtilities;
    using BcX509 = Org.BouncyCastle.X509;

    [Area("Document")]
    public class SigninContentController : Controller
    {
        private IContentService _contentService;
        private IContentService ContentService
        {
            get { return _contentService ?? (_contentService = ServiceLocator.Current.GetInstance<IContentService>()); }
        }

        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService
        {
            get {return _customFieldService ?? (_customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());}
        }

        private IDocumentService _documentService;
        private IDocumentService DocumentService
        {
            get { return _documentService ?? (_documentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
        }

        private IRepositoryService _repositoryService;
        private IRepositoryService RepositoryService
        {
            get { return _repositoryService ?? (_repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); }
        }

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SigninContent(string contentId, string fieldCode, string File)
        {
            var aa = File;
            if (Request.Files.Count > 0)
            {
                foreach (string file in Request.Files)
                {
                    var _file = Request.Files[file];
                }
            }

            var a = contentId;
            return Json(string.Empty);
        }

        private int? GetFieldId(string fieldSchema)
        {
            try
            {
                var aux = fieldSchema.Split('_');
                return int.Parse(aux[0]);
            }
            catch (Exception)
            {
                return null;
            }
        }
        
        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadFile()
        {
            StaticContent Content = null;

            //GET PARAMETERS
            string contentId = Request.Params["contentId"];
            string pass = Request.Params["pass"];
            string fieldSchema = Request.Params["field_schema"];
            string pathCert = Request.Params["path"];

            var fieldId = GetFieldId(fieldSchema);
            if (fieldId == null)
            {
                return Json(new {success = false, responseText = this.Resource("Core,IntNotValid")});
            }

            Field field = CustomFieldService.GetField((int) fieldId);
            if (field == null)
            {
                return Json(new {success = false, responseText = this.Resource("Core,FieldNotFound")});
            }

            Guid guid;
            if (Guid.TryParse(contentId, out guid))
            {
                Content = ContentService.GetContent(guid);
            }

            if (Content == null)
            {
                return Json(new {success = false, responseText = this.Resource("Core,NotFoundContent") + ", " + contentId});
            }

            if (string.IsNullOrEmpty(field.RawDefaultValue))
            {
                return Json(new{success = false,responseText = this.Resource("Core,DefaultValue") + this.Resource("Core,Empty")});
            }
            
            HttpPostedFileBase file = null;
            if (Request.Files.Count > 0)
            {
                file = Request.Files[0];
                if (file == null)
                {
                    return Json(new { success = false, responseText = this.Resource("Core,NotFoundFile") });
                }


                if (file.ContentLength > GlobalSettings.Current.MaxFileSize)
                {
                    return Json(new { success = false, responseText = this.Resource("Core,ErrorMaxFileSize") });
                }
            }
            
            try
            {
                byte[] fileData = null;
                if(file == null)
                {
                    fileData = System.IO.File.ReadAllBytes(pathCert);
                }
                else
                {
                    using (var binaryReader = new BinaryReader(file.InputStream))
                    {
                        fileData = binaryReader.ReadBytes(file.ContentLength);
                    }
                }
                
                MemoryStream stream = new MemoryStream(fileData);
                
                    X509Certificate2 objCert;
                    if (string.IsNullOrEmpty(pass))
                    {
                        objCert = new X509Certificate2(fileData);
                    }
                    else
                    {
                        objCert = new X509Certificate2(fileData, pass);
                    }

                    X509Chain objChain = new X509Chain();
                    
                    //Verifico toda la cadena de revocación
                    objChain.ChainPolicy.RevocationFlag = X509RevocationFlag.EntireChain;
                    objChain.ChainPolicy.RevocationMode = X509RevocationMode.Online;
                    //Timeout para las listas de revocación
                    objChain.ChainPolicy.UrlRetrievalTimeout = new TimeSpan(0, 0, 30);
                    //Verificar todo
                    objChain.ChainPolicy.VerificationFlags = X509VerificationFlags.NoFlag;

                    objChain.Build(objCert);

                    if (objChain.ChainStatus.Length != 0)
                    {
                        StringBuilder resultError = new StringBuilder();
                        foreach (X509ChainStatus objChainStatus in objChain.ChainStatus)
                        {
                            resultError.Append(objChainStatus.Status.ToString() + " - " +
                                               objChainStatus.StatusInformation);
                        }
                        return Json(new {success = false, responseText = resultError.ToString()});
                    }
                    else
                    {
                        //se firma el documento si el check esta activo
                        var signAnnex = GetMinValueAsBoolean(field.MinValue);
                        if (signAnnex)
                        {
                            SignatureDoc(Content, stream, pass, objCert);
                        }
                        var info = string.Empty;
                        try
                        {
                            info = GetInformationToSignin(Content, field.RawDefaultValue);
                        }
                        catch (Exception)
                        {
                            return Json(new { success = false, responseText = "Error en la configuración de la firma. Revise si existen los metadatos que se desean firmar en el contenido" });
                        }

                        ContentInfo objContent = new ContentInfo(Encoding.Default.GetBytes(info));
                        
                        //Creamos el objeto que representa los datos firmados
                        SignedCms objSignedData = new SignedCms(objContent, false);

                        //Creamos el "firmante"
                        CmsSigner objSigner = new CmsSigner(objCert);

                        //Firmamos los datos
                        objSignedData.ComputeSignature(objSigner);

                        //Obtenemos el resultado
                        byte[] bytFirma = objSignedData.Encode();

                        //crear el xml con la informacion necesaria
                        var value = CreateXmlAsString(info, Convert.ToBase64String(bytFirma), string.Format("{0}{1}", field.RawDefaultValue, signAnnex?",Anexo":""));

                        Content.SetFieldValue(field, value);

                        ContentService.SaveContent(Content);

                        return Json(new {success = true, responseText = this.Resource("Core,SigninComplete")});
                    }
            }
            catch (Exception ex)
            {
                return Json(new {success = false, responseText = ex.Message});
            }
        }

        private string CreateXmlAsString(string info, string result,string infoToValidate)
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                   "<xml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                   "<sign datesignin=\"" + DateTime.Now.ToLocalTime() + "\" infotovalidate=\"" + infoToValidate + "\">" +
                   "<result>" + result + "</result>" +
                   "<info>" + info + "</info>" +
                   "</sign>" +
                   "</xml>";
        }

        private  bool GetMinValueAsBoolean(string minValue)
        {
            if (!string.IsNullOrEmpty(minValue))
            {
                bool val;
                if (bool.TryParse(minValue, out val))
                {
                    return val;
                }
            }
            return false;
        }

        private string GetInformationToSignin(StaticContent content, string defaultValue)
        {

            var dic = new Dictionary<string, string>();
            
            foreach (var value in defaultValue.Split(','))
            {
                //cuando empieza por # se busca entre los metadatos del contenido de lo contrario se busca en los atributos, si no existe o no tiene valor se gaurda ""
                if (value.StartsWith("#"))
                {
                    dic.Add(value, GetValueFieldContent(content, value.Remove(0,1)));
                }
                    //propiedades del documento
                else
                {
                    dic.Add(value, GetValuePropertyContent(content, content.GetType(), value));
                }
            }
            return string.Join("¬", dic.Select(x => x.Key + "||" + x.Value).ToArray());
        }
        
        private string GetValueFieldContent(StaticContent content,string field)
        {
            var value = string.Empty;
            value = content.GetFieldValue(field).RawValue;
            return value;
        }

        private string GetValuePropertyContent(object obj, Type type, string propertyName)
        {
            string value = string.Empty;
            PropertyInfo propertyInfo;

            switch (propertyName.ToLower())
            {
                case "record":
                    Core.Contents.File file = null;
                    var doc = obj as Document;
                    if ( doc != null )
                        file = doc.MainFile;

                    if (file == null)
                    {
                        var folder = obj as IRecordable;
                        if (folder != null)
                        {
                            file = folder.RecordFile;
                        }
                    }

                    if (file != null)
                    {
                        var record = file.Hash;
                        if (record != null)
                            return record;
                    }
                    return string.Empty;
                case "title":

                    propertyInfo = type.GetProperty("Title");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        var cultureString = o as CultureString;

                        if (cultureString != null)
                            return cultureString.SingleString;
                    }

                    break;

                case "entitytypename":

                    propertyInfo = type.GetProperty("EntityType");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        var entityType = o as EntityTypeBase;

                        if (entityType != null)
                            return entityType.Name.ToString();
                    }

                    break;

                case "code":
                    propertyInfo = type.GetProperty("Code");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        return o.ToString();
                    }
                    break;

                case "author":
                    propertyInfo = type.GetProperty("Author");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        return o.ToString();
                    }
                    break;

                case "datecreated":
                    propertyInfo = type.GetProperty("DateCreated");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        var date = (DateTime) o;
                        return date.ToString("dd/MM/yy H:mm:ss");
                    }
                    break;

                case "datemodified":
                    propertyInfo = type.GetProperty("DateModified");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        var date = (DateTime) o;
                        return date.ToString("dd/MM/yy H:mm:ss");
                    }
                    break;

                case "description":
                    propertyInfo = type.GetProperty("Description");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        CultureString culture = (CultureString) o;
                        return culture.SingleString;
                    }
                    break;

                case "workflowstate":
                    propertyInfo = type.GetProperty("WorkflowState");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        return this.Resource("Workflow, " + o.ToString()).SanitizeWorkflow();
                    }
                    break;

                case "workflowstatedate":
                    propertyInfo = type.GetProperty("WorkflowStateDate");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        return o.ToString();
                    }
                    break;

                case "isrecord":
                    propertyInfo = type.GetProperty("IsRecord");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        return o.ToString();
                    }
                    break;

                case "mode":
                    propertyInfo = type.GetProperty("Mode");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        return o.ToString();
                    }
                    break;
                case "entitytypecode":

                    propertyInfo = type.GetProperty("EntityType");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        var entityType = o as EntityTypeBase;

                        if (entityType != null)
                            return string.Format("{0}", entityType.Code);
                    }

                    break;
                default:
                    propertyInfo = type.GetProperty(propertyName);

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        return o.ToString();
                    }
                    break;
            }
            return string.Empty;
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ShowSigninMetadata(string contentId, string fieldId)
        {
            var model = new SigninContentFormViewModel();
            StaticContent content = null;
            Guid guid;
            if (Guid.TryParse(contentId, out guid))
            {
                content = ContentService.GetContent(guid);
            }

            var fId = GetFieldId(fieldId);

            Field field = null;
            if (fId != null)
            {
                field = CustomFieldService.GetField((int) fId);
            }

            if (content == null)
            {
                return Json(new { success = false, responseText = "Contenido invalido" });
            }

            if (field == null)
            {
                return Json(new { success = false, responseText = "Metadato no encontrado invalido" });
            }

            var fieldXml = content.GetFieldValue(field.Code);

            var xmlDocument = new XmlDocument();
            xmlDocument.XmlResolver = null;
            xmlDocument.LoadXml(fieldXml.Value);

            var listInfo = new List<string>();

            var resultXml = xmlDocument.GetElementsByTagName("result");

            var signinXml = xmlDocument.GetElementsByTagName("sign");
            

            byte[] bytFirma = Convert.FromBase64String(resultXml[0].InnerText);

            SignedCms objDatos = new SignedCms();

            //Deserealizamos la firma
            objDatos.Decode(bytFirma);
            var signerInfo = objDatos.SignerInfos[0];

            var name = string.Empty;
            //get name
            if (signerInfo.Certificate.SubjectName.Name != null)
            {
                var split = signerInfo.Certificate.SubjectName.Name.Split(',');
                foreach (var s in split.Where(x => x.ToLower().Trim().StartsWith("cn=")))
                {
                    name = s.Trim().Remove(0, 3);
                }
            }
            listInfo.Add(string.Format("Nombre Firmante,{0}", name));
            listInfo.Add(string.Format("Fecha de firma,{0}", signinXml[0].Attributes["datesignin"].InnerText));
           //cargando el modelo
            model.PropertyContent = listInfo;
            model.Content = content;
            model.FieldId = fieldId;
            model.ToolTipInformation = signerInfo.Certificate.Subject;
            model.ToolTipInfoToValidate = string.Format("{0}: {1}",this.Resource("Core, FieldSign"),signinXml[0].Attributes["infotovalidate"].InnerText);

            return View("~/Areas/Network/Views/Fields/ViewSigninContent.cshtml", model);
        }

        public class ResultJson
        {
            internal string Entity;
            internal Boolean Success;
            internal string responseText;
        }

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ValidateSigning(string contentId, string fieldId)
        {
            var listResultJson = new List<ResultJson>();
            StaticContent content = null;
            Guid guid;
            if (Guid.TryParse(contentId, out guid))
            {
                content = ContentService.GetContent(guid);
            }

            var fId = GetFieldId(fieldId);

            Field field = null;
            if (fId != null)
            {
                field = CustomFieldService.GetField((int)fId);
            }

            if (content == null)
            {
                listResultJson.Add(new ResultJson() { Success = false, responseText = "Contenido invalido", Entity = "ambos" });
                return Json(BuildJson(listResultJson), JsonRequestBehavior.AllowGet);
            }

            if (field == null)
            {
                listResultJson.Add(new ResultJson() { Success = false, responseText = "Metadato no encontrado invalido", Entity = "ambos" });
                return Json(BuildJson(listResultJson), JsonRequestBehavior.AllowGet);
            }

            if (string.IsNullOrEmpty(field.RawDefaultValue))
            {
                listResultJson.Add(new ResultJson() { Success = false, responseText = this.Resource("Core,DefaultValue") + this.Resource("Core,Empty"), Entity = "ambos" });
                return Json(BuildJson(listResultJson), JsonRequestBehavior.AllowGet);
            }

            var fieldXml = content.GetFieldValue(field.Code);

            var xmlDocument = new XmlDocument();
            xmlDocument.XmlResolver = null;
            xmlDocument.LoadXml(fieldXml.Value);

            var resultXml = xmlDocument.GetElementsByTagName("result");
            
            byte[] bytFirma = Convert.FromBase64String(resultXml[0].InnerText);

            SignedCms objDatos = new SignedCms();

            //Deserealizamos la firma
            objDatos.Decode(bytFirma);

            try
            {
                //Verificamos si la firma concuerda con los datos
                objDatos.CheckSignature(false);
                listResultJson.Add(new ResultJson() { Success = true, responseText = "", Entity = "certificado" });
            }
            catch(Exception)
            {
                listResultJson.Add(new ResultJson() { Success = false, responseText = resultXml[0].InnerText, Entity = "certificado" });
            }

            var signinXml = xmlDocument.GetElementsByTagName("sign");

            //aqui no se envia el valor por defecto del metadato para sacar la información
            //se saca los valores a validar desde el xml en el FieldValue del metadato por que el 
            //valor por defecto pudo cambiar desde la firma de este contenido
            var info = GetInformationToSignin(content, signinXml[0].Attributes["infotovalidate"].InnerText.Replace(",Anexo",""));

            if (Encoding.Default.GetString(objDatos.ContentInfo.Content) != info)
            {
                listResultJson.Add(new ResultJson() { Success = false, responseText = "", Entity = "contenido" });
                return Json(BuildJson(listResultJson), JsonRequestBehavior.AllowGet);
            }
            listResultJson.Add(new ResultJson() { Success = true, responseText = "", Entity = "contenido" });
            return Json(BuildJson(listResultJson), JsonRequestBehavior.AllowGet);
        }

        private string BuildJson(List<ResultJson> listResultJson)
        {
            var sb = new StringBuilder();
            var sw = new StringWriter(sb);
            JsonWriter jsonW = new JsonTextWriter(sw);

            jsonW.WriteStartArray();

            foreach (var rj in listResultJson)
            {
                jsonW.WriteStartObject();
                jsonW.WritePropertyName("Success");
                jsonW.WriteValue(rj.Success);
                jsonW.WritePropertyName("responseText");
                jsonW.WriteValue(rj.responseText);
                jsonW.WritePropertyName("Entity");
                jsonW.WriteValue(rj.Entity);
                jsonW.WriteEndObject();
            }
            jsonW.WriteEndArray();
            return sb.ToString();
        }

        private bool SignatureDoc(StaticContent content, Stream file, string pass, X509Certificate certificate)
        {
            var doc = content as Document;
            if (doc != null)
            {
                if (doc.MainFile != null)
                {
                    var pathAnnexFile = string.Format("{0}\\{1}",
                                                          RepositoryService.GetRepository(
                                                              DocumentModule.DocumentRepository).RootPath,
                                                          doc.MainFile.Path);
                    var pathAnnexFileSignin = string.Format("{0}\\{1}",
                                                            RepositoryService.GetRepository(
                                                                FileRepository.TempRepository).RootPath,
                                                            doc.MainFile.Path.Split('\\').LastOrDefault());

                    pathAnnexFile = pathAnnexFile.Replace("\\\\", "\\");

                    pathAnnexFileSignin = pathAnnexFileSignin.Replace("\\\\", "\\");

                    if (doc.IsRecord)
                    {
                        //cuando es record toca quitar record, actualizar file, poner record
                        DocumentService.RecordToDocument(doc);
                        var certificado = new Certificado(file, pass);
                        var firmante = new Firmante(certificado);
                        switch (doc.MainFile.MimeType)
                        {
                            case "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet":
                            case "application/vnd.openxmlformats-officedocument.presentationml.presentation":
                            case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                                firmante.FirmarDoc(pathAnnexFile, pathAnnexFileSignin, certificate);
                                ReplaceAnnex(pathAnnexFile,pathAnnexFileSignin);
                                DocumentService.DocumentToRecord(doc);
                                break;
                            case "application/pdf":
                                firmante.FirmarPdf(pathAnnexFile, pathAnnexFileSignin);
                                ReplaceAnnex(pathAnnexFile,pathAnnexFileSignin);
                                DocumentService.DocumentToRecord(doc);
                                break;
                        }
                    }
                    else
                    {
                        var certificado = new Certificado(file, pass);
                        var firmante = new Firmante(certificado); 
                        switch (doc.MainFile.MimeType)
                        {
                            case "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet":
                            case "application/vnd.openxmlformats-officedocument.presentationml.presentation":
                            case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                                firmante.FirmarDoc(pathAnnexFile, pathAnnexFileSignin, certificate);
                                ReplaceAnnex(pathAnnexFile, pathAnnexFileSignin);
                                break;
                            case "application/pdf":
                                firmante.FirmarPdf(pathAnnexFile, pathAnnexFileSignin);
                                ReplaceAnnex(pathAnnexFile, pathAnnexFileSignin);
                                break;
                        }
                    }
                    return true;

                }
            }
            return false;
        }

        private void ReplaceAnnex(string pathannex,string pathNewAnnex)
        {
            if (System.IO.File.Exists(pathannex))
            {
                System.IO.File.Delete(pathannex);
            }

            System.IO.File.Move(pathNewAnnex, pathannex);
            
        }

        //Clases para la firma del pdf
        public class Certificado
        {
            public AsymmetricKeyParameter Key { get; private set; }

            public BcX509.X509Certificate[] Chain { get; private set; }

            public Certificado(Stream pfxFile, string claveDelPfx = null)
            {
                var password = !string.IsNullOrEmpty(claveDelPfx)?claveDelPfx.ToCharArray() : new char[] { /* password en blanco */ };
                var store = new Pkcs12Store(pfxFile, password);
                var alias = GetCertificateAlias(store);

                Key = store.GetKey(alias).Key;
                Chain = store.GetCertificateChain(alias).Select(x => x.Certificate).ToArray();
            }

            private static string GetCertificateAlias(Pkcs12Store store)
            {
                foreach (string currentAlias in store.Aliases)
                {
                    if (store.IsKeyEntry(currentAlias))
                    {
                        return currentAlias;
                    }
                }

                return null;
            }
        }

        public class Firmante
        {
            private readonly Certificado certificado;

            public Firmante(Certificado certificado)
            {
                this.certificado = certificado;
            }

            public void FirmarPdf(string rutaDocumentoSinFirma, string rutaDocumentoFirmado)
            {
                using (var reader = new PdfReader(rutaDocumentoSinFirma))
                using (var writer = new FileStream(rutaDocumentoFirmado, FileMode.Create, FileAccess.Write))
                using (var stamper = PdfStamper.CreateSignature(reader, writer, reader.PdfVersion , null, true))
                {
                    var signature = stamper.SignatureAppearance;
                    var signatureKey = new PrivateKeySignature(certificado.Key, DigestAlgorithms.SHA256);
                    var signatureChain = certificado.Chain;
                    
                    MakeSignature.SignDetached(signature, signatureKey, signatureChain, null, null, null, 0, CryptoStandard.CADES);
                }
            }

            public void FirmarDoc(string rutaDocumentoSinFirma, string rutaDocumentoFirmado, X509Certificate certificate)
            {
                System.IO.File.Copy(rutaDocumentoSinFirma, rutaDocumentoFirmado,true);
                using (Package package = Package.Open(rutaDocumentoFirmado, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                {
                    SignAllParts(package, certificate);
                }
                
            }
        private void SignAllParts(Package package, X509Certificate certificate)
        {
            const string RT_OfficeDocument = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument";

            List<Uri> PartstobeSigned = new List<Uri>();
            List<PackageRelationshipSelector> SignableReleationships = new List<PackageRelationshipSelector>();

            foreach (PackageRelationship relationship in package.GetRelationshipsByType(RT_OfficeDocument))
            {
                // Pass the releationship of the root. This is decided based on the RT_OfficeDocument 
                // http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument
                CreateListOfSignableItems(relationship, PartstobeSigned, SignableReleationships);
            }
            // Create the DigitalSignature Manager
            PackageDigitalSignatureManager dsm = new PackageDigitalSignatureManager(package);
            dsm.CertificateOption = CertificateEmbeddingOption.InSignaturePart;
            try
            {
                dsm.Sign(PartstobeSigned, certificate, SignableReleationships);
            }
            catch (CryptographicException)
            {
                //Código para capturar excepción de tipo CryptographicException
            }

        }
        private void CreateListOfSignableItems(PackageRelationship relationship, List<Uri> PartstobeSigned, List<PackageRelationshipSelector> SignableReleationships)
        {
            // This function adds the releation to SignableReleationships. And then it gets the part based on the releationship. Parts URI gets added to the PartstobeSigned list.
            PackageRelationshipSelector selector = new PackageRelationshipSelector(relationship.SourceUri, PackageRelationshipSelectorType.Id, relationship.Id);
            SignableReleationships.Add(selector);
            if (relationship.TargetMode == TargetMode.Internal)
            {
                PackagePart part = relationship.Package.GetPart(PackUriHelper.ResolvePartUri(relationship.SourceUri, relationship.TargetUri));
                if (PartstobeSigned.Contains(part.Uri) == false)
                {
                    PartstobeSigned.Add(part.Uri);
                    // GetRelationships Function: Returns a Collection Of all the releationships that are owned by the part.
                    foreach (PackageRelationship childRelationship in part.GetRelationships())
                    {
                        CreateListOfSignableItems(childRelationship, PartstobeSigned, SignableReleationships);
                    }
                }
            }
        }
        }
        
    }
}
