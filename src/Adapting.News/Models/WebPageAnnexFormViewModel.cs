namespace Adapting.News.Models
{
    using System;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Adapting.Core.Contents;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.News.Domain;

    public class WebPageAnnexFormViewModel : FormViewModel<Annex, Guid>
    {
        public WebPage WebPage { get; set; }

        public string WebPageCode { get; set; }

        public string SupportedExtensions { get; set; }

        public int MaxFileSize { get; set; }

        public SelectList AvailableLanguages { get; set; }

        public HttpPostedFileBase PostedFile { get; set; }

        /// <summary>
        /// Modelo para el ascx de subida de un fichero
        /// </summary>
        public UploadFileFormViewModel UploadFileForm { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición que ha intentado ejecutar el documento
        /// </summary>
        public string Transition { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(Annex item)
        {
            item.Name = this.Item.Name;
            item.Description = this.Item.Description;
            item.Language = this.Item.Language;
            item.Code = this.Item.Code;

            // Solo actualizo el campo si tiene valor
            if (!string.IsNullOrEmpty(this.Item.Path))
            {
                item.Path = this.Item.Path;
                item.MimeType = this.Item.MimeType;
                item.Size = this.Item.Size;
            }
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Id }, { "itemId", this.WebPage.Id } };
        }

        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { { "itemId", this.WebPage.Id } };
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            if (Item != null)
            {
                if (this.UploadFileForm != null)
                {
                    if (this.IsNew() && this.UploadFileForm.File == null)
                    {
                        controller.ModelState.AddModelError("mainFile", controller.S("MustSelectFile", "Messages"));
                    }

                    if (UploadFileForm.File != null)
                    {
                        // Validamos extensión del archivo
                        if (UploadFileForm.File.Size > 0 &&
                            !Common.Validation.ValidationHelpers.IsSupportedExtension(UploadFileForm.File.Path,
                                                                                      NewsSettings.Current.
                                                                                          SupportedNewsExtensions))
                        {
                            controller.ModelState.AddModelError("mainFile", controller.S("NotAllowFileType", "Messages"));
                        }
                    }

                    this.UploadFileForm.Validate(controller, "mainFile");
                }

            }
        }
    }
}
