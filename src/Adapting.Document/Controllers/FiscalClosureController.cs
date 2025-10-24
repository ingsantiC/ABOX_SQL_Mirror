namespace Adapting.Document.Controllers
{
    using System.Collections.Generic;
    using System.Security.Cryptography.X509Certificates;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Models.FiscalClosure;
    using Services;

    [ManagesEntity("FiscalClosure")]
    public class FiscalClosureController : BaseController<FiscalClosureModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IClosureService ClosureService { get; set; }
        public IUserService UserService { get; set; }
        public IRepositoryService RepositoryService { get; set; }

        [IsVisible]
        [RequiresPermission("FiscalClosure")]
        public ActionResult FiscalClosure(FiscalClosureModel model)
        {
            model.PageInfo = new PageInfo
                                 {
                                     Title =
                                         string.Format("{0}, {1}", this.Resource("Document, FiscalClosure"),
                                                       this.Resource("Document, SelectFolders"))
                                 };

            return View("SelectFolders", model);
        }

        [AcceptVerbs("Post","Get")]
        [RequiresPermission("FiscalClosure")]
        public ActionResult SelectFolders(FiscalClosureModel model)
        {
            LoadFormModelData(model);
           
            model.ValidateSelecFolders(this);
            model.PageInfo = new PageInfo();

            if (ModelState.IsValid)
            {
                model.PageInfo.Title = string.Format("{0}, {1}", this.Resource("Document, FiscalClosure"), this.Resource("Document, SelectCertificate"));

                return View("SelectCertificate", model);
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            model.PageInfo.Title = string.Format("{0}, {1}", this.Resource("Document, FiscalClosure"), this.Resource("Document, SelectFolders"));

            return View("SelectFolders", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("FiscalClosure")]
        public ActionResult SelectCertificate(FiscalClosureModel model)
        {
            LoadFormModelData(model);

            model.ValidateSelectCertificate(this);
            model.PageInfo = new PageInfo();

            if (ModelState.IsValid)
            {
                model.PageInfo.Title = string.Format("{0}, {1}", this.Resource("Document, FiscalClosure"), this.Resource("Document, Confirmation"));

                TempData[MessageType.Warning] = this.Resource("Messages, FiscalClosureWarning");

                return View("Confirmation", model);
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");
            
            model.PageInfo.Title = string.Format("{0}, {1}", this.Resource("Document, FiscalClosure"), this.Resource("Document, SelectCertificate"));

            return View("SelectCertificate", model);
        }

        [RequiresPermission("FiscalClosure")]
        public JsonResult HasPrivateKeyCertificated(string certificatePath, string certificatePassword)
        {
            var certificate = new X509Certificate2(certificatePath, certificatePassword);

            if (certificate.HasPrivateKey)
            {
                return Json(true);
            }

            return Json(false);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("FiscalClosure")]
        public ActionResult Confirm(FiscalClosureModel model)
        {
            model.Validate(this);
            model.PageInfo = new PageInfo();

            if (ModelState.IsValid)
            {
                string message;
                Domain.Document fiscalClosureXml;
                var user = UserService.GetUser(User.Identity.Name);

                var fiscalClosure = ClosureService.FiscalClosure(model.SelectedFolders, user, model.PathCertificate, model.PrivateKey, model.Name, out message, out fiscalClosureXml);
                
                if (!fiscalClosure)
                {
                    TempData[MessageType.Error] = this.Resource("Document, " + message);

                    model.PageInfo.Title = string.Format("{0}, {1}", this.Resource("Document, FiscalClosure"), this.Resource("Document, Confirmation"));

                    return View("Confirmation", model);
                }

                return RedirectToAction("Explore", "Browser", new { id = fiscalClosureXml.Folder.Code });
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            model.PageInfo.Title = string.Format("{0}, {1}", this.Resource("Document, FiscalClosure"), this.Resource("Document, Confirmation"));

            return View("Confirmation", model);
        }

        private void LoadFormModelData(FiscalClosureModel model)
        {
            model.AllCertificates= new Dictionary<string, string>();
            
            var path = RepositoryService.GetRepository(DocumentModule.CertRepository);

            var rootPath = path.RootPath;

            if (System.IO.Directory.Exists(rootPath))
            {
                var allCertificate = System.IO.Directory.GetFiles(rootPath);

                foreach (var certificate in allCertificate)
                {
                    var certificateFile = new System.IO.FileInfo(certificate);

                    model.AllCertificates.Add(certificateFile.Name, certificate);
                }
            }
        }
    }
}
