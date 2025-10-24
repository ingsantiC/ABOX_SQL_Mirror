namespace Adapting.Network.Models.Contents
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web;
    using Core.Contents;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;

    public class DownloadFileFormModel : FormViewModel<DownloadFile, Guid>
    {
        public HttpPostedFileBase PostedFile { get; set; }

        /// <summary>
        /// Modelo para el ascx de subida de un fichero
        /// </summary>
        public UploadFileFormViewModel UploadFileForm { get; set; }

        public StaticContentCategory RootFileCategory { get; set; }

        public IDictionary<DownloadsType, string> DownloadsTypes { get; set; }


        /// <summary>
        /// Utilizado cuando se da de alta desde el popup, que se simplifica el alta
        /// </summary>
        public string SimpleTitle { get; set; }


        /// <summary>
        /// Utilizado para saber si es un popup de imagenes o de files
        /// </summary>
        public string PopupName { get; set; }

        /// <summary>
        /// Indica si ha cambiado el padre de la categoría para reconstruir la cache del contenido
        /// </summary>
        public bool HasChangeParent { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(DownloadFile item)
        {
            item.Description = this.Item.Description;
            item.Language = this.Item.Language;
            item.Code = this.Item.Code;            
            item.Title = this.Item.Title;
            item.FileType = this.Item.FileType;

            item.Alt = string.IsNullOrEmpty(this.Item.Alt.SingleString) ? Item.Title : this.Item.Alt;

            if (item.Parent != this.Item.Parent)
            {
                this.HasChangeParent = true;
            }
            item.Parent = Item.Parent;

            // Solo actualizo el campo si tiene valor
            if (!string.IsNullOrEmpty(this.Item.Path))
            {
                item.Path = this.Item.Path;
                item.MimeType = this.Item.MimeType;
                item.Size = this.Item.Size;
            }
        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            base.Validate(controller);
            // Comprobación de la extensión y tamaño de la foto
            if (this.UploadFileForm.File != null)
            {
                var file = this.UploadFileForm.File;

                var extension = Path.GetExtension(file.Path);
                
                if (extension != null)
                {
                    var fileExtension = extension.TrimStart('.');

                    switch (Item.FileType)
                    {
                        case DownloadsType.Image:

                            if (!GlobalSettings.Current.SupportedImageExtensions.Contains(fileExtension))
                            {
                                var imageMessage = string.Format("{0}. {1}: {2}", controller.S("NoSupportedImage"), controller.S("SupportedExtensions", "Document"), String.Join(", ", GlobalSettings.Current.SupportedImageExtensions));
                                controller.ModelState.AddModelError("file", imageMessage);
                            }
                            else
                            {
                                if (file.Size > GlobalSettings.Current.MaxFileSize)
                                {
                                    var sizeMessage = string.Format("{0}. {1}: {2}", controller.S("ImageSizeExceeded"), controller.S("MaxFileSize", "Document"), GlobalSettings.Current.MaxFileSize.ParseFileSize());
                                    controller.ModelState.AddModelError("file", sizeMessage);
                                }
                            }

                            break;

                        case DownloadsType.Flash:

                            if (fileExtension != "swf")
                            {
                                var message = string.Format("{0}. {1}: swf", controller.S("NoSupportedFile"), controller.S("SupportedExtensions", "Document"));
                                controller.ModelState.AddModelError("file", message);
                            }
                            else
                            {
                                var sizeMessage = string.Format("{0}. {1}: {2}", controller.S("FileSizeExceeded"), controller.S("MaxFileSize", "Document"), GlobalSettings.Current.MaxFileSize.ParseFileSize());
                                if (file.Size > GlobalSettings.Current.MaxFileSize)
                                {
                                    controller.ModelState.AddModelError("file", sizeMessage);
                                }
                            }

                            break;

                        case DownloadsType.File:

                            if (!GlobalSettings.Current.SupportedExtensions.Contains(fileExtension))
                            {
                                var fileMessage = string.Format("{0}. {1}: {2}", controller.S("NoSupportedFile"), controller.S("SupportedExtensions", "Document"), String.Join(", ", GlobalSettings.Current.SupportedExtensions));
                                controller.ModelState.AddModelError("file", fileMessage);
                            }
                            else
                            {
                                var sizeMessage = string.Format("{0}. {1}: {2}", controller.S("FileSizeExceeded"), controller.S("MaxFileSize", "Document"), GlobalSettings.Current.MaxFileSize.ParseFileSize());
                                if (file.Size > GlobalSettings.Current.MaxFileSize) // Máx. 300 kb
                                {
                                    controller.ModelState.AddModelError("file", sizeMessage);
                                }
                            }

                            break;
                    }
                }
            }
            else
            {
                if (this.IsNew())
                {
                    if (this.Item.FileType == DownloadsType.Image)
                    {
                        controller.ModelState.AddModelError("file", controller.Resource("News, CompulsoryImage"));
                    }
                    else
                    {
                        controller.ModelState.AddModelError("file", controller.Resource("Core, CompulsoryFile"));
                    }
                }
            }

            if (string.IsNullOrEmpty(this.Item.Title.SingleString))
            {
                controller.ModelState.AddModelError("simpleTitle", controller.Resource("Core, NotEmpty"));
            }
        }
    }
}
