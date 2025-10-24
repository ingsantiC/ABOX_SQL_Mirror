namespace Adapting.Network.Controllers
{
    using System;
    using System.IO;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Common.Exceptions;
    using Common.XmlRpc.Tools;
    using Common.Util;
    using Core.Contents;
    using Core.Events;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Extensions;
    using File = Core.Contents.File;
	using System.Linq;
	using Microsoft.Practices.ServiceLocation;

    using System.Text.RegularExpressions;
    using Helpers.Parsers;
    using MsgReader;
    using Syncfusion.HtmlConverter;
    using Syncfusion.Pdf;
    using Syncfusion.Pdf.Graphics;
    using Syncfusion.Pdf.HtmlToPdf;
    using Syncfusion.Pdf.Interactive;
    using Syncfusion.WebKitHtmlConverter;
    using Syncfusion.Presentation;
    using Syncfusion.DocIO.DLS;
    using Syncfusion.DocToPDFConverter;
    using Syncfusion.OfficeChartToImageConverter;
    using Syncfusion.PresentationToPdfConverter;
    using Syncfusion.ExcelToPdfConverter;
    using Syncfusion.XlsIO;
    using System.Configuration;
    using Adapting.Core.Template;
    using Adapting.Common.Messaging;
    using System.Collections.Generic;
    using Adapting.Core.Metadata;
    using System.Globalization;
    using System.Threading;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Web.Models;


    [HandleResourceNotFound("Error", Order = 1)]
    [HandleUnauthorizedContent(Order = 2)]
    [ValidateInput(false)]
    public class FileController : Controller
    {
        private readonly IRepositoryService repositoryService;
        private readonly IContentService contentsService;
        public IAuthorizationService AuthorizationService { get; set; }

        public IFileService _fileService;
        public IFileService FileService
        {
            get { return _fileService ?? (_fileService = ServiceLocator.Current.GetInstance<IFileService>()); }
        }

        private ITemplateService templateService;
        private ITemplateService TemplateService
        {
            get
            {
                return this.templateService ??
                       (this.templateService = ServiceLocator.Current.GetInstance<ITemplateService>());
            }
        }

        public IRepositoryService RepositoryService { get; set; }

        public IContentService ContentService { get; set; }

        public FormCollection Form { get; protected set; }
        public FileController(IRepositoryService repositoryService, IContentService contentsService)
        {
            this.repositoryService = repositoryService;
            this.contentsService = contentsService;
        }

        public ActionResult GetFile(string id, string repository)
        {
            var valueKey = HttpContext.Request.RawUrl;
            if (!string.IsNullOrEmpty(valueKey) && (valueKey.ToLower().Contains("when") || valueKey.ToLower().Contains("host_name") || valueKey.ToLower().Contains("end") || valueKey.ToLower().Contains("random") || valueKey.ToLower().Contains("select+")))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }


            if (string.IsNullOrEmpty(repository))
            {
                throw new ArgumentNullException(nameof(repository));
            }

            if (repository.ToLower() != "siteviewlogos")
            {
                if (HttpContext.User != null && !HttpContext.User.Identity.IsAuthenticated)
                {
                    throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
                }
            }

            var rep = repositoryService.GetRepository(repository);

            if (rep == null)
            {
                throw new ResourceNotFoundException(typeof(FileRepository), id);
            }

            return GetFileWithoutAuth(id, repository, false, false);
        }        
      
        public ActionResult GetFileByPath(string filePath, string repository, string mimeType = "")
        {

            if (string.IsNullOrEmpty(repository))
            {
                throw new ArgumentNullException(nameof(repository));
            }

            var fileName = "";
            var fileMime = "";

            if (!mimeType.IsNullOrEmpty())
            {
                fileMime = mimeType;
            }
            else
            {
                fileMime = MimeHelper.MimeType(filePath);
            }
            if (filePath.StartsWith("\\")) filePath = filePath.Remove(0, 1);
            fileName = Path.GetFileName(filePath);

            var rep = repositoryService.GetRepository(repository);                         
            var content = rep.GetContent(filePath);       
                    
            if (content == null)
            {
                return Content($"<script type=\"text/javascript\"> alert(\"{this.Resource("Core, NotFoundFile")}\") </script>");
            }

            return File(content, fileMime, fileName);

        }

        public ActionResult GetFileWithoutMarkAsDownloaded(string id, string repository)
        {
            return GetFileWithoutAuth(id, repository, false, true);
        }

        public ActionResult GetFileWithoutAuth(string id, string repository, string tempAuthentication, bool onlyShow)
        {
            var actualtoken = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
            int tokentime;
            if (!string.IsNullOrWhiteSpace(tempAuthentication) && int.TryParse(tempAuthentication, out tokentime))
            {
                if (actualtoken - tokentime < 20)
                {
                    return GetFileWithoutAuth(id, repository, true, true);
                }
            }
            throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
        }

        private ActionResult GetFileWithoutAuth(string id, string repository, bool withoutAuthentication, bool onlyShow)
        {
            try
            {
                if (string.IsNullOrEmpty(repository))
                {
                    throw new ArgumentNullException(nameof(repository));
                }

                var rep = repositoryService.GetRepository(repository);

                if (rep == null)
                {
                    throw new ResourceNotFoundException(typeof(FileRepository), id);
                }

                var file = new File();

                file = id.IsGuid() ? contentsService.GetFile(new Guid(id)) : contentsService.GetFile(id);

                var e = new GetFileEventArgs { Content = file, User = this.User };

                if (!withoutAuthentication)
                {
                    OnBeforeGetFile(file, e);

                    if (e.Cancel)
                    {
                        throw new OperationNotPossibleException(e.Message);
                    }
                }

                if (file == null)
                {
                    throw new ResourceNotFoundException(typeof(File), id);
                }

                if (!withoutAuthentication)
                {

                    if (file.Parent == null)
                    {
                        this.CheckPermissions(file, ContentPermissionType.View);
                    }
                    else
                    {
                        if (file.Parent.GetType() != typeof (OrganizationContent) &&
                            file.Parent.GetType() != typeof (UserContent))
                        {
                            this.CheckPermissions(file.Parent as StaticContent, ContentPermissionType.View);
                        }
                    }
                }

                var content = rep.GetContent(file.Path);

                if (content == null)
                {
                    throw new ResourceNotFoundException(typeof(File), id);
                }
            
                // TODO :: con esta solución los caracteres con acentos o carácteres raros los sustitye por "_", buscar otra solución
                var name = Encoding.ASCII.GetString(Encoding.Convert(Encoding.UTF8, Encoding.ASCII,
                                                                     Encoding.UTF8.GetBytes(file.Name)));

                var fileName = name;

                if (file.Parent != null && !onlyShow && file.Parent.GetType().ToString() == "Adapting.Document.Domain.Document")
                {
                    var ext = Path.GetExtension(file.Path);
                    if (ext != null && ext.ToLower().Contains("xlsx"))
                    {
                        content.Close();
                        FileService.FillXlsxDocumentProperties(file, rep);
                        content = rep.GetContent(file.Path);
                    }
                    else
                    {
                        if (ext != null && ext.ToLower().Contains("docx"))
                        {
                            content.Close();
                            FileService.FillDocxDocumentProperties(file, rep);
                            content = rep.GetContent(file.Path);
                        }
                    }
                }

                if (!name.Contains(Path.GetExtension(file.Path)))
                {
                    fileName = string.Format("{0}{1}", name, Path.GetExtension(file.Path));
                
                }

                if(!onlyShow)
                    MarkAsDownloaded(file);

                return this.File(content, file.MimeType, fileName);
            }
            catch (Exception e)
            {
                var model = new NotFoundViewModel
                { PageInfo = new PageInfo { Title = this.Resource("Core, Error500") } };
                model.Host = this.HttpContext.Server.MachineName;
                model.Error = e.Message;
                model.TypeError = e.GetType().Name.ToString();
                model.Code = this.HttpContext.Response.StatusCode;
                //Buscar la manera de convertir un objeto de tipo HttpContextBase a un HttpContext para poder obtener el Log
                model.IdElmah = string.Empty;
                var result = new ViewResult
                {
                    ViewName = "InternalServerError",
                    ViewData = new ViewDataDictionary<NotFoundViewModel>(model),
                    TempData = this.TempData
                };
                return result;
            }
        }

        public ActionResult StreamVideo(string id, string repository,string userToken)
        {
            if (string.IsNullOrEmpty(userToken))
            {
                throw new ArgumentNullException(nameof(userToken));
            }
        
            if (!AutoLoginClientCache.Instance.IsValidSession(userToken))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            if (string.IsNullOrEmpty(repository))
            {
                throw new ArgumentNullException(nameof(repository));
            }

            var rep = repositoryService.GetRepository(repository);

            if (rep == null)
            {
                throw new ResourceNotFoundException(typeof(FileRepository), id);
            }

            var file = new File();

            file = id.IsGuid() ? contentsService.GetFile(new Guid(id)) : contentsService.GetFile(id);

            if (file == null)
            {
                throw new ResourceNotFoundException(typeof(File), id);
            }

            if(User.Identity.IsAuthenticated)
            {
                if (file.Parent == null)
                {
                    this.CheckPermissions(file, ContentPermissionType.View);
                }
                else
                {
                    if (file.Parent.GetType() != typeof(OrganizationContent) && file.Parent.GetType() != typeof(UserContent))
                    {
                        this.CheckPermissions(file.Parent as StaticContent, ContentPermissionType.View);
                    }
                }
            }


            var content = rep.GetContent(file.Path);

            if (content == null)
            {
                throw new ResourceNotFoundException(typeof(File), id);
            }

            // TODO :: con esta solución los caracteres con acentos o carácteres raros los sustitye por "_", buscar otra solución
            var name = Encoding.ASCII.GetString(Encoding.Convert(Encoding.UTF8, Encoding.ASCII,
                                                                 Encoding.UTF8.GetBytes(file.Name)));

            var fileName = name;

            if (!name.Contains(Path.GetExtension(file.Path)))
            {
                fileName = string.Format("{0}{1}", name, Path.GetExtension(file.Path));
            }

            return this.File(content, file.MimeType, fileName);
        }

        public ActionResult GetImage(Guid id, string repository, string maxWidth = "", string maxHeight = "", string defaultId = "")
        {
            var valueKey = HttpContext.Request.RawUrl;
            if (!string.IsNullOrEmpty(valueKey) && (valueKey.ToLower().Contains("when") || valueKey.ToLower().Contains("host_name") || valueKey.ToLower().Contains("random") || valueKey.ToLower().Contains("select+")))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            Guid parsedDefaultId = Guid.Empty;
            if (!string.IsNullOrEmpty(defaultId) && !Guid.TryParse(defaultId, out parsedDefaultId))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            int width = 0;
            int height = 0;

            if (!string.IsNullOrEmpty(maxWidth) && !int.TryParse(maxWidth, out width))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            if (!string.IsNullOrEmpty(maxHeight) && !int.TryParse(maxHeight, out height))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }


            if (string.IsNullOrEmpty(repository))
            {
                throw new ArgumentNullException(nameof(repository));
            }

            if(repository.ToLower() != "siteviewlogos")
            {
                if (HttpContext.User != null && !HttpContext.User.Identity.IsAuthenticated)
                {
                    throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
                }
            }

            var rep = repositoryService.GetRepository(repository);

            if (rep == null)
            {
                throw new ResourceNotFoundException(typeof(FileRepository), id);
            }

            var file = contentsService.GetFile(id);

            if (file == null)
            {
                file = contentsService.GetFile(parsedDefaultId);

               if (file == null)
               {
                    throw new ResourceNotFoundException(typeof(File), id);
               }
            }

            if (file.Parent == null)
            {
                this.CheckPermissions(file, ContentPermissionType.View);
            }
            else
            {
                if (file.Parent.GetType() != typeof(OrganizationContent) || file.Parent.GetType() != typeof(UserContent))
                {
                    this.CheckPermissions(file.Parent as StaticContent, ContentPermissionType.View);
                }
            }

            Stream content;

            var mimeType = file.MimeType;

            if (width > 0 || height > 0)
            {
                var resizer = new ImageResizer(width, height);

                var imageStream = rep.GetContent(file.Path);

                if (imageStream == null)
                {
                    throw new ResourceNotFoundException(typeof(File), file.Id);
                }

                content = resizer.Resize(imageStream);
                imageStream.Close();

                mimeType = MimeHelper.MimeType(".png");
            }
            else
            {
                content = rep.GetContent(file.Path);
            }

            if (content == null)
            {
                throw new ResourceNotFoundException(typeof(File), file.Id);
            }

            // TODO :: con esta solución los caracteres con acentos o carácteres raros los sustitye por "_", buscar otra solución
            var name = Encoding.ASCII.GetString(Encoding.Convert(Encoding.UTF8, Encoding.ASCII,
                                                                 Encoding.UTF8.GetBytes(file.Name)));

            MarkAsDownloaded(file);

            return this.File(content, mimeType, name);
        }

        public JsonResult CheckFileHash(Guid id)
        {
            var file = contentsService.GetFile(id);

            var recalculatedHash = contentsService.CalculateFileHash(file);

            if (recalculatedHash == file.Hash)
            {
                return Json(true);
            }

            return Json(false);
        }

        [Obsolete("No usar este conversor ya que no disponemos de librerías adecuadas. Usar GetSwf.")]
        public ActionResult RenderPage(Guid id, int page)
        {
            throw new HttpException(404, "Función no implementada.");
        }

        //[Obsolete("No usar este conversor ya que no disponemos de librerías adecuadas. Usar GetSwf.")]
        public FileContentResult GetPdf(Guid id)
        {
            return GetPdfWithMarkAsDowloaded(id, true);
        }

        public FileContentResult GetPdfWithoutMarkAsDowloaded(Guid id)
        {
            return GetPdfWithMarkAsDowloaded(id, false);
        }

        #region visor con valores invertidos
        public FileContentResult ViewPdfWithMarkAsDowloaded(string id, string idFile, bool markAsDownloaded = false)
        {
            Guid.TryParse(idFile, out var fileId);
            var file = contentsService.GetFile(fileId);
            if (file.Parent == null)
            {
                this.CheckPermissions(file, ContentPermissionType.View);
            }
            else
            {
                if (!this.AuthorizationService.CheckStaticAccess("View", this.User, file.Parent))
                {
                    throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent_Documents"));
                }
            }

            if (file == null)
            {
                throw new NullReferenceException("No se encuentra el fichero con id: " + fileId);
            }

            var repository = repositoryService.GetRepository(file.RepositoryName).RootPath;
            var newFileName = Path.ChangeExtension(file.Path, ".pdf");
            var newPath = Path.Combine(repository, newFileName);
            var ext = Path.GetExtension(file.Path.ToLower());

            HashSet<string> allowedExtensions = new HashSet<string>
            {
                 ".mht", ".mhtml", ".html", ".eml", ".msg", ".tif", ".tiff", ".png", ".doc", ".docx",
                 ".ppt", ".pptx", ".pps", ".ppsx", ".xls", ".xlsx", ".xlsm", ".csv", ".jpg"
            };


            if (allowedExtensions.Contains(ext))
            {
                var path = Path.Combine(repository, file.Path);
                if (System.IO.File.Exists(path))
                {
                    var tempPath = repositoryService.GetRepository(FileRepository.TempRepository).RootPath;
                    switch (Path.GetExtension(file.Path.ToLower()))
                    {
                        case ".mht":
                        case ".mhtml":
                            var pdfMht = MhtmlToPdf(path, ref tempPath);
                            if (pdfMht != null)
                            {
                                return File(pdfMht, "application/pdf");
                            }
                            break;
                        case ".eml":
                        case ".msg":
                            var pdfEml = MailToPdf(path, ref tempPath);
                            if (pdfEml != null)
                            {
                                return File(pdfEml, "application/pdf");
                            }
                            break;
                        case ".html":
                            var pdfHtml = GetAsPdf(path);
                            if (pdfHtml != null)
                            {
                                return File(pdfHtml, "application/pdf");
                            }
                            break;
                        case ".jpg":
                        case ".png":
                        case ".tif":
                        case ".tiff":

                            var pdfTif = TifToPdf(path, ref tempPath);
                            if (pdfTif != null)
                            {
                                return File(pdfTif, "application/pdf");
                            }
                            break;
                        case ".docx":
                        case ".doc":
                            var pdfDoc = DocToPdf(path, ref tempPath, ext);
                            if (pdfDoc != null)
                            {
                                return File(pdfDoc, "application/pdf");
                            }
                            break;
                        case ".pps":
                        case ".ppsx":
                        case ".ppt":
                        case ".pptx":
                            var pdfPres = PptToPdf(path, ref tempPath);
                            if (pdfPres != null)
                            {
                                return File(pdfPres, "application/pdf");
                            }
                            break;
                        case ".xls":
                        case ".xlsx":
                        case ".xlsm":
                            var pdfXls = XlsToPdf(path, ref tempPath, ext);
                            if (pdfXls != null)
                            {
                                return File(pdfXls, "application/pdf");
                            }
                            break;
                        case ".csv":
                            var pdfCsv = CsvToPdf(path, ref tempPath, ext);
                            if (pdfCsv != null)
                            {
                                return File(pdfCsv, "application/pdf");
                            }
                            break;
                        default:
                            throw new HttpException(404, "Formato no soportado");
                    }
                }

            }
            else
            {
                if (System.IO.File.Exists(newPath))
                {
                    if (markAsDownloaded) { MarkAsDownloaded(file); };

                    byte[] buff = null;

                    using (FileStream fs = new FileStream(newPath, FileMode.Open))
                    {
                        BinaryReader br = new BinaryReader(fs);
                        long numBytes = new FileInfo(newPath).Length;
                        buff = br.ReadBytes((int)numBytes);
                    }
                   
                    return File(buff, "application/pdf");
                }
            }

            throw new HttpException(404, "Formato no soportado");
        }


        #endregion


        public FileContentResult GetPdfWithMarkAsDowloaded(Guid id, bool markAsDownloaded)
        {
            var file = contentsService.GetFile(id);

            if (file == null)
            {
                throw new NullReferenceException("No se encuentra el fichero con id: " + id);
            }

            if (file.Parent == null)
            {
                this.CheckPermissions(file, ContentPermissionType.View);
            }
            else
            {
                if (!this.AuthorizationService.CheckStaticAccess("View", this.User, file.Parent))
                {
                    throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent_Documents"));
                }
            }

            var repository = repositoryService.GetRepository(file.RepositoryName).RootPath;
            var ext = Path.GetExtension(file.Path).ToLower();
            HashSet<string> allowedExtensions = new HashSet<string>
            {
                 ".mht", ".mhtml", ".html", ".eml", ".msg", ".tif", ".tiff", ".png",
                 ".doc", ".docx", ".ppt", ".pptx", ".pps", ".ppsx", ".xls", ".xlsx",
                 ".xlsm", ".csv", ".jpg"
            };

            if (allowedExtensions.Contains(ext))
            {
                var newPath = Path.Combine(repository, file.Path);
                if (System.IO.File.Exists(newPath))
                {
                    var tempPath = repositoryService.GetRepository(FileRepository.TempRepository).RootPath;
                    switch (Path.GetExtension(file.Path).ToLower())
                    {
                        case ".mht":
                        case ".mhtml":
                            var pdfMht = MhtmlToPdf(newPath, ref tempPath);
                            if (pdfMht != null)
                            {
                                return File(pdfMht, "application/pdf");
                            }
                            break;
                        case ".eml":
                        case ".msg":
                            var pdfEml = MailToPdf(newPath, ref tempPath);
                            if (pdfEml != null)
                            {
                                return File(pdfEml, "application/pdf");
                            }
                            break;
                        case ".html":
                            var pdfHtml = GetAsPdf(newPath);
                            if (pdfHtml != null)
                            {
                                return File(pdfHtml, "application/pdf");
                            }
                            break;
                        case ".jpg":
                        case ".png":
                        case ".tif":
                        case ".tiff":
                        
                            var pdfTif = TifToPdf(newPath, ref tempPath);
                            if (pdfTif != null)
                            {
                                return File(pdfTif, "application/pdf");
                            }
                            break;
                        case ".docx":
                        case ".doc":
                            var pdfDoc = DocToPdf(newPath, ref tempPath, ext);
                            if (pdfDoc != null)
                            {
                                return File(pdfDoc, "application/pdf");
                            }
                            break;
                        case ".pps":
                        case ".ppsx":
                        case ".ppt":
                        case ".pptx":
                            var pdfPres = PptToPdf(newPath, ref tempPath);
                            if (pdfPres != null)
                            {
                                return File(pdfPres, "application/pdf");
                            }
                            break;
                        case ".xls":
                        case ".xlsx":
                        case ".xlsm":
                            var pdfXls = XlsToPdf(newPath, ref tempPath,ext);
                            if (pdfXls != null)
                            {
                                return File(pdfXls, "application/pdf");
                            }
                            break;
                        case ".csv":
                            var pdfCsv = CsvToPdf(newPath, ref tempPath, ext);
                            if (pdfCsv != null)
                            {
                                return File(pdfCsv, "application/pdf");
                            }
                            break;
                        default:
                            throw new HttpException(404, "Formato no soportado");
                    }
                }
                
            }
            else
            {
                if (System.IO.File.Exists(file.Path))
                {
                    if (markAsDownloaded) { MarkAsDownloaded(file); };

                    byte[] buff = null;

                    using (FileStream fs = new FileStream(file.Path, FileMode.Open))
                    {
                        BinaryReader br = new BinaryReader(fs);
                        long numBytes = new FileInfo(file.Path).Length;
                        buff = br.ReadBytes((int)numBytes);
                    }

                    return File(buff, "application/pdf");
                }
            }

            throw new HttpException(404, "Formato no soportado");
        }

        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]       
        public string GetPdfTemplateDowloaded(string idFileTemplate, string nameTemplate , string body)
        {
            Guid.TryParse(idFileTemplate, out var templateId);
            var template = TemplateService.GetTemplate(templateId);
            File file = null;
            if (template != null)
            {
                 file = template.TemplateFiles.FirstOrDefault();
                 file = EditTemplate(file, body);
            }
            else 
            {
                if (templateId != null && !string.IsNullOrEmpty(nameTemplate))
                {
                     
                    var documentPath = string.Format("{0}{1}_{2}",
                                             RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).
                                                 RootPath,
                                             templateId, nameTemplate);
                    Stream stream = RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).GetContent(documentPath);

                    var loadFile = new File
                    {
                        Size = stream.Length,
                        MimeType = MimeHelper.MimeType(documentPath),
                        Code = string.Format("{0}-{1}", templateId, DateTime.Now.Ticks),
                        Path = Path.GetFileName(documentPath),
                        Name = Path.GetFileName(documentPath).Split('.').First(),
                        RepositoryName = FileRepository.TempRepository,
                        DateCreated = DateTime.Now.ToUniversalTime()
                    };

                    var copyFile = loadFile.Clone();
                    stream.Close();

                    var fileLoaded = copyFile as File;

                    file = EditLoadTemplate(fileLoaded, documentPath, body);
                }
            
            }

            if (file == null)
            {
                throw new NullReferenceException("No se encuentra el fichero con id: " + templateId);
            }

            
            if (file.Parent == null)
            {
                this.CheckPermissions(file, ContentPermissionType.View);
            }
            else
            {
                if (!this.AuthorizationService.CheckStaticAccess("View", this.User, file.Parent))
                {
                    throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent_Documents"));
                }
            }

            var repository = repositoryService.GetRepository(file.RepositoryName).RootPath;

            var newFileName = Path.ChangeExtension(file.Path, ".pdf");

            var newPath = Path.Combine(repository, newFileName);

            var ext = Path.GetExtension(file.Path.ToLower());

            HashSet<string> allowedExtensions = new HashSet<string>
            {
                 ".mht", ".mhtml", ".html", ".eml", ".msg", ".tif", ".tiff", ".png", ".doc", ".docx",
                 ".ppt", ".pptx", ".pps", ".ppsx", ".xls", ".xlsx", ".xlsm", ".csv", ".jpg"
            };


            if (allowedExtensions.Contains(ext))
            {
                var path = Path.Combine(repository, file.Path);
                if (System.IO.File.Exists(path))
                {
                    var tempPath = repositoryService.GetRepository(FileRepository.TempRepository).RootPath;
                    switch (Path.GetExtension(file.Path.ToLower()))
                    {
                        case ".mht":
                        case ".mhtml":
                            var pdfMht = MhtmlToPdf(path, ref tempPath);
                            if (pdfMht != null)
                            {
                                string myBase64Byte = Convert.ToBase64String(pdfMht);
                                return myBase64Byte;
                            }
                            break;
                        case ".eml":
                        case ".msg":
                            var pdfEml = MailToPdf(path, ref tempPath);
                            if (pdfEml != null)
                            {
                                string myBase64Byte = Convert.ToBase64String(pdfEml);
                                return myBase64Byte;
                            }
                            break;
                        case ".html":
                            var pdfHtml = GetAsPdf(path);
                            if (pdfHtml != null)
                            {
                                string myBase64Byte = Convert.ToBase64String(pdfHtml);
                                return myBase64Byte;
                            }
                            break;
                        case ".jpg":
                        case ".png":
                        case ".tif":
                        case ".tiff":

                            var pdfTif = TifToPdf(path, ref tempPath);
                            if (pdfTif != null)
                            {
                                string myBase64Byte = Convert.ToBase64String(pdfTif);
                                return myBase64Byte;
                            }
                            break;
                        case ".docx":
                        case ".doc":
                            var pdfDoc = DocToPdf(path, ref tempPath, ext);
                            if (pdfDoc != null)
                            {
                                string myBase64Byte = Convert.ToBase64String(pdfDoc);
                                return myBase64Byte;
                            }
                            break;
                        case ".pps":
                        case ".ppsx":
                        case ".ppt":
                        case ".pptx":
                            var pdfPres = PptToPdf(path, ref tempPath);
                            if (pdfPres != null)
                            {
                                string myBase64Byte = Convert.ToBase64String(pdfPres);
                                return myBase64Byte;
                            }
                            break;
                        case ".xls":
                        case ".xlsx":
                        case ".xlsm":
                            var pdfXls = XlsToPdf(path, ref tempPath, ext);
                            if (pdfXls != null)
                            {
                                string myBase64Byte = Convert.ToBase64String(pdfXls);
                                return myBase64Byte;
                            }
                            break;
                        case ".csv":
                            var pdfCsv = CsvToPdf(path, ref tempPath, ext);
                            if (pdfCsv != null)
                            {
                                string myBase64Byte = Convert.ToBase64String(pdfCsv);
                                return myBase64Byte;
                            }
                            break;
                        default:
                            throw new HttpException(404, "Formato no soportado");
                    }
                }


            }
            else
            {
                if (System.IO.File.Exists(newPath))
                {
                    byte[] buff = null;

                    using (FileStream fs = new FileStream(newPath, FileMode.Open))
                    {
                        BinaryReader br = new BinaryReader(fs);
                        long numBytes = new FileInfo(newPath).Length;
                        buff = br.ReadBytes((int)numBytes);
                    }
                }
            }

            throw new HttpException(404, "Formato no soportado");
        }

        public string BindModel(ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            string body  = helper.BindText("bodyTemplate");

            return body;
        }

        public File EditTemplate(File templateFile, string body = "")
        {
            if (templateFile != null)
            {
                var values = new List<TemplateFieldValue>();

                var templateType = Path.GetExtension(templateFile.Path);

                var fieldValuesOfTemplate = new Dictionary<string, FieldValue>();
                //Se añade la body a piñon
                values.Add(new TemplateFieldValue("html", "this.body", body));


                // Se establece documentPath
                var documentPath = SetDocumentPath(templateFile);

                // Se aplica el proceso del motor de plantillas
                ApplyTemplate(templateType, templateFile, documentPath, values, false);

                // Se crea y guarda el anexo principal del documento
                templateFile = CreateAndSaveDocumentFile(documentPath, templateFile.Code);
            }

            return templateFile;
        }

        public File EditLoadTemplate(File templateFile, string documentPath , string body = "")
        {

                var values = new List<TemplateFieldValue>();

                var templateType = Path.GetExtension(templateFile.Path);

                //Se añade la body a piñon
                values.Add(new TemplateFieldValue("html", "this.body", body));

               // Se aplica el proceso del motor de plantillas
               ApplyTemplateLoad(templateType, templateFile, documentPath, values, false);

                var templateName = string.Format("{0}{1}",
                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).
                      RootPath, "Template" + templateFile.Path);
            // Se crea y guarda el anexo principal del documento
            templateFile = CreateAndSaveDocumentFile(templateName, templateFile.Code);

            return templateFile;
        }

        private File CreateAndSaveDocumentFile(string documentPath, string code)
        {
            var ext = Path.GetExtension(documentPath);

            Stream stream = RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).GetContent(documentPath);

            var file = new File
            {
                Size = stream.Length,
                MimeType = MimeHelper.MimeType(documentPath),
                Code = string.Format("{0}-{1}", code, DateTime.Now.Ticks),
                Path = Path.GetFileName(documentPath),
                Name = Path.GetFileName(documentPath).Split('.').First(),
                RepositoryName = FileRepository.TempRepository,
                DateCreated = DateTime.Now.ToUniversalTime()
            };

            var copyFile = file.Clone();
            stream.Close();
            return copyFile as File;
        }
        private string SetDocumentPath(File file)
        {
            var documentName = string.Format("{0}{1}_{2}",
                                             RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).
                                                 RootPath,
                                             file.Id, file.Name);

            var documentPath = documentName;
            return documentPath;
        }

        private void ApplyTemplate(string templateType, File templateFile, string documentPath, List<TemplateFieldValue> values, bool isDynamicTemplate)
        {
            var engine = TemplateEngineFactory.GetTemplateEngine(templateType);

            var templateName = "";

            if (isDynamicTemplate)
            {
                templateName = string.Format("{0}{1}",
                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).
                        RootPath,
                    templateFile.Path);
            }
            else
            {
                templateName = string.Format("{0}{1}",
                    RepositoryService.GetRepository(NetworkModule.TemplateRepository).
                        RootPath,
                    templateFile.Path);
            }

            engine.ApplyTemplate(templateName, documentPath, values);
        }

        private void ApplyTemplateLoad(string templateType, File templateFile, string documentPath, List<TemplateFieldValue> values, bool isDynamicTemplate)
        {
            var engine = TemplateEngineFactory.GetTemplateEngine(templateType);

            var templateName = "";

            if (isDynamicTemplate)
            {
                templateName = string.Format("{0}{1}",
                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).
                        RootPath,
                    templateFile.Path);
            }
            else
            {
                templateName = string.Format("{0}{1}",
                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).
                        RootPath,
                    "Template" + templateFile.Path);
            }

            engine.ApplyTemplate(documentPath, templateName, values);
        }

        [HttpGet]
        [RequiresPermission("View")]
        public FileContentResult GetCompressPdf(string src, string repository = "") //Obtener pdf del documento compactado.
        {
            var newFileName = Path.ChangeExtension(src, ".pdf");
            var newPath = Path.Combine(repository, newFileName);
            var ext = Path.GetExtension(src);
			var tempPath = repositoryService.GetRepository(FileRepository.TempRepository).RootPath;
          
            
            
            if (ext == ".mht" || ext == ".mhtml" || ext == ".eml" || ext == ".msg" || ext == ".tif" || ext == ".tiff" || ext == ".doc" ||
                ext == ".docx" || ext == ".ppt" || ext == ".pptx" || ext == ".pps" || ext == ".ppsx" || ext == ".xls" || ext == ".xlsx" ||
                ext == ".xlsm" || ext == ".csv")
            {
                var path = Path.Combine(repository, src);
                if (System.IO.File.Exists(path))
                {
                    switch (Path.GetExtension(src.ToLower()))
                    {
                        case ".mht":
                        case ".mhtml":
                            var pdfMht = MhtmlToPdf(path, ref tempPath);
                            if (pdfMht != null)
                            {
                                return File(pdfMht, "application/pdf");
                            }
                            break;
                        case ".eml":
                        case ".msg":
                            var pdfEml = MailToPdf(path, ref tempPath);
                            if (pdfEml != null)
                            {
                                return File(pdfEml, "application/pdf");
                            }
                            break;
                        case ".docx":
                        case ".doc":
                            var pdfDoc = DocToPdf(path, ref tempPath, ext);
                            if (pdfDoc != null)
                            {
                                return File(pdfDoc, "application/pdf");
                            }
                            break;
                        case ".tif":
                        case ".tiff":
                            var pdfTif = TifToPdf(path, ref tempPath);
                            if (pdfTif != null)
                            {
                                return File(pdfTif, "application/pdf");
                            }
                            break;
                        case ".pps":
                        case ".ppsx":
                        case ".ppt":
                        case ".pptx":
                            var pdfPres = PptToPdf(path, ref tempPath);
                            if (pdfPres != null)
                            {
                                return File(pdfPres, "application/pdf");
                            }
                            break;
                        case ".xls":
                        case ".xlsx":
                        case ".xlsm":
                            var pdfXls = XlsToPdf(path, ref tempPath, ext);
                            if (pdfXls != null)
                            {
                                return File(pdfXls, "application/pdf");
                            }
                            break;
                        case ".csv":
                            var pdfCsv = CsvToPdf(path, ref tempPath, ext);
                            if (pdfCsv != null)
                            {
                                return File(pdfCsv, "application/pdf");
                            }
                            break;
                        default:
                            throw new HttpException(404, "Formato no soportado");

                    }
                }
            }
            else
            {
                if (System.IO.File.Exists(newPath))
                {

                    var fileName = Path.GetFileName(newPath);

                    tempPath += DateTime.UtcNow.ToString("yyyyMMddmmssfff") + "\\";
                    Directory.CreateDirectory(tempPath);

                    var tempFullPath = Path.Combine(tempPath, fileName);

                    System.IO.File.Copy(newPath, tempFullPath, true);

                    if (!System.IO.File.Exists(tempFullPath)) return null;
                    byte[] buff = null;
                    try
                    {
                        using (FileStream fs = new FileStream(tempFullPath, FileMode.Open))
                        {
                            BinaryReader br = new BinaryReader(fs);
                            long numBytes = new FileInfo(tempFullPath).Length;
                            buff = br.ReadBytes((int)numBytes);
                        }
                    }
                    catch (Exception)
                    {
                        DeleteFolder(tempPath);
                        throw new HttpException(404, "Formato no soportado");
                    }
                    finally {
                        
                        DeleteFolder(tempFullPath);
                    }
                    

                    return File(buff, "application/pdf");
                }
               
            }
            throw new HttpException(404, "Formato no soportado");
        }
        [HttpGet]
        [RequiresPermission("View")]
        public ContentResult GetCompressHtml(string src, string repository = "") //Obtener html del documento compactado.
         {
            var newPath = Path.Combine(repository, src);
            var tempPath = repositoryService.GetRepository(FileRepository.TempRepository).RootPath;

            if (System.IO.File.Exists(newPath))
            {
                var fileName = Path.GetFileName(newPath);

                tempPath += DateTime.UtcNow.ToString("yyyyMMddmmssfff") + "\\";
                Directory.CreateDirectory(tempPath);

                var tempFullPath = Path.Combine(tempPath, fileName);
                System.IO.File.Copy(newPath, tempFullPath, true);
               
                string textHtml=System.IO.File.ReadAllText(tempFullPath, Encoding.UTF8);
                if (!System.IO.File.Exists(tempFullPath)) return null;
                
                DeleteFolder(tempFullPath);
                

                return Content(textHtml, "text/html", Encoding.UTF8);
            }

            
            throw new HttpException(404, "Formato no soportado");
        }


        private byte[] MailToPdf(string path, ref string tempPath)  
{  
                   try  
                   {  
                      if (!System.IO.File.Exists(path))  
                        return null;  
  
                      tempPath += DateTime.UtcNow.ToString("yyyyMMddmmssfff") + "\\";  
                      Directory.CreateDirectory(tempPath);  
  
                      var fileName = Path.GetFileName(path);  
                      var tempFullPath = Path.Combine(tempPath, fileName);  
                      System.IO.File.Copy(path, tempFullPath, true);  
  
                      if (!System.IO.File.Exists(tempFullPath))  
                        return null;  
  
                      var msgReader = new Reader();  
                      var files = msgReader.ExtractToFolder(tempFullPath, tempPath);  
                      var error = msgReader.GetErrorMessage();  
  
                      if (!string.IsNullOrEmpty(error))  
                        throw new Exception(error);  
  
                      if (string.IsNullOrEmpty(files[0]))  
                        return null;  
  
                      string text = System.IO.File.ReadAllText(files[0]);  
  
                      // Changing absolute path attachments to relative path  
                      foreach (string attachmentPath in Directory.GetFiles(tempPath))  
                      {  
                        var attachmentName = Path.GetFileName(attachmentPath);  
                        attachmentName = attachmentName.Replace("-", "η");  
                        var regx = new Regex("\"[A-Za-z0-9:\\\\_.\\s]*" + Regex.Escape(attachmentName) + "\"", RegexOptions.IgnoreCase);  
                        attachmentName = attachmentName.Replace("η", "-");  
                        text = regx.Replace(text, "\"" + attachmentName + "\"");  
                      }  
  
                      // Decoding Quoted-Printable windows-1254  
                      text = MHTMLParser.DecodeQuotedPrintables(text, "windows-1254");  
  
                      // Converting to short filename  
                      var filename = Path.GetFileNameWithoutExtension(files[0]);  
                      var roots = files[0].Split('\\');  
                      roots[roots.Length - 1] = roots[roots.Length - 1].Replace(filename, "pdf-result");  
                      files[0] = Path.Combine(tempPath, roots[roots.Length - 1]);  
  
                      var resultPath = files[0];  
                      System.IO.File.WriteAllText(resultPath, text, Encoding.UTF8);  
  
                      // Initialize WebKit HTML with WebKit rendering engine  
                      HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.WebKit);  
                      WebKitConverterSettings settings = new WebKitConverterSettings();  
                      string webKitBinaryPath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\", "/") + "Content/Syncfusion/QtBinaries";  
                      settings.WebKitPath = webKitBinaryPath;  
                      htmlConverter.ConverterSettings = settings;  
  
                      using (var document = htmlConverter.Convert(resultPath))  
                      {  
                        // Insert attachments  
                        foreach (string fileEntrie in Directory.GetFiles(tempPath))  
                        {  
                           FileInfo file = new FileInfo(fileEntrie);  
                           document.Attachments.Add(AddAttachment(file));  
                        }  
  
                        MemoryStream stream = new MemoryStream();  
                        document.Save(stream);  
                        document.Close(true);  
  
                        // Converts the PdfDocument object to byte form  
                        byte[] docBytes = stream.ToArray();  
                        return docBytes;  
                      }  
                   }  
                   catch (Exception)  
                   {
                        DeleteFolder(tempPath);
                        return null;  
                   }  
                   finally  
                   {  
                      DeleteFolder(tempPath);  
                   }  
        }
        private byte[] DocToPdf(string path, ref string tempPath, string ext)
        {
            if (!System.IO.File.Exists(path)) return null;

            var fileName = Path.GetFileName(path);

            tempPath += DateTime.UtcNow.ToString("yyyyMMddmmssfff") + "\\";
            Directory.CreateDirectory(tempPath);

            var tempFullPath = Path.Combine(tempPath, fileName);

            System.IO.File.Copy(path, tempFullPath, true);

            if (!System.IO.File.Exists(tempFullPath)) return null;

            var readFile = System.IO.File.Open(tempFullPath, FileMode.Open);
            try
            {
                var wordDoc = (ext == ".doc")
                    ? new WordDocument(readFile, Syncfusion.DocIO.FormatType.Doc)
                    : ((ext == ".docx") ? new WordDocument(readFile, Syncfusion.DocIO.FormatType.Docx) : null);
                try
                {
                    //Initialize chart to image converter for converting charts in Word to PDF conversion
                    wordDoc.ChartToImageConverter = new ChartToImageConverter();
                    wordDoc.ChartToImageConverter.ScalingMode = Syncfusion.OfficeChart.ScalingMode.Normal;

                    DocToPDFConverter converter = new DocToPDFConverter();
                    //Convert word document into PDF document

                    using (var pdfDoc = converter.ConvertToPDF(wordDoc))
                    {

                        MemoryStream stream = new MemoryStream();

                        // Save the document as stream
                        pdfDoc.Save(stream);

                        // Close document
                        pdfDoc.Close(true);
                        wordDoc.Close();
                        readFile.Close();
                        // Converts the PdfDocument object to byte form.
                        byte[] docBytes = stream.ToArray();
                        return docBytes;
                    }

                }
                catch (Exception)
                {
                    wordDoc?.Dispose();
                    return null;
                }
            }
            catch (Exception)
            {
                DeleteFolder(tempPath);
                return null;
            }
            finally
            {
                readFile.Close();
                readFile.Dispose();
                DeleteFolder(tempPath);
            }
        }

        private byte[] XlsToPdf(string path, ref string tempPath,string ext)
        {

            if (!System.IO.File.Exists(path)) return null;

            var fileName = Path.GetFileName(path);

            tempPath += DateTime.UtcNow.ToString("yyyyMMddmmssfff") + "\\";
            Directory.CreateDirectory(tempPath);

            var tempFullPath = Path.Combine(tempPath, fileName);

            System.IO.File.Copy(path, tempFullPath, true);

            if (!System.IO.File.Exists(tempFullPath)) return null;

            var readFile = System.IO.File.Open(tempFullPath, FileMode.Open);

            try
            {
                try
                {
                    ExcelToPdfConverter converter = new ExcelToPdfConverter(readFile);
                    using (var pdfDoc = new PdfDocument())
                    {
                        //Intialize the ExcelToPdfConverterSettings class
                        ExcelToPdfConverterSettings settings = new ExcelToPdfConverterSettings();
                        settings.TemplateDocument = pdfDoc;
                        settings.DisplayGridLines = GridLinesDisplayStyle.Invisible;

                        using (var pdfDocument = converter.Convert(settings))
                        {
                            MemoryStream stream = new MemoryStream();
                            // Save the document as stream
                            pdfDocument.Save(stream);
                            // Close document
                            pdfDocument.Close(true);
                            pdfDoc.Close(true);
                            // Converts the PdfDocument object to byte form.
                            byte[] docBytes = stream.ToArray();

                            return docBytes;
                        }
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }
            catch (Exception)
            {
                DeleteFolder(tempPath);
                return null;
            }
            finally
            {
                readFile.Close();
                readFile.Dispose();
                DeleteFolder(tempPath);
            }
        }


        private byte[] CsvToPdf(string path, ref string tempPath, string ext)
        {

            if (!System.IO.File.Exists(path)) return null;

            var fileName = Path.GetFileName(path);

            tempPath += DateTime.UtcNow.ToString("yyyyMMddmmssfff") + "\\";
            Directory.CreateDirectory(tempPath);

            var tempFullPath = Path.Combine(tempPath, fileName);

            System.IO.File.Copy(path, tempFullPath, true);

            if (!System.IO.File.Exists(tempFullPath)) return null;

            var readFile = System.IO.File.Open(tempFullPath, FileMode.Open);

            try
            {
                try
                {
                    ExcelEngine excelEngine = new ExcelEngine();
                    IApplication application = excelEngine.Excel;
                    application.StandardWidth = 20;
                    application.DefaultVersion = ExcelVersion.Excel2016;
                    IWorkbook workbook = application.Workbooks.Open(path, ";");

                    ExcelToPdfConverter converter = new ExcelToPdfConverter(workbook);
                    using (var pdfDoc = new PdfDocument(PdfConformanceLevel.None))
                    {
                        //Intialize the ExcelToPdfConverterSettings class
                        ExcelToPdfConverterSettings settings = new ExcelToPdfConverterSettings();
                        settings.TemplateDocument = pdfDoc;
                        settings.DisplayGridLines = GridLinesDisplayStyle.Visible;


                        using (var pdfDocument = converter.Convert(settings))
                        {
                            MemoryStream stream = new MemoryStream();
                            // Save the document as stream
                            pdfDocument.Save(stream);
                            // Close document
                            pdfDocument.Close(true);
                            pdfDoc.Close(true);
                            // Converts the PdfDocument object to byte form.
                            byte[] docBytes = stream.ToArray();

                            return docBytes;
                        }
                    }
                }
                catch (Exception e)
                {
                    var ee = e;
                    return null;
                }
            }
            catch (Exception)
            {
                DeleteFolder(tempPath);
                return null;
            }
            finally
            {
                readFile.Close();
                readFile.Dispose();
                DeleteFolder(tempPath);
            }
        }


        private byte[] PptToPdf(string path, ref string tempPath)
        {

            if (!System.IO.File.Exists(path)) return null;

            var fileName = Path.GetFileName(path);

            tempPath += DateTime.UtcNow.ToString("yyyyMMddmmssfff") + "\\";
            Directory.CreateDirectory(tempPath);

            var tempFullPath = Path.Combine(tempPath, fileName);

            System.IO.File.Copy(path, tempFullPath, true);

            if (!System.IO.File.Exists(tempFullPath)) return null;

            try
            {
                IPresentation presentation = Presentation.Open(tempFullPath);
                try
                {
                    using (var pdfDoc = PresentationToPdfConverter.Convert(presentation))
                    {
                        MemoryStream stream = new MemoryStream();
                        // Save the document as stream
                        pdfDoc.Save(stream);
                        // Close document
                        pdfDoc.Close(true);
                        presentation.Close();
                        // Converts the PdfDocument object to byte form.
                        byte[] docBytes = stream.ToArray();
                        return docBytes;
                    }
                }
                catch (Exception)
                {
                    presentation?.Close();
                    presentation?.Dispose();
                    return null;
                }
            }
            catch (Exception)
            {
                DeleteFolder(tempPath);
                return null;
            }
            finally
            {
                DeleteFolder(tempPath);
            }
        }

        private byte[] TifToPdf(string path, ref string tempPath)
        {
            try
            {
                if (!System.IO.File.Exists(path)) return null;

                var fileName = Path.GetFileName(path);

                tempPath += DateTime.UtcNow.ToString("yyyyMMddmmssfff") + "\\";
                Directory.CreateDirectory(tempPath);

                var tempFullPath = Path.Combine(tempPath, fileName);

                System.IO.File.Copy(path, tempFullPath, true);

                if (!System.IO.File.Exists(tempFullPath)) return null;


                //Create a PDF document
                using (var doc = new PdfDocument())
                {
                    //Add a section to the PDF document
                    PdfSection section = doc.Sections.Add();

                    //Declare the PDF page
                    PdfPage page;

                    //Declare PDF page graphics
                    PdfGraphics graphics;

                    //Load Multiframe Tiff image
                    using(var tiffImage = new PdfBitmap(tempFullPath))
                    {
                        //Get the frame count
                        int frameCount = tiffImage.FrameCount;

                        //Access each frame draw into the page
                        for (int i = 0; i < frameCount; i++)
                        {
                            page = section.Pages.Add();

                            section.PageSettings.Margins.All = 0;

                            section.PageSettings.Width = 400;
                            section.PageSettings.Height = 400;

                            graphics = page.Graphics;

                            tiffImage.ActiveFrame = i;

                            graphics.DrawImage(tiffImage, 0, 0, page.GetClientSize().Width, page.GetClientSize().Height);
                        }

                        MemoryStream stream = new MemoryStream();

                        // Save the document as stream
                        doc.Save(stream);
                        // Close document
                        doc.Close(true);

                        // Converts the PdfDocument object to byte form.
                        byte[] docBytes = stream.ToArray();
                        return docBytes;
                    }
                }
            }
            catch (Exception)
            {
                DeleteFolder(tempPath);
                return null;
            }
            finally
            {
                DeleteFolder(tempPath);
            }
        }

        private PdfAttachment AddAttachment(FileInfo f)
        {
            PdfAttachment attachment = new PdfAttachment(f.FullName);
            attachment.ModificationDate = DateTime.Now;
            attachment.Description = f.Name;
            attachment.MimeType = "application/" + f.Extension;

            //returns the attachment to the document
            return attachment;
        }

        private byte[] GetAsPdf(string path)
        {
            try
            {
                //Creates new Pdf document
                PdfDocument document = new PdfDocument();
                // Adds new page
                PdfPage page = document.Pages.Add();
                //Unit converter
                PdfUnitConvertor convertor = new PdfUnitConvertor();
                float width = -1;
                float height = -1;
                width = convertor.ConvertToPixels(page.GetClientSize().Width, PdfGraphicsUnit.Point);
                height = convertor.ConvertToPixels(page.GetClientSize().Height, PdfGraphicsUnit.Point);
                // Layout format for Metafile.
                PdfMetafileLayoutFormat metafileFormat = new PdfMetafileLayoutFormat();
                metafileFormat.Break = PdfLayoutBreakType.FitPage;
                metafileFormat.Layout = PdfLayoutType.Paginate;
                metafileFormat.SplitTextLines = false;
                // Create a new instance of HtmlConverter class.
                WebKitHtmlConverter html = new WebKitHtmlConverter();
                var basePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\", "/");
                string webKitBinaryPath = basePath + "Content/Syncfusion/QtBinaries";
                //WebKit assembly path
                html.WebKitPath = webKitBinaryPath;
                // Turn on JavaScript execution.
                html.EnableJavaScript = true;
                // Enable hyperlinks in the document.
                html.EnableHyperlinks = true;
                // Convert to metafile.
                string mHtmlFile = path;
                HtmlToPdfResult result = html.Convert(mHtmlFile, (int)width, (int)height);
                // Draw metafile in PdfPage.
                PdfLayoutResult layoutResult = null;
                result.Render(page, metafileFormat, out layoutResult);
                // Save and close the document.
                MemoryStream stream = new MemoryStream();
                // Saves the document as stream
                document.Save(stream);
                document.Close(true);
                // Converts the PdfDocument object to byte form.
                byte[] docBytes = stream.ToArray();
                return docBytes;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private byte[] MhtmlToPdf(string path, ref string tempPath)
        {
            try
            {
                if (!System.IO.File.Exists(path)) return null;
                var fileName = Path.GetFileName(path);
                tempPath += DateTime.UtcNow.ToString("yyyyMMddmmssfff") + "\\";
                Directory.CreateDirectory(tempPath);
                var tempFullPath = Path.Combine(tempPath, fileName);
                System.IO.File.Copy(path, tempFullPath, true);

                //Converts the HTML to PDF using WebKit rendering engine.
                if (!string.IsNullOrEmpty(path))
                {
                    string mhtml = System.IO.File.ReadAllText(tempFullPath, Encoding.UTF8);
                    // Make sure the string is in UTF-8 encoding
                    mhtml = MHTMLParser.DecodeQuotedPrintables(mhtml, "windows-1254");
                    MHTMLParser parser = new MHTMLParser(mhtml);
                    string html = parser.getHTMLText(); // This is the converted HTML
                    string newPath = tempPath + Path.GetFileNameWithoutExtension(tempFullPath) + ".html";
                    System.IO.File.WriteAllText(tempPath + Path.GetFileNameWithoutExtension(tempFullPath) + ".html",
                        html,
                        Encoding.UTF8);

                    //Initialize WebKit HTML with WebKit rendering engine.
                    HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.WebKit);
                    WebKitConverterSettings settings = new WebKitConverterSettings();
                    string webKitBinaryPath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\", "/") +
                                              "Content/Syncfusion/QtBinaries";
                    //WebKit assembly path
                    settings.WebKitPath = webKitBinaryPath;
                    //Assign converter settings
                    htmlConverter.ConverterSettings = settings;

                    using (var document = htmlConverter.Convert(newPath))
                    {
                        MemoryStream stream = new MemoryStream();

                        // Saves the document as stream
                        document.Save(stream);

                        // Save and close the document.
                        document.Save(tempPath + Path.GetFileNameWithoutExtension(tempFullPath) + ".pdf");
                        document.Close(true);

                        // Converts the PdfDocument object to byte form.
                        byte[] docBytes = stream.ToArray();
                        DeleteFolder(tempPath);
                        return docBytes;
                    }
                }
            }
            catch (Exception)
            {
                DeleteFolder(tempPath);
                return null;
            }
            finally
            {
                DeleteFolder(tempPath);
            }

            return null;
        }

        private void DeleteFolder(string path)
        {
            if (Directory.Exists(path))
            {
                var directory = new DirectoryInfo(path);
                directory.Delete(true);
            }
        }

        private void CheckPermissions(StaticContent content, ContentPermissionType permission)
        {
            if (content == null)
            {
                throw new ResourceNotFoundException();
            }

            var hasAccess = true;

            // Solo comprobamos los permisos de aquellos Files que tengan padre (asi descartamos imágenes de metadatos, ficheros de workflow, etc...)
            if (content.Parent != null)
            {
                hasAccess = this.AuthorizationService.CheckStaticAccess(permission.ToString(), this.User, content);
            }

            if (!hasAccess)
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }
        }

        public ActionResult GetSwf(Guid id)
        {
            var file = contentsService.GetFile(id);

            if (file == null)
            {
                throw new NullReferenceException("No se encuentra el fichero con id: " + id);
            }

            var repository = repositoryService.GetRepository(file.RepositoryName).RootPath;

            var newFileName = Path.ChangeExtension(file.Path, ".pdf.swf");

            var newPath = Path.Combine(repository, newFileName);

            if (System.IO.File.Exists(newPath))
            {
                MarkAsDownloaded(file);
                // Devolviendo de este modo, el navegador lo reconoce correctamente como flash.
                return File(new FileStream(newPath, FileMode.Open), "application/x-shockwave-flash");
            }

            throw new HttpException(404, "Formato no soportado");
        }

        public ActionResult GetBannerSwf(Guid id)
        {
            var file = contentsService.GetFile(id);

            if (file == null)
            {
                throw new NullReferenceException("No se encuentra el fichero con id: " + id);
            }

            var repository = repositoryService.GetRepository(file.RepositoryName).RootPath;
            
            var newPath = Path.Combine(repository, file.Path);

            if (System.IO.File.Exists(newPath))
            {
                // Devolviendo de este modo, el navegador lo reconoce correctamente como flash.
                return File(new FileStream(newPath, FileMode.Open), "application/x-shockwave-flash");
            }

            throw new HttpException(404, "Formato no soportado");
        }

        private void MarkAsDownloaded(File file)
        {
            if (file.RepositoryName != FileRepository.DataRepository && file.RepositoryName != FileRepository.CustomFileRepository &&
                file.RepositoryName != FileRepository.TempRepository && file.RepositoryName != FileRepository.ImageTypeRepository)
            {
                if (this.User != null &&
                    file.DownloadedUsers.All(x => x.UserName.ToLower() != this.User.Identity.Name.ToLower()))
                {
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                    if (userService != null)
                    {
                        var user = userService.GetUser(this.User.Identity.Name.ToLower());
                        if (user != null)
                            file.DownloadedUsers.Add(user);

                    }
                }
            }
        }

        #region Events

        public static event EventHandler<GetFileEventArgs> BeforeGetFile;

        private void OnBeforeGetFile(StaticContent content, GetFileEventArgs e)
        {
            if (BeforeGetFile != null)
            {
                BeforeGetFile(content, e);
            }
        }

        #endregion
    }


}
