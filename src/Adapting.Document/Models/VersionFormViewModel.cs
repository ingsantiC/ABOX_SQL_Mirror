using System.Collections.Generic;
using System.Text.RegularExpressions;
using Adapting.Document.Services;
using Adapting.Document.Utils;

namespace Adapting.Document.Models
{
    using System;
    using System.IO;
    using System.Web;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Core.Web.Extensions;
    using Microsoft.Practices.ServiceLocation;

    public class VersionFormViewModel : BaseViewModel
    {
        public string VersionType { get; set; }

        public string Version { get; set; }

        public Document LatestVersion { get; set; }

        public Guid VersionSerieId { get; set; }

        public string VersionDetail { get; set; }        

        public bool MajorVersion { get; set; }

        public bool AnonimoVersion { get; set; }

        public HttpPostedFileBase PostedMainFile { get; set; }

        public string AlternativeFileName { get; set; }

        public bool IsExistentDocument { get; set; }

        public Document ExistentDocument { get; set; }
        /// <summary>
        /// Obtiene o establece el identificador del adjunto principal que se ha almacenado en Temp
        /// </summary>
        public Guid FileTempId { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del fichero
        /// </summary>
        public string FileTempName { get; set; }

        /// <summary>
        /// Modelo para el ascx de subida de un fichero
        /// </summary>
        public UploadFileFormViewModel UploadFileForm { get; set; }

        /// <summary>
        /// Obtiene o establece el identificador de los adjuntos secundarios que se han almacenado en Temp
        /// </summary>
        public List<Guid> FileTempToAnnexes { get; set; }

        public string UploadFileErrorMessage { get; set; }

        public void Validate(Controller controller)
        {
            if (this.LatestVersion.Folder.IsClosed)
            {
                controller.ModelState.AddModelError("errorMsg", controller.S("VersionClosedFolder", "Document"));
            }
            
            if (this.PostedMainFile != null)
            {
                var documentSettings = ServiceLocator.Current.GetInstance<IDocumentSettings>();

                // Validamos el tamaño del archivo
                if (this.PostedMainFile.ContentLength > GlobalSettings.Current.MaxFileSize)
                {
                    controller.ModelState.AddModelError("errorMsg", controller.S("FileSize", "Messages"));
                }
                else
                {
                    // Validamos extensión del archivo
                    if (!Common.Validation.ValidationHelpers.IsSupportedExtension(this.PostedMainFile.FileName, documentSettings.SupportedDocumentExtensions))
                    {
                        controller.ModelState.AddModelError("errorMsg", controller.S("InvalidFileFormat", "Messages"));
                    }
                }

                // Validamos nombre del fichero
                if (!Path.GetFileName(this.PostedMainFile.FileName).IsValidFileName())
                {
                    controller.ModelState.AddModelError("errorMsg", controller.S("InvalidFileName", "Messages"));

                }
            }

            if (IsExistentDocument && ExistentDocument != null && LatestVersion!=null && ExistentDocument.Id==LatestVersion.Id)
            {
                controller.ModelState.AddModelError("errorMsgExistentDocument", controller.S("TargetDocumentVersionAndCurrentCannotBeEqual", "Messages"));
            }

            if(IsExistentDocument && ExistentDocument!=null && ExistentDocument.IsDraft)
            {
                controller.ModelState.AddModelError("errorMsgExistentDocument", controller.S("CannotCreateVersionFromDraft", "Messages"));
            }

            if (VersionType == "manual")
            {
                if (string.IsNullOrEmpty(Version))
                {
                    controller.ModelState.AddModelError("version", controller.S("EmptyVersion", "Document"));
                }
                else
                {
                    var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                    ErrorResult result = documentService.ValidateVersion(Version);

                    if (!result.IsSuccess)
                    {
                        controller.ModelState.AddModelError("version", controller.S(string.Format("{0}", result.Message), "Document"));
                    }
                }
            }

        }
    }
}
