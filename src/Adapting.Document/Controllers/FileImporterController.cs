namespace Adapting.Document.Controllers
{
    using System;
    using System.IO;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using Models;

    [Area("Document")]
    [ManagesEntity("FileImporter")]
    [IsProtected]
    [CheckRequiresPermission]
    [ValidateInput(false)]
    public class FileImporterController : Controller
    {
        public IRepositoryService RepositoryService { get; set; }

        [RequiresPermission("Import")]
        [IsVisible]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult Import()
        {
            var model = new FileImporterViewModel();

            model.PageInfo = new PageInfo()
                                 {
                                     Title = "Importar anexos"
                                 };
            

            return View("Import", model);
        }

        /// <summary>
        /// Importa ficheros desde aplicaciones externas, por ejemplo desde el HotImporter
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPut]
        [RequiresPermission("")]
        public ActionResult ImportXml(string name)
        {
            var arr = Request.BinaryRead(Request.ContentLength);

            Stream stream = new MemoryStream(arr);

            var repository = RepositoryService.GetRepository(FileRepository.TempRepository);

            var mimeType = MimeHelper.MimeType(name);

            var importId = Guid.NewGuid();

            // Creamos carpeta con un código para identificar la importación
            var folderPath = Path.Combine(repository.RootPath, "Import_" + importId);

            Directory.CreateDirectory(folderPath);

            var file = new Core.Contents.File
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = string.Empty,
                Name = name,
                Size = stream.Length,
                RepositoryName = DocumentModule.DocumentRepository,
                MimeType = mimeType,
                Code = string.Format("{0}_{1}", importId, DateTime.Now.Ticks),
                Path = Path.Combine(folderPath, name)
            };          

            repository.SaveContent(stream, file);

            return new JsonResult() { Data = importId };
        }

        /// <summary>
        /// Importa ficheros desde aplicaciones externas, por ejemplo desde el HotImporter
        /// </summary>
        /// <param name="importId">Id de la importación</param>
        /// <param name="path">Ruta relativa del fichero</param>
        /// <returns></returns>
        [HttpPut]
        [RequiresPermission("")]
        public ActionResult ImportFile(string importId, string path)
        {
            var arr = Request.BinaryRead(Request.ContentLength);

            Stream stream = new MemoryStream(arr);

            var importationFolder = string.Format("Import_{0}", importId);

            var repository = RepositoryService.GetRepository(FileRepository.TempRepository);

            var importationPath = Path.Combine(repository.RootPath, importationFolder);

            var documentsPath = Path.Combine(importationPath, "documents");

            if (!Directory.Exists(documentsPath))
            {
                Directory.CreateDirectory(documentsPath);
            }

            var filePath = Path.Combine(documentsPath, path);

            var fileName = Path.GetFileName(path);

            var file = new Core.Contents.File
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = string.Empty,
                Name = fileName,
                Size = stream.Length,
                RepositoryName = DocumentModule.DocumentRepository,
                MimeType = MimeHelper.MimeType(fileName),
                Code = string.Format("{0}_{1}", importId, DateTime.Now.Ticks),
                Path = filePath
            };

            repository.SaveContent(stream, file);

            return new JsonResult() { Data = "0" };
        }        
    }
}
