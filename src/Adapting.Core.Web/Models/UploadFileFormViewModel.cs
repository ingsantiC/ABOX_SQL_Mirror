namespace Adapting.Core.Web.Models
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Extensions;
    using Settings;

    public class UploadFileFormViewModel
    {
         public File File { get; set; }

        public string SupportedExtensions { get; set; }

        public int MaxFileSize { get; set; }

        public string FileName { get; set; }

        private int maxfiles;

        public int MaxFiles
        {
            get
            {
                return maxfiles < 1 ? 1 : maxfiles;
            }
            set { maxfiles = value; }
        }

        public bool CanDelete;

        /// <summary>
        /// Obtiene o establece el identificador del adjunto principal que se ha almacenado en Temp
        /// </summary>
        public Guid FileTempId { get; set; }

        public void Validate(Controller controller, string key)
        {
            // Validamos el tamaño del archivo
            if (this.File!=null)
            {
                if (File.Size > GlobalSettings.Current.MaxFileSize)
                {
                    controller.ModelState.AddModelError(key, controller.S("FileSize", "Messages"));
                }
            }
        }
    }
}
