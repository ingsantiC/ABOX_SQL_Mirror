using System.Text;
using System.Web;

namespace Adapting.Network.Controllers
{
    using System;
    using System.IO;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Extensions;
    using Models;
    using Common.Util;
    using Core.Application;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class SwfUploaderController : Controller
    {
        public IRepositoryService RepositoryService { get; set; }
        public IContentService ContentService { get; set; }

        public ActionResult UploadSwf(SwfUploadModel model)
        {
            if (HttpContext.Request.Files.Count > 0)
            {
                StringBuilder result = new StringBuilder();
                var delimiter = "";
                foreach (string fileName in HttpContext.Request.Files)
                {
                    HttpPostedFileBase requestFile = Request.Files[fileName];

                    if (requestFile != null && requestFile.ContentLength > 0)
                    {
                        try
                        {
                            var tempFile = ContentService.UploadFileToTempRepository(requestFile);
                            result.Append(delimiter + tempFile.Id);
                            delimiter = ",";
                        }
                        catch (Exception e)
                        {
                            return Json(e.Message);
                        }
                    }
                }
                if (delimiter != "") return Json(result.ToString());
            }

            return Json(false);
        }
    }
}
