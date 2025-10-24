namespace Adapting.Network.Models.Contents
{
    using System.Web;
    using Core.Contents;
    using Core.Web.Models;
    using System;

    public class DownloadFilePopupViewModel : FormViewModel<DownloadFile, Guid>
    {
        public HttpPostedFileBase PostedFile { get; set; }

        /// <summary>
        /// Modelo para el ascx de subida de un fichero
        /// </summary>
        public UploadFileFormViewModel UploadFileForm { get; set; }

        public string Title { get; set; }

        public override bool IsNew()
        {
            return true;
        }

        public override void UpdateItem(DownloadFile item)
        {
            item.Description = this.Item.Description;
            item.Language = this.Item.Language;
            item.Code = this.Item.Code;
            item.Title = this.Item.Title;
            item.FileType = this.Item.FileType;
            item.Alt = string.IsNullOrEmpty(this.Item.Alt.SingleString) ? Item.Title : this.Item.Alt;
            item.Parent = Item.Parent;

            // Solo actualizo el campo si tiene valor
            if (!string.IsNullOrEmpty(this.Item.Path))
            {
                item.Path = this.Item.Path;
                item.MimeType = this.Item.MimeType;
                item.Size = this.Item.Size;
            }
        }
    }
}
