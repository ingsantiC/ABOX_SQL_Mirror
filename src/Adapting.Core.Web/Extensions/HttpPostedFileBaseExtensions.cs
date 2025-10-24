namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.IO;
    using System.Web;
    using File=Adapting.Core.Contents.File;

    public static class HttpPostedFileBaseExtensions
    {
        /// <summary>
        /// Obtiene los datos requeridos del postedFile y devuelve un File
        /// </summary>
        /// <param name="postedFile">Fichero enviado.</param>
        /// <param name="baseCode">Código a partir del cual generar el código del File.</param>
        /// <returns></returns>
        public static File ToFile(this HttpPostedFileBase postedFile, string baseCode)
        {
            var file = new File
                           {
                               Code = baseCode + "_" + DateTime.Now.Ticks,
                               Size = postedFile.ContentLength,
                               MimeType = postedFile.ContentType,
                               Name = Path.GetFileName(postedFile.FileName),
                               Path = Guid.NewGuid() + "_" + Path.GetFileName(postedFile.FileName)
                           };

            return file;
        }

        /// <summary>
        /// Obtiene los datos requeridos del postedFile y devuelve un File
        /// </summary>
        /// <param name="postedFile">Fichero enviado.</param>
        /// <param name="baseCode">Código a partir del cual generar el código del File.</param>
        /// <param name="language">Idioma del fichero</param>
        /// <returns></returns>
        public static File ToFile(this HttpPostedFileBase postedFile, string baseCode, string language)
        {
            var file = new File
            {
                Code = baseCode + "_" + DateTime.Now.Ticks,
                Size = postedFile.ContentLength,
                MimeType = postedFile.ContentType,
                Name = Path.GetFileName(postedFile.FileName),
                Path = Guid.NewGuid() + "_" + Path.GetFileName(postedFile.FileName),
                Language = language
            };

            return file;
        }
    }
}