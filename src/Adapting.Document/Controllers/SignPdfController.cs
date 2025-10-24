using System;
using System.Web.Mvc;
using Microsoft.Practices.ServiceLocation;
using System.IO;

namespace Adapting.Document.Controllers
{
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.ActionFilters;
    using Adapting.Document.Services;
    using static Adapting.Document.Controllers.CompressController;
    using Adapting.Common.Util;
    using Adapting.Document.Models;
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    using Adapting.Core.Web.Settings;
    using Adapting.Document.Helpers;
    using Adapting.Core.Web.Extensions;
    using Adapting.Document.Utils;
    using System.Text;
    using Adapting.Core.Workflow;
    using System.Globalization;
    using Adapting.Common.Culture;
    using Adapting.Core.Application;
    using Adapting.Common.NH;
    using System.Linq;
    using System.Text.RegularExpressions;
    using Adapting.Common.XmlRpc;
    using System.Collections.Generic;
    using Adapting.Document.Serializers;
    using System.Xml.Serialization;
    using System.Xml;
    using System.Configuration;
    using System.Net;
    using Newtonsoft.Json;
    using System.Drawing;
    using Font = System.Drawing.Font;
    using System.Drawing.Drawing2D;

    [Area("Document")]
    public class SignPdfController : Controller
    {
        private IDocumentService _documentService;
        private IDocumentService DocumentService { get { return this._documentService ?? (this._documentService = ServiceLocator.Current.GetInstance<IDocumentService>()); } }

        private IRepositoryService repositoryService;
        private IRepositoryService RepositoryService { get { return this.repositoryService ?? (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); } }

        private ICustomFieldService customFieldService;
        private ICustomFieldService CustomFieldService { get { return this.customFieldService ?? (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }

        private IUserService _userService;
        public IUserService UserService { get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); } }

        private IContentService _contentService;
        public IContentService ContentService { get { return this._contentService ?? (this._contentService = ServiceLocator.Current.GetInstance<IContentService>()); } }

        private ISessionContainer _sessionContainer;
        public ISessionContainer SessionContainer { get { return this._sessionContainer ?? (this._sessionContainer = ServiceLocator.Current.GetInstance<ISessionContainer>()); } }

        private IWorkflowService _workflowService;
        public IWorkflowService WorkflowService { get { return this._workflowService ?? (this._workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>()); } }

        private IAuditService _auditService;
        public IAuditService AuditService { get { return this._auditService ?? (this._auditService = ServiceLocator.Current.GetInstance<IAuditService>()); } }
        [HttpPost]
        [RequiresPermission("Edit")]
        [ValidateInput(true)]
        public ActionResult SavePdfMec(List<SignPdfPosition> positions, string idDocument = "", string idField = "", string pswrd = "")
        {
            StringBuilder errors = new StringBuilder();
            const bool pswrdFail = false;
            bool anyError = false;
            var result = false;
            Guid idDoc = Guid.TryParse(idDocument, out Guid id) ? id : Guid.Empty;
            var document = DocumentService.GetDocument(idDoc);
            FieldValue fieldValueSignPdf = null;
            SignatureStatusStringBuilder currentUserBuilder = null;
            string signatureType = string.Empty;

            if (positions != null && positions.Count > 0)
            {
                if (document != null)
                {
                    if (document.MainFile != null)
                    {
                        Field field = null;

                        if (int.TryParse(idField, out int _idField))
                        {
                            field = CustomFieldService.GetField(_idField);
                        }

                        if (field != null)
                        {
                            var signPdfBuilder = new SignPdfStringBuilder(field.MinValue);                            

                            fieldValueSignPdf = CustomFieldService.GetFieldValueContent(document, field.Code);
                            currentUserBuilder = GetUserInValue(fieldValueSignPdf.Value);

                            if (currentUserBuilder == null)
                            {

                                if (ValidateNumberOfAttempts(fieldValueSignPdf))
                                {
                                    TempData[MessageType.Error] = $"{this.Resource("Core, SignersLimitReached")}";
                                    return Json(new { result = true });
                                }
                            }

                            byte[] imgSignatureBytes = null;
                            var mainFilePath = GetFilePath(document.MainFile.Path);
                            var mainFileBytes = FileToBytes(document.MainFile.Path);

                            // Find field signature in user
                            var currentUser = UserService.GetUser(User.Identity.Name);
                            if (currentUser != null)
                            {
                                if (signPdfBuilder.SignatureType == "digital")
                                {
                                    signPdfBuilder.SignatureType = "mechanicsInfo";
                                }
                                   
                                var graphCode = new SignPdfStringBuilder(field.MaxValue);
                                var fieldSignature = CustomFieldService.GetFieldValueContent(currentUser.Content, graphCode.SignatureGraph);
                                if (fieldSignature != null)
                                {
                                    var pathSignImg = GetFilePathByFieldImage(fieldSignature.Value);
                                    if (!string.IsNullOrEmpty(pathSignImg))
                                    {
                                        imgSignatureBytes = FileToBytes(pathSignImg);
                                    }
                                }
                            }
                            if (imgSignatureBytes != null && imgSignatureBytes.Length > 0)
                            {
                                if (signPdfBuilder.SignatureType == "mechanicsInfo")
                                {
                                    imgSignatureBytes = TextInImage(imgSignatureBytes, signPdfBuilder.SignatureType, currentUser);
                                }
                                var isRecord = document.IsRecord;

                                var recalculateHash = false;

                                if (isRecord)
                                {
                                    if (!string.IsNullOrWhiteSpace(document.MainFile.Hash))
                                    {
                                        recalculateHash = ContentService.CalculateFileHash(document.MainFile) == document.MainFile.Hash;
                                    }
                                }

                                using (Stream outputStream = new FileStream(mainFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                                {
                                    foreach (var position in positions)
                                    {
                                        PdfReader.unethicalreading = true;
                                        var reader = new PdfReader(mainFileBytes);
                                        var stamper = new PdfStamper(reader, outputStream);
                                        var pdfContentByte = stamper.GetOverContent(position.CurrentPage);
                                        // Insert image in pdf
                                        iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(imgSignatureBytes);
                                        // Config position and size
                                        image.SetAbsolutePosition(position.PosX, position.PosY);
                                        image.ScaleAbsolute(position.Width, position.Height);
                                        pdfContentByte.AddImage(image);

                                        stamper.Close();
                                    }

                                    if (isRecord)
                                    {
                                        // Recalcular el hash del documento
                                        if (recalculateHash && ContentService.CalculateFileHash(document.MainFile) != document.MainFile.Hash)
                                        {
                                            ContentService.SaveFile(document.MainFile);
                                        }
                                    }

                                    AuditService.RegisterAccionWithMotive(User, document, EventAction.Update, this.Resource("Core, SignedDocumentMechanics", new string[] { $"{field.Name.SingleString}({field.Code})" }));

                                    if (currentUserBuilder == null)
                                    {
                                        if (!string.IsNullOrEmpty(signPdfBuilder.ConfirmAndValidateSignature))
                                        {
                                            DoWorkflowAction(document.Id, signPdfBuilder.ConfirmAndValidateSignature, $"{this.Resource("Core, Document")} {this.Resource("Core, SigninComplete").ToLower()}");
                                        }
                                        else
                                        {
                                            TempData[MessageType.Success] = $"{this.Resource("Core, Document")} {this.Resource("Core, SigninComplete").ToLower()}";
                                        }
                                    }

                                    result = true;
                                }
                            }
                                                    
                        }
                        else
                        {
                            errors.AppendLine(this.Resource("Messages, FieldNotFound"));
                        }
                    }
                    else
                    {
                        errors.AppendLine(this.Resource("Messages, NoMainAnnexFound"));
                    }
                }
                else
                {
                    errors.AppendLine(this.Resource("Messages, DocumentWasNotFound"));
                }
            }

            if (fieldValueSignPdf != null)
            {
                var oldValue = fieldValueSignPdf.Value;
                var currentValue = string.Empty;
                if (result)
                {
                    currentValue = $"State={result};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                }
                else if (pswrdFail)
                {
                    int.TryParse(currentUserBuilder?.State, out int LoginFail);
                    if (GlobalSettings.Current.FailedAttemptNumber <= LoginFail)
                    {
                        currentValue = $"State={result};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                    }
                    else
                    {
                        currentValue = $"State={LoginFail + 1};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                    }
                }
                else if (!anyError)
                {
                    currentValue = $"State={result};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                }
                else
                {
                    currentValue = $"State=ErrorServer;Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                }

                if (currentUserBuilder == null)
                {

                    fieldValueSignPdf.Value = string.IsNullOrEmpty(oldValue) ? currentValue : $"{oldValue},{currentValue}";

                    CustomFieldService.SaveFieldValue(fieldValueSignPdf);
                }
                else
                {
                    oldValue = DeleteUserInValue(oldValue);
                    fieldValueSignPdf.Value = string.IsNullOrEmpty(oldValue) ? currentValue : $"{oldValue},{currentValue}";
                    CustomFieldService.SaveFieldValue(fieldValueSignPdf);
                }
            }

            if (errors.Length > 0)
            {
                TempData[MessageType.Error] = this.Resource("Messages, WrongDatas") + " : " + errors.ToString();
            }
            RemoveStateSign(document.Id);
            return Json(new { result });
        }
        [HttpPost]
        [RequiresPermission("Edit")]
        [ValidateInput(true)]
        public ActionResult SavePdf(List<SignPdfPosition> positions, string idDocument = "", string idField = "", string pswrd="")
        {
            StringBuilder errors = new StringBuilder();
            bool pswrdFail = false;
            bool anyError = false;
             var result = false;
            Guid idDoc = Guid.TryParse(idDocument, out Guid id) ? id : Guid.Empty;
            var document = DocumentService.GetDocument(idDoc);
            FieldValue fieldValueSignPdf = null;
            SignatureStatusStringBuilder currentUserBuilder = null;
            string signatureType = string.Empty;

            if (positions != null && positions.Count > 0)
            {
                if (document != null)
                {
                    if (document.MainFile != null)
                    {
                        Field field = null;

                        if (int.TryParse(idField, out int _idField))
                        {
                            field = CustomFieldService.GetField(_idField);
                        }

                        if (field != null)
                        {
                            var signPdfBuilder = new SignPdfStringBuilder(field.MinValue);

                            fieldValueSignPdf = CustomFieldService.GetFieldValueContent(document, field.Code);
                            currentUserBuilder = GetUserInValue(fieldValueSignPdf.Value);

                            if (currentUserBuilder == null)
                            {

                                if (ValidateNumberOfAttempts(fieldValueSignPdf))
                                {
                                    TempData[MessageType.Error] = $"{this.Resource("Core, SignersLimitReached")}";
                                    return Json(new { result = true });
                                }
                            }

                            byte[] imgSignatureBytes = null;
                            var mainFilePath = GetFilePath(document.MainFile.Path);
                            var mainFileBytes = FileToBytes(document.MainFile.Path);

                            // Find field signature in user
                            var currentUser = UserService.GetUser(User.Identity.Name);
                            if (currentUser != null)
                            {
                                if(signPdfBuilder.SignatureType== "digital")
                                {
                                    var _type = GetSignatureTypeInUser(signPdfBuilder, currentUser);
                                    signPdfBuilder.SignatureType = string.IsNullOrEmpty(_type) ? signPdfBuilder.SignatureType : _type;
                                }                                
                                var graphCode = new SignPdfStringBuilder(field.MaxValue);
                                var fieldSignature = CustomFieldService.GetFieldValueContent(currentUser.Content, graphCode.SignatureGraph);
                                if (fieldSignature != null)
                                {
                                    var pathSignImg = GetFilePathByFieldImage(fieldSignature.Value);
                                    if (!string.IsNullOrEmpty(pathSignImg))
                                    {
                                        imgSignatureBytes = FileToBytes(pathSignImg);
                                    }
                                }
                            }

                            signatureType = signPdfBuilder.SignatureType;

                            if (signPdfBuilder.SignatureType == "mechanics")
                            {
                                if (imgSignatureBytes != null && imgSignatureBytes.Length > 0)
                                {
                                    if(signPdfBuilder.SignatureType== "mechanicsInfo")
                                    {
                                        imgSignatureBytes = TextInImage(imgSignatureBytes, signPdfBuilder.SignatureType, currentUser);
                                    }
                                    
                                    var isRecord = document.IsRecord;

                                    var recalculateHash = false;

                                    if (isRecord)
                                    {
                                        if (!string.IsNullOrWhiteSpace(document.MainFile.Hash))
                                        {
                                            recalculateHash = ContentService.CalculateFileHash(document.MainFile) == document.MainFile.Hash;
                                        }
                                    }

                                    using (Stream outputStream = new FileStream(mainFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                                    {
                                        foreach (var position in positions)
                                        {
                                            PdfReader.unethicalreading = true;
                                            var reader = new PdfReader(mainFileBytes);
                                            var stamper = new PdfStamper(reader, outputStream);
                                            var pdfContentByte = stamper.GetOverContent(position.CurrentPage);
                                            // Insert image in pdf
                                            iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(imgSignatureBytes);
                                            // Config position and size
                                            image.SetAbsolutePosition(position.PosX, position.PosY);
                                            image.ScaleAbsolute(position.Width, position.Height);
                                            pdfContentByte.AddImage(image);

                                            stamper.Close();
                                        }

                                        if (isRecord)
                                        {
                                            // Recalcular el hash del documento
                                            if (recalculateHash && ContentService.CalculateFileHash(document.MainFile) != document.MainFile.Hash)
                                            {
                                                ContentService.SaveFile(document.MainFile);
                                            }
                                        }

                                        AuditService.RegisterAccionWithMotive(User, document, EventAction.Update, this.Resource("Core, SignedDocumentMechanics", new string[] { $"{field.Name.SingleString}({field.Code})" }));

                                        if (currentUserBuilder == null)
                                        {
                                            if (!string.IsNullOrEmpty(signPdfBuilder.ConfirmAndValidateSignature))
                                            {
                                                DoWorkflowAction(document.Id, signPdfBuilder.ConfirmAndValidateSignature, $"{this.Resource("Core, Document")} {this.Resource("Core, SigninComplete").ToLower()}");
                                            }
                                            else
                                            {
                                                TempData[MessageType.Success] = $"{this.Resource("Core, Document")} {this.Resource("Core, SigninComplete").ToLower()}";
                                            }
                                        }

                                        result = true;
                                    }
                                }
                            }
                            else if (signPdfBuilder.SignatureType == "digital")
                            {
                                var isRecord = document.IsRecord;
                                var recalculateHash = false;

                                if (isRecord)
                                {
                                    if (!string.IsNullOrWhiteSpace(document.MainFile.Hash))
                                    {
                                        recalculateHash = ContentService.CalculateFileHash(document.MainFile) == document.MainFile.Hash;
                                    }
                                }

                                var configWs = GetConfigXml();

                                if (configWs != null)
                                {

                                    imgSignatureBytes = TextInImage(imgSignatureBytes, signPdfBuilder.SignatureType, currentUser);
                                    var jsonData = GetJsonInput(configWs, mainFileBytes, imgSignatureBytes, positions.FirstOrDefault(), pswrd);

                                    if (!string.IsNullOrEmpty(jsonData))
                                    {
                                        try
                                        {
                                            if (!string.IsNullOrEmpty(configWs.UrlSignPdf))
                                            {
                                                var request = (HttpWebRequest)WebRequest.Create(configWs.UrlSignPdf);
                                                request.Method = "POST";
                                                request.ContentType = "application/json";
                                                request.Accept = "application/json";

                                                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                                                {
                                                    streamWriter.Write(jsonData);
                                                    streamWriter.Flush();
                                                    streamWriter.Close();
                                                }

                                                using (WebResponse response = request.GetResponse())
                                                {
                                                    using (var strReader = response.GetResponseStream())
                                                    {
                                                        if (strReader != null)
                                                        {
                                                            using (StreamReader objReader = new StreamReader(strReader))
                                                            {
                                                                string responseBody = objReader.ReadToEnd();

                                                                if (!string.IsNullOrEmpty(responseBody))
                                                                {
                                                                    dynamic jsonResult;

                                                                    jsonResult = JsonConvert.DeserializeObject(responseBody);
                                                                    var documentBase64 = string.Empty;

                                                                    if (jsonResult != null)
                                                                    {
                                                                        documentBase64 = jsonResult.base64;
                                                                    }

                                                                    if (!string.IsNullOrEmpty(documentBase64))
                                                                    {
                                                                        using (Stream outputStream = new FileStream(mainFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                                                                        {
                                                                            byte[] bytesDoc = Convert.FromBase64String(documentBase64);

                                                                            if (bytesDoc.Length > 0)
                                                                            {
                                                                                outputStream.Write(bytesDoc, 0, bytesDoc.Length);
                                                                                outputStream.Close();

                                                                                if (isRecord)
                                                                                {
                                                                                    // Recalcular el hash del documento
                                                                                    if (recalculateHash && ContentService.CalculateFileHash(document.MainFile) != document.MainFile.Hash)
                                                                                    {
                                                                                        ContentService.SaveFile(document.MainFile);
                                                                                    }
                                                                                }

                                                                                AuditService.RegisterAccionWithMotive(User, document, EventAction.Update, this.Resource("Core, SignedDocumentMechanics", new string[] { $"{field.Name.SingleString}({field.Code})" }));

                                                                                if (currentUserBuilder == null)
                                                                                {
                                                                                    if (!string.IsNullOrEmpty(signPdfBuilder.ConfirmAndValidateSignature))
                                                                                    {
                                                                                        DoWorkflowAction(document.Id, signPdfBuilder.ConfirmAndValidateSignature, $"{this.Resource("Core, Document")} {this.Resource("Core, SigninComplete").ToLower()}");
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        TempData[MessageType.Success] = $"{this.Resource("Core, Document")} {this.Resource("Core, SigninComplete").ToLower()}";
                                                                                    }
                                                                                }

                                                                                result = true;
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        catch(WebException ex)
                                        {
                                            DoWorkflowAction(document.Id, signPdfBuilder.AcivelyRejectSignature, this.Resource("Core, SignatureRejected"));
                                            using (WebResponse response = ex.Response)
                                            {
                                                HttpWebResponse httpResponse = (HttpWebResponse)response;
                                                if(httpResponse != null) { 
                                                    using (Stream data = response.GetResponseStream())
                                                    using (var reader = new StreamReader(data))
                                                    {
                                                        string responseBody = reader.ReadToEnd();
                                                        dynamic jsonResult;
                                                        jsonResult = JsonConvert.DeserializeObject(responseBody);
                                                   
                                                        if(jsonResult.responsecode== "RS12")
                                                        {
                                                            pswrdFail = true;
                                                            errors.AppendLine("Clave Incorrecta (Recuerde que cuenta con máximo "+ GlobalSettings.Current.FailedAttemptNumber +" intentos fallidos)");
                                                        }
                                                        else
                                                        {
                                                            anyError = true;
                                                            errors.AppendLine(ex.Message);
                                                        }
                                                    
                                                    }
                                                }
                                                else
                                                {
                                                    anyError = true;
                                                    errors.AppendLine(ex.Message);
                                                }
                                            }
                                            
                                        }
                                    }
                                    else
                                    {
                                        errors.AppendLine(this.Resource("Messages, CouldNotBeSignedPleaseCheckYourSettings"));
                                    }
                                }
                                else
                                {
                                    errors.AppendLine(this.Resource("Messages, CouldNotBeSignedPleaseCheckYourSettings"));
                                }
                            }
                        }
                        else
                        {
                            errors.AppendLine(this.Resource("Messages, FieldNotFound"));
                        }
                    }
                    else
                    {
                        errors.AppendLine(this.Resource("Messages, NoMainAnnexFound"));
                    }
                }
                else
                {
                    errors.AppendLine(this.Resource("Messages, DocumentWasNotFound"));
                }
            }

            if (fieldValueSignPdf != null)
            {
                var oldValue = fieldValueSignPdf.Value;
                var currentValue = string.Empty;
                if (result)
                {
                    currentValue = $"State={result};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                }
                else if(pswrdFail)
                {
                    int.TryParse(currentUserBuilder?.State, out int LoginFail);
                    if (GlobalSettings.Current.FailedAttemptNumber <= LoginFail)
                    {
                        currentValue = $"State={result};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                    }
                    else
                    {
                        currentValue = $"State={LoginFail + 1};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                    }
                }
                else if(!anyError )
                {
                    currentValue = $"State={result};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                }
                else
                {
                    currentValue = $"State=ErrorServer;Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signatureType)}";
                }              
                
                if (currentUserBuilder == null)
                {

                    fieldValueSignPdf.Value = string.IsNullOrEmpty(oldValue) ? currentValue : $"{oldValue},{currentValue}";

                    CustomFieldService.SaveFieldValue(fieldValueSignPdf);
                }
                else
                {
                    oldValue = DeleteUserInValue(oldValue);
                    fieldValueSignPdf.Value = string.IsNullOrEmpty(oldValue) ? currentValue : $"{oldValue},{currentValue}";
                    CustomFieldService.SaveFieldValue(fieldValueSignPdf);
                }
            }

            if (errors.Length > 0)
            {
                TempData[MessageType.Error] = this.Resource("Messages, WrongDatas") + " : " + errors.ToString();
            }
            RemoveStateSign(document.Id);
            return Json(new { result });
        }
        private byte[] TextInImage(byte[] image, string type, User autor)
        {
            MemoryStream stream = new MemoryStream(image);
            Bitmap img = (Bitmap)System.Drawing.Image.FromStream(stream);
            PointF firstLocation = new PointF(70f, 3f);
            PointF DateLocation = new PointF(70f, 17f);

            using (Graphics graphics = Graphics.FromImage(img))
            {
                var font = new FontFamily("Tahoma");
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
               
                using (Font arialFont = new Font(font, 8f))
                {
                    if (type == "digital")
                    {
                        graphics.DrawString("Firmado Digitalmente", arialFont, Brushes.Black, firstLocation);
                    }
                    else
                    {
                        graphics.DrawString("Firmado Electrónicamente", arialFont, Brushes.Black, firstLocation);
                    }
                }
                using (Font arialFont3 = new Font(font, 8f))
                {
                    graphics.DrawString(DateTime.Now.ToLocalTime().ToString(), arialFont3, Brushes.Black, DateLocation);
                }
                ImageConverter converter = new ImageConverter();
                return (byte[])converter.ConvertTo(img, typeof(byte[]));

            }
        }

        private string GetJsonInput(XmlConfigOfWebserviceSignature config, byte[] mainFileBytes, byte[] signatureImageBytes, SignPdfPosition position,string pswrd)
        {
            if (config != null)
            {
                string identifier = string.Empty;
                string passwordCert = string.Empty;
                if (!string.IsNullOrEmpty(pswrd)) 
                { 
                    var currentUser = UserService.GetUser(User.Identity.Name);
                    var fieldSignatureId = CustomFieldService.GetFieldValueContent(currentUser.Content, "signatureID");

                     identifier = string.Format("\"identifier\": \"{0}\",", fieldSignatureId.Value);
                     passwordCert = string.Format("\"password\": \"{0}\",", pswrd);
                  
                }
                else
                {
                    return string.Empty;
                }
                
                var userws = string.Format("\"userws\": \"{0}\",", config.Userws);
                var passwordws = string.Format("\"passwordws\": \"{0}\",", config.Passwordws);

                var base64 = string.Format("\"base64\": \"{0}\"", GetBase64String(mainFileBytes));

                var ltv = config.WithLTV == null ? string.Empty : string.Format("\"ltv\":{0},", config.WithLTV?.ToString().ToLower());
                var stamp = config.WithStamp == null ? string.Empty : string.Format("\"stamp\":{0},", config.WithStamp?.ToString().ToLower());
                var userstamp = string.IsNullOrEmpty(config.UserTSA) ? string.Empty : string.Format("\"userstamp\":\"{0}\",", config.UserTSA);
                var passwordstamp = string.IsNullOrEmpty(config.PasswordTSA) ? string.Empty : string.Format("\"passwordstamp\":\"{0}\",", config.PasswordTSA);

                var reason = string.IsNullOrEmpty(config.Reason) ? string.Empty : string.Format("\"reason\":\"{0}\",", config.Reason);
                var location = string.IsNullOrEmpty(config.Location) ? string.Empty : string.Format("\"location\":\"{0}\",", config.Location);

                var test = config.Environment == null ? string.Empty : string.Format("\"test\":{0},", config.Environment?.ToString().ToLower());

                var visibleSignature = config.VisibleSignature == null ? string.Empty : string.Format("\"visiblesignature\":{0},", config.VisibleSignature?.ToString().ToLower());

                var signature = string.Empty;

                if (signatureImageBytes != null && signatureImageBytes.Length > 0)
                {
                    if (position != null)
                    {
                        var x = string.Format("\"x\": \"{0}\"", position.PosX.ToString().Replace(',','.'));
                        var y = string.Format("\"y\": \"{0}\"", position.PosY.ToString().Replace(',', '.'));
                        var width = string.Format("\"width\": \"{0}\"", position.Width);
                        var height = string.Format("\"height\": \"{0}\"", position.Height);
                        var page = string.Format("\"page\": {0}", position.CurrentPage);

                        var image = string.Format("\"image\": \"{0}\" ", GetBase64String(signatureImageBytes));

                        signature = "\"signatureimage\": { " + string.Format("{0}, {1}, {2}, {3}, {4}, {5}", x, y, width, height, page, image) + " },";
                    }
                }

                return "{ " + string.Format("{0} {1} {2} {3} {4} {5} {6} {7} {8} {9} {10} {11} {12} {13}", identifier, passwordCert, userws, passwordws, ltv, stamp,
                    userstamp, passwordstamp, reason, location, test, visibleSignature, signature, base64) + " }";
            }

            return string.Empty;
        }

        private string GetBase64String(byte[] bytes)
        {
            return Convert.ToBase64String(bytes, 0, bytes.Length);
        }

        private string GetBase64String(Stream stream)
        {
            byte[] bytes;
            using (var memoryStream = new MemoryStream())
            {
                stream.CopyTo(memoryStream);
                bytes = memoryStream.ToArray();
            }

            return GetBase64String(bytes);
        }

        public XmlConfigOfWebserviceSignature GetConfigXml()
        {
            XmlConfigOfWebserviceSignature config = null;

            var serializer = new XmlSerializer(typeof(XmlConfigOfWebserviceSignature));

            var pathConfig = ConfigurationManager.AppSettings["configOfWebserviceSignature"];

            if (!string.IsNullOrEmpty(pathConfig))
            {
                pathConfig = string.Format("{0}{1}",AppDomain.CurrentDomain.BaseDirectory, pathConfig);
                 
                using (Stream stream = new FileStream(pathConfig, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var reader = XmlReader.Create(stream);

                    try
                    {
                        config = serializer.Deserialize(reader) as XmlConfigOfWebserviceSignature;
                    }
                    catch (FormatException)
                    {
                        config = null;
                    }
                }
            }

            return config;
        }

        [RequiresPermission("Edit")]
        public ActionResult ShowPopupSignPdfMec(SignPdfViewModel model)
        {

            var document = DocumentService.GetDocument(model.IdDocument);

            if (document != null)
            {
                Field field = null;

                if (int.TryParse(model.IdField, out int idField))
                {
                    field = CustomFieldService.GetField(idField);
                }

                if (field != null)
                {
                    var currentUser = UserService.GetUser(User.Identity.Name);
                    if (currentUser != null)
                    {
                        var graph = new SignPdfStringBuilder(field.MaxValue);

                        var fieldSignature = CustomFieldService.GetFieldValueContent(currentUser.Content, graph.SignatureGraph);
                        if (fieldSignature != null)
                        {
                            var pathSignImg = GetFilePathByFieldImage(fieldSignature.Value);
                            if (!string.IsNullOrEmpty(pathSignImg))
                            {
                                model.SignatureImageBase64 = "data:application/pdf;base64," + FileToBase64String(pathSignImg);
                            }
                            else
                            {
                                model.SignatureImageBase64 = string.Empty;
                            }

                        }
                        var signPdfBuilder = new SignPdfStringBuilder(field.MinValue);
                                              
                        model.SignatureType = this.Resource("Core, Mechanics");
                       
                    }

                    model.MainFileBase64 = "data:application/pdf;base64," + FileToBase64String(document.MainFile.Path);
                    model.MainFileName = document.MainFile.Name;
                }

                if (StateSignPdf.State.ContainsKey("StateSign_" + model.IdDocument))
                {
                    StateSignPdf.State["StateSign_" + model.IdDocument] = DateTime.Now;
                }
                else
                {
                    StateSignPdf.State.Add("StateSign_" + model.IdDocument, DateTime.Now);
                }
            }

            return View("~/Areas/Document/Views/SignPdf/PopupSignPdf.cshtml", model);
        }
        [RequiresPermission("Edit")]
        public ActionResult ShowPopupSignPdf(SignPdfViewModel model)
        {
            
            var document = DocumentService.GetDocument(model.IdDocument);

            if (document != null)
            {
                Field field = null;

                if (int.TryParse(model.IdField, out int idField))
                {
                    field = CustomFieldService.GetField(idField);
                }

                if (field != null)
                {
                    var currentUser = UserService.GetUser(User.Identity.Name);
                    if (currentUser != null)
                    {
                        var graph = new SignPdfStringBuilder(field.MaxValue);
                        
                        var fieldSignature = CustomFieldService.GetFieldValueContent(currentUser.Content, graph.SignatureGraph);
                        if (fieldSignature != null)
                        {
                            var pathSignImg = GetFilePathByFieldImage(fieldSignature.Value);
                            if (!string.IsNullOrEmpty(pathSignImg))
                            {
                                model.SignatureImageBase64 = "data:application/pdf;base64," + FileToBase64String(pathSignImg);
                            }
                            else
                            {
                                model.SignatureImageBase64 = string.Empty;
                            }

                        }
                        var signPdfBuilder = new SignPdfStringBuilder(field.MinValue);
                        string signatureType = string.Empty;
                        if (signPdfBuilder.SignatureType== "digital")
                        {
                            var _type = GetSignatureTypeInUser(signPdfBuilder, currentUser);
                            signatureType = string.IsNullOrEmpty(_type) ? signPdfBuilder.SignatureType : _type;
                        }
                        else
                        {
                            signatureType = signPdfBuilder.SignatureType;
                        }

                        switch (signatureType)
                        {
                            case "mechanics":
                                model.SignatureType = this.Resource("Core, Mechanics");
                                break;
                            case "mechanicsInfo":
                                model.SignatureType = this.Resource("Core, MechanicsInfo");
                                break;
                            case "digital":
                                model.SignatureType = this.Resource("Core, Digital");
                                break;                           
                        }                      
                    }

                    model.MainFileBase64 = "data:application/pdf;base64," + FileToBase64String(document.MainFile.Path);
                    model.MainFileName = document.MainFile.Name;
                }

                if (model.IsLockDocument)
                {
                    if (StateSignPdf.State.ContainsKey("StateSign_" + model.IdDocument))
                    {
                        StateSignPdf.State["StateSign_" + model.IdDocument] = DateTime.Now;
                    }
                    else
                    {
                        StateSignPdf.State.Add("StateSign_" + model.IdDocument, DateTime.Now);
                    }
                }
            }

            return View("~/Areas/Document/Views/SignPdf/PopupSignPdf.cshtml", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public ActionResult SignatureRejected(Guid idDocument, string idField)
        {
            StringBuilder errors = new StringBuilder();

            var result = false;
            var document = DocumentService.GetDocument(idDocument);

            if (document != null)
            {
                Field field = null;

                if (int.TryParse(idField, out int _idField))
                {
                    field = CustomFieldService.GetField(_idField);
                }

                if (field != null)
                {
                    var signPdfBuilder = new SignPdfStringBuilder(field.MinValue);

                    var fieldValueSignPdf = CustomFieldService.GetFieldValueContent(document, field.Code);
                    var currentUser = UserService.GetUser(User.Identity.Name);

                    if (fieldValueSignPdf != null)
                    {

                        if (ValidateNumberOfAttempts(fieldValueSignPdf))
                        {
                            TempData[MessageType.Success] = $"{this.Resource("Core, SignersLimitReached")}";
                            return Json(new { result = true });
                        }

                        if (currentUser != null)
                        {
                            var _type = GetSignatureTypeInUser(signPdfBuilder, currentUser);
                            signPdfBuilder.SignatureType = string.IsNullOrEmpty(_type) ? signPdfBuilder.SignatureType : _type;
                        }

                        var oldValue = fieldValueSignPdf.Value;
                        oldValue = DeleteUserInValue(oldValue);
                        var currentValue = $"State={false};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType={GetSignatureType(signPdfBuilder.SignatureType)}";

                        fieldValueSignPdf.Value = string.IsNullOrEmpty(oldValue) ? currentValue : $"{oldValue},{currentValue}";
                        CustomFieldService.SaveFieldValue(fieldValueSignPdf);

                        result = true;

                        AuditService.RegisterAccionWithMotive(User, document, EventAction.Update, this.Resource("Core, DocumentSignatureRejected", new string[] { $"{field.Name.SingleString}({field.Code})" }));

                        if (!string.IsNullOrEmpty(signPdfBuilder.AcivelyRejectSignature))
                        {
                            DoWorkflowAction(document.Id, signPdfBuilder.AcivelyRejectSignature, this.Resource("Core, SignatureRejected"));
                        }
                        else
                        {
                            TempData[MessageType.Success] = this.Resource("Core, SignatureRejected");
                        }
                    }
                }
                else
                {
                    errors.AppendLine(this.Resource("Core, FieldNotFound"));
                }
            }
            else
            {
                errors.AppendLine(this.Resource("Messages, DocumentWasNotFound"));
            }

            if (errors.Length > 0)
            {
                TempData[MessageType.Error] = this.Resource("Messages, WrongDatas") + " : " + errors.ToString();
            }
             RemoveStateSign(document.Id);
            return Json(new { result });
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public ActionResult RemoveSignatureRejected(Guid idDocument, int idField, string username)
        {
            var result = false;
            var message = "Error";

            var isPartnerOrAdmin = User.IsInRole(Role.Partner) || User.IsInRole(Role.Admin);

            if (isPartnerOrAdmin)
            {
                var document = DocumentService.GetDocument(idDocument);
                var field = CustomFieldService.GetField(idField);

                if (document != null && field != null)
                {
                    var fieldValue = CustomFieldService.GetFieldValueContent(document, field.Code);

                    if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.Value))
                    {
                        const string format = "State={0};Author={1};StampTime={2};SignatureType={3}";
                        var signers = fieldValue.Value.Split(',').Select(x => new SignatureStatusStringBuilder(x)).ToList();
                        var signer = signers.FirstOrDefault(x => x.Author == username);

                        if (signer != null)
                        {
                            if (bool.TryParse(signer.State, out bool state))
                            {
                                if (!state)
                                {
                                    signers = signers.Where(x => x.Author != username).ToList();
                                    var val = string.Join(",", signers.Select(x => string.Format(format, x.State, x.Author, x.StampTime, x.SignatureType)).ToList());

                                    fieldValue.Value = val;

                                    CustomFieldService.SaveFieldValue(fieldValue);

                                    result = true;
                                    message = string.Empty;
                                }
                                else
                                {
                                    message = this.Resource("core, OnlySignatureRejected");
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                message =  $"{this.Resource("core, RoleApprov")}: {Role.Partner} , {Role.Admin}";
            }

            return Json(new { result, message });
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public ActionResult GetStateSign(Guid id)
        {
            if (StateSignPdf.State.TryGetValue("StateSign_" + id, out DateTime state))
            {
                if (state.AddMinutes(3) < DateTime.Now)
                {
                    RemoveStateSign(id);
                   return Json(new { result = false });
                }
                return Json(new { result =true });
            }

            return Json(new { result = false });
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public void RemoveStateSign(Guid? id)
        {
            if (id.HasValue)
            {
                string key = "StateSign_" + id.Value;

                if (StateSignPdf.State.TryGetValue(key, out DateTime state))
                {
                    StateSignPdf.State.Remove(key);
                }
            }
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public ActionResult AddStateSign(Guid id)
        {
            if (StateSignPdf.State.ContainsKey("StateSign_" + id))
            {
                return Json(new { IsSuccessful = false, Msg = "El documento está siendo utilizado." });
            }
            else
            {
                StateSignPdf.State.Add("StateSign_" + id, DateTime.Now);
            }

            return Json(new { IsSuccessful = true, Msg = "" });
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("")]
        public ActionResult GetTooltip(Guid idDocument, int idField, string username)
        {
            var document = DocumentService.GetDocument(idDocument);

            if (document != null)
            {
                var fieldValue = document.FieldValues.FirstOrDefault(x => x.Field?.Id == idField);

                if (fieldValue != null)
                {
                    var val = fieldValue.Value?.Split(',').Select(x => new SignatureStatusStringBuilder(x)).ToList();
                    var stringBuilder = val.FirstOrDefault(x => x.Author == username);

                    if (stringBuilder != null)
                    {
                        var user = UserService.GetUser(stringBuilder.Author);
                        var fullName = user != null ? $"{user.FullName} ({user.UserName})" : stringBuilder.Author;
                        var stringState = bool.TryParse(stringBuilder.State, out bool state) ? state ? this.Resource("Core, Signed") : this.Resource("Core, Rejected") : "";
                        stringState = stringBuilder.SignatureType == "2" ? string.Format("{0} ({1})", stringState, this.Resource("Core, NoImage")) : stringState;

                        var result = "<table><tbody><caption style=\"background: none;border: none;\">" + this.Resource("Core, signature") + "</caption>";
                        const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                        if (string.IsNullOrEmpty(stringState))
                        {
                            result += string.Format(formatdivs, this.Resource("Core, LoginFailSingPdf"), stringBuilder.State);
                        }
                        else
                        {
                            result += string.Format(formatdivs, this.Resource("Core, State"), stringState);
                        }
                      
                       
                        result += string.Format(formatdivs, this.Resource("Core, User"), fullName);
                        result += string.Format(formatdivs, this.Resource("Core, Date"), stringBuilder.StampTime);
                        result += "</tbody></table>";

                        return Json(new { result = true, resultHTML = result });
                    }
                }
            }

            return Json(new { result = false });
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public ActionResult SaveSignatureValueInMetadata(Guid idDocument, string idField)
        {
            StringBuilder errors = new StringBuilder();

            var result = false;
            var document = DocumentService.GetDocument(idDocument);

            if (document != null)
            {
                Field field = null;

                if (int.TryParse(idField, out int _idField))
                {
                    field = CustomFieldService.GetField(_idField);
                }

                if (field != null)
                {
                    var signPdfBuilder = new SignPdfStringBuilder(field.MinValue);

                    var fieldValueSignPdf = CustomFieldService.GetFieldValueContent(document, field.Code);
                    var currentUserBuilder = GetUserInValue(fieldValueSignPdf.Value);
                    var currentUser = UserService.GetUser(User.Identity.Name);

                    if (fieldValueSignPdf != null)
                    {

                        if (ValidateNumberOfAttempts(fieldValueSignPdf))
                        {
                            TempData[MessageType.Success] = $"{this.Resource("Core, SignersLimitReached")}";
                            return Json(new { result = true });
                        }

                        if (currentUser != null)
                        {
                            var _type = GetSignatureTypeInUser(signPdfBuilder, currentUser);
                            signPdfBuilder.SignatureType = string.IsNullOrEmpty(_type) ? signPdfBuilder.SignatureType : _type;
                        }


                        var oldValue = fieldValueSignPdf.Value;
                        var currentValue = $"State={true};Author={User.Identity.Name};StampTime={DateTime.Now};SignatureType=2";

                        fieldValueSignPdf.Value = string.IsNullOrEmpty(oldValue) ? currentValue : $"{oldValue},{currentValue}";
                        CustomFieldService.SaveFieldValue(fieldValueSignPdf);

                        result = true;

                        AuditService.RegisterAccionWithMotive(User, document, EventAction.Update, this.Resource("Core, SignedDocumentMechanics", new string[] { $"{field.Name.SingleString}({field.Code})" }));

                        if (currentUserBuilder == null)
                        {
                            if (!string.IsNullOrEmpty(signPdfBuilder.ConfirmAndValidateSignature))
                            {
                                DoWorkflowAction(document.Id, signPdfBuilder.ConfirmAndValidateSignature, $"{this.Resource("Core, Document")} {this.Resource("Core, SigninComplete").ToLower()}");
                            }
                            else
                            {
                                TempData[MessageType.Success] = $"{this.Resource("Core, Document")} {this.Resource("Core, SigninComplete").ToLower()}";
                            }
                        }
                    }
                }
                else
                {
                    errors.AppendLine(this.Resource("Core, FieldNotFound"));
                }
            }
            else
            {
                errors.AppendLine(this.Resource("Messages, DocumentWasNotFound"));
            }

            if (errors.Length > 0)
            {
                TempData[MessageType.Error] = this.Resource("Messages, WrongDatas") + " : " + errors.ToString();
            }

            return Json(new { result });
        }

        private bool ValidateNumberOfAttempts(FieldValue fieldValue)
        {
            if (fieldValue != null)
            {
                var field = fieldValue.Field;
                var val = fieldValue.Value;

                if (field != null)
                {
                    var stringBuilder = new SignPdfStringBuilder(field.MinValue);

                    var attempts = val?.Split(',').ToList().Count;
                    attempts = attempts == null ? 0 : attempts;

                    var maxNum = int.TryParse(stringBuilder.MaxNumberOfSignature, out int maxNumberOfSignature) ? maxNumberOfSignature : 0;

                    if (maxNum > 0 && attempts >= maxNum)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private string FileToBase64String(string path)
        {
            var rep = RepositoryService.GetRepository(DocumentModule.DocumentRepository);
            var absolutePath = rep.GetFullPath(path);
            var bytes = System.IO.File.ReadAllBytes(absolutePath);
            return Convert.ToBase64String(bytes);
        }

        private byte[] FileToBytes(string path)
        {
            var rep = RepositoryService.GetRepository(DocumentModule.DocumentRepository);
            var absolutePath = rep.GetFullPath(path);
            return System.IO.File.ReadAllBytes(absolutePath);
        }

        private string GetFilePath(string path)
        {
            var rep = RepositoryService.GetRepository(DocumentModule.DocumentRepository);
            return rep.GetFullPath(path);
        }

        private string GetFilePathByFieldImage(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                var file = id.IsGuid() ? ContentService.GetFile(new Guid(id)) : ContentService.GetFile(id);
                var rep = RepositoryService.GetRepository(FileRepository.CustomFileRepository);

                return file != null ? rep.GetFullPath(file.Path) : string.Empty;
            }

            return string.Empty;
        }

        private static HtmlHelper GetHtmlHelper(Controller controller)
        {
            var viewContext = new ViewContext(controller.ControllerContext, new FakeView(), controller.ViewData, controller.TempData, TextWriter.Null);
            return new HtmlHelper(viewContext, new ViewPage());
        }

        private void DoWorkflowAction(Guid idDocument, string action, string sucessMsj = "")
        {
            var document = DocumentService.GetDocument(idDocument);

            if (document != null)
            {
                var oldState = document.WorkflowState;

                if (action.Equals("[[ResetWorkflow]]"))
                {
                    DocumentService.ResetWorkflow(document, document.Id, User);
                }
                else
                {
                    var transitions = WorkflowService.GetWorkflowTransitions(User, document, null)
                        .Where(x => new Regex(@"^" + action + "$").IsMatch(x.TransitionName))
                        .ToList();

                    if (transitions.Any())
                    {
                        var transitionsInfo = transitions.Where(x => !x.GuardFails);
                        if (transitionsInfo.Any())
                        {
                            var transitionInfo = transitionsInfo.First();

                            var context = new WorkflowContextBase(document.WorkflowState, transitionInfo.TransitionName, User)
                            {
                                Comments = new CultureString(CultureInfo.CurrentUICulture.Name, string.Empty),
                                Content = document
                            };

                            var result = WorkflowService.ExecuteWorkflow(document, context);

                            if (!result.IsSuccess)
                            {
                                TempData[MessageType.Error] = $"{sucessMsj}<br>{ApiCommonErrors.NotExecutedAction}";
                            }
                            else
                            {
                                var message = !string.IsNullOrEmpty(result.Message) ? result.Message : this.Resource("Document, UpdatedState", document.Title.SingleString, this.Resource("Workflow, " + oldState), this.Resource("Workflow, " + document.WorkflowState).SanitizeWorkflow());
                                TempData[MessageType.Success] = $"{sucessMsj}<br>{message}";
                            }
                        }
                        else
                        {
                            TempData[MessageType.Error] = $"{sucessMsj}<br>{string.Format(ApiCommonErrors.GuardFailMessage, transitions.First().GuardFailMessage)}";
                        }
                    }
                    else
                    {
                        TempData[MessageType.Error] = $"{sucessMsj}<br>{string.Format(ApiCommonErrors.InvalidTransitionName, action)}";
                    }
                }
            }
        }

        private SignatureStatusStringBuilder GetUserInValue(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var username = HttpContext.User.Identity.Name;
                var signersList = value.Split(',').Select(x => new SignatureStatusStringBuilder(x)).ToList();

                return signersList?.FirstOrDefault(x => x.Author == username);
            }

            return null;
        }
        private string DeleteUserInValue(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var username = HttpContext.User.Identity.Name;
                var signersList = value.Split(',').Select(x => new SignatureStatusStringBuilder(x)).ToList();
                signersList.Remove(signersList?.FirstOrDefault(x => x.Author == username));
                string currentValue = string.Empty;
                foreach (var item in signersList)
                {
                    currentValue += $"State={item.State};Author={item.Author};StampTime={item.StampTime};SignatureType={item.SignatureType},";                   
                }
               currentValue = currentValue.TrimEnd(',');
                return currentValue;
            }

            return string.Empty;
        }

        private string GetSignatureType(string type)
        {
            if (!string.IsNullOrEmpty(type))
            {
                if (type.ToLower() == "mechanics") return "1";
                if (type.ToLower() == "digital") return "0";
            }

            return null;
        }

        private string GetSignatureTypeInUser(SignPdfStringBuilder signPdfBuilder, User currentUser)
        {
            if (signPdfBuilder != null && currentUser != null)
            {
                if (!string.IsNullOrEmpty(signPdfBuilder.CodeFieldSignatureType))
                {
                    var fieldTypeSignature = CustomFieldService.GetField(signPdfBuilder.CodeFieldSignatureType);
                    if (fieldTypeSignature != null)
                    {
                        var fieldValueTypeSignature = CustomFieldService.GetFieldValueContent(currentUser.Content, fieldTypeSignature.Code);
                        if (fieldTypeSignature != null && !string.IsNullOrEmpty(fieldValueTypeSignature.Value))
                        {
                            if (bool.TryParse(fieldValueTypeSignature.Value, out bool _typeSign))
                            {
                                return _typeSign ? "digital" : "mechanics";
                            }
                        }
                    }
                }
            }

            return null;
        }

    }
}

public class SignPdfPosition
{
    public float PosX { get; set; }
    public float PosY { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public int CurrentPage { get; set; }
}