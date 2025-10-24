namespace Adapting.Common.Util
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.IO;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Web;

    /// <summary>
    /// Helper for MimeTypes
    /// </summary>
    public static class MimeHelper
    {
        /// <summary>
        /// Tipo MIME por defecto.
        /// </summary>
        public static string DefaultMimeType = "application/octet-stream";
        
        /// <summary>
        /// Tipo MIME referente a texto plano
        /// </summary>
        public static string PlainTextMimeType = "text/plain";

        internal const string DefaultIconPathTemplate = "~/Content/Images/FileTypes/{0}";
        internal const string DefaultBaseIconPathTemplate = "Content\\Images\\FileTypes\\{0}";
        internal const string DefaultImagePathTemplate = "~/Content/Images/{0}";
        internal const string DefaultBaseImagePathTemplate = "Content\\Images\\{0}";
        private const string ImageTemplate = "{0}.png";
        private const string LogoTemplate = "{0}_logo.png";

        [DllImport(@"urlmon.dll", CharSet = CharSet.Auto)]
        private extern static System.UInt32 FindMimeFromData(
            System.UInt32 pBC,
            [MarshalAs(UnmanagedType.LPStr)] System.String pwzUrl,
            [MarshalAs(UnmanagedType.LPArray)] byte[] pBuffer,
            System.UInt32 cbSize,
            [MarshalAs(UnmanagedType.LPStr)] System.String pwzMimeProposed,
            System.UInt32 dwMimeFlags,
            out System.UInt32 ppwzMimeOut,
            System.UInt32 dwReserverd
        );

        public static string getMimeFromFile(Stream file)
        {
            return string.Empty;            
        }

        private readonly static IDictionary<string, string> MimeDictionary =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    {".323", "text/h323"},
                    {".asx", "video/x-ms-asf"},
                    {".acx", "application/internet-property-stream"},
                    {".ai", "application/postscript"},
                    {".aif", "audio/x-aiff"},
                    {".aiff", "audio/aiff"},
                    {".axs", "application/olescript"},
                    {".aifc", "audio/aiff"},
                    {".asc", "text/plain"},
                    {".asr", "video/x-ms-asf"},
                    {".avi", "video/x-msvideo"},
                    {".asf", "video/x-ms-asf"},
                    {".au", "audio/basic"},
                    {".application", "application/x-ms-application"},
                    {".bin", "application/octet-stream"},
                    {".bas", "text/plain"},
                    {".bcpio", "application/x-bcpio"},
                    {".bmp", "image/bmp"},
                    {".cdf", "application/x-cdf"},
                    {".cat", "application/vndms-pkiseccat"},
                    {".crt", "application/x-x509-ca-cert"},
                    {".c", "text/plain"},
                    {".css", "text/css"},
                    {".cer", "application/x-x509-ca-cert"},
                    {".crl", "application/pkix-crl"},
                    {".cmx", "image/x-cmx"},
                    {".csh", "application/x-csh"},
                    {".csv", "application/vnd.ms-excel"},
                    {".cod", "image/cis-cod"},
                    {".cpio", "application/x-cpio"},
                    {".clp", "application/x-msclip"},
                    {".crd", "application/x-mscardfile"},
                    {".deploy", "application/octet-stream"},
                    {".dll", "application/x-msdownload"},
                    {".dot", "application/msword"},
                    {".doc", "application/msword"},
                    {".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"},
                    {".dvi", "application/x-dvi"},
                    {".dir", "application/x-director"},
                    {".dxr", "application/x-director"},
                    {".der", "application/x-x509-ca-cert"},
                    {".dib", "image/bmp"},
                    {".dcr", "application/x-director"},
                    {".disco", "text/xml"},
                    {".exe", "application/x-msdownload"},
                    {".etx", "text/x-setext"},
                    {".evy", "application/envoy"},
                    {".eml", "message/rfc822"},
                    {".eps", "application/postscript"},
                    {".flr", "x-world/x-vrml"},
                    {".fif", "application/fractals"},
                    {".gtar", "application/x-gtar"},
                    {".gif", "image/gif"},
                    {".gz", "application/x-gzip"},
                    {".hta", "application/hta"},
                    {".htc", "text/x-component"},
                    {".htt", "text/webviewhtml"},
                    {".h", "text/plain"},
                    {".hdf", "application/x-hdf"},
                    {".hlp", "application/winhlp"},
                    {".html", "text/html"},
                    {".htm", "text/html"},
                    {".hqx", "application/mac-binhex40"},
                    {".isp", "application/x-internet-signup"},
                    {".iii", "application/x-iphone"},
                    {".ief", "image/ief"},
                    {".ivf", "video/x-ivf"},
                    {".ins", "application/x-internet-signup"},
                    {".ico", "image/x-icon"},
                    {".jpg", "image/jpeg"},
                    {".jfif", "image/pjpeg"},
                    {".jpe", "image/jpeg"},
                    {".jpeg", "image/jpeg"},
                    {".js", "application/x-javascript"},
                    {".lsx", "video/x-la-asf"},
                    {".latex", "application/x-latex"},
                    {".lsf", "video/x-la-asf"},
                    {".manifest", "application/x-ms-manifest"},
                    {".mhtml", "message/rfc822"},
                    {".mny", "application/x-msmoney"},
                    {".mht", "message/rfc822"},
                    {".mid", "audio/mid"},
                    {".mpv2", "video/mpeg"},
                    {".man", "application/x-troff-man"},
                    {".mvb", "application/x-msmediaview"},
                    {".mpeg", "video/mpeg"},
                    {".m3u", "audio/x-mpegurl"},
                    {".mdb", "application/x-msaccess"},
                    {".mpp", "application/vnd.ms-project"},
                    {".m1v", "video/mpeg"},
                    {".mpa", "video/mpeg"},
                    {".me", "application/x-troff-me"},
                    {".m13", "application/x-msmediaview"},
                    {".movie", "video/x-sgi-movie"},
                    {".m14", "application/x-msmediaview"},
                    {".mpe", "video/mpeg"},
                    {".mp2", "video/mpeg"},
                    {".mov", "video/quicktime"},
                    {".mp3", "audio/mpeg"},
                    {".mpg", "video/mpeg"},
                    {".ms", "application/x-troff-ms"},
                    {".msg", "application/vnd.ms-outlook"},
                    {".nc", "application/x-netcdf"},
                    {".nws", "message/rfc822"},
                    {".oda", "application/oda"},
                    {".ods", "application/oleobject"},
                    {".png", "image/png"},
                    {".pmc", "application/x-perfmon"},
                    {".p7r", "application/x-pkcs7-certreqresp"},
                    {".p7b", "application/x-pkcs7-certificates"},
                    {".p7s", "application/pkcs7-signature"},
                    {".pmw", "application/x-perfmon"},
                    {".ps", "application/postscript"},
                    {".p7c", "application/pkcs7-mime"},
                    {".pbm", "image/x-portable-bitmap"},
                    {".ppm", "image/x-portable-pixmap"},
                    {".pub", "application/x-mspublisher"},
                    {".pnm", "image/x-portable-anymap"},
                    {".pml", "application/x-perfmon"},
                    {".p10", "application/pkcs10"},
                    {".pfx", "application/x-pkcs12"},
                    {".p12", "application/x-pkcs12"},
                    {".pdf", "application/pdf"},
                    {".pps", "application/vnd.ms-powerpoint"},
                    {".p7m", "application/pkcs7-mime"},
                    {".pko", "application/vndms-pkipko"},
                    {".ppt", "application/vnd.ms-powerpoint"},
                    {".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation"},
                    {".pmr", "application/x-perfmon"},
                    {".pma", "application/x-perfmon"},
                    {".pot", "application/vnd.ms-powerpoint"},
                    {".prf", "application/pics-rules"},
                    {".pgm", "image/x-portable-graymap"},
                    {".qt", "video/quicktime"},
                    {".ra", "audio/x-pn-realaudio"},
                    {".rgb", "image/x-rgb"},
                    {".ram", "audio/x-pn-realaudio"},
                    {".rmi", "audio/mid"},
                    {".ras", "image/x-cmu-raster"},
                    {".roff", "application/x-troff"},
                    {".rtf", "application/rtf"},
                    {".rtx", "text/richtext"},
                    {".sv4crc", "application/x-sv4crc"},
                    {".spc", "application/x-pkcs7-certificates"},
                    {".setreg", "application/set-registration-initiation"},
                    {".snd", "audio/basic"},
                    {".stl", "application/vndms-pkistl"},
                    {".setpay", "application/set-payment-initiation"},
                    {".stm", "text/html"},
                    {".shar", "application/x-shar"},
                    {".sh", "application/x-sh"},
                    {".sit", "application/x-stuffit"},
                    {".spl", "application/futuresplash"},
                    {".sct", "text/scriptlet"},
                    {".scd", "application/x-msschedule"},
                    {".sst", "application/vndms-pkicertstore"},
                    {".src", "application/x-wais-source"},
                    {".sv4cpio", "application/x-sv4cpio"},
                    {".tex", "application/x-tex"},
                    {".tgz", "application/x-compressed"},
                    {".t", "application/x-troff"},
                    {".tar", "application/x-tar"},
                    {".tr", "application/x-troff"},
                    {".tif", "image/tiff"},
                    {".txt", "text/plain"},
                    {".texinfo", "application/x-texinfo"},
                    {".trm", "application/x-msterminal"},
                    {".tiff", "image/tiff"},
                    {".tcl", "application/x-tcl"},
                    {".texi", "application/x-texinfo"},
                    {".tsv", "text/tab-separated-values"},
                    {".ustar", "application/x-ustar"},
                    {".uls", "text/iuls"},
                    {".vcf", "text/x-vcard"},
                    {".wps", "application/vnd.ms-works"},
                    {".wav", "audio/wav"},
                    {".wrz", "x-world/x-vrml"},
                    {".wri", "application/x-mswrite"},
                    {".wks", "application/vnd.ms-works"},
                    {".wmf", "application/x-msmetafile"},
                    {".wcm", "application/vnd.ms-works"},
                    {".wrl", "x-world/x-vrml"},
                    {".wdb", "application/vnd.ms-works"},
                    {".wsdl", "text/xml"},
                    {".xml", "text/xml"},
                    {".xlm", "application/vnd.ms-excel"},
                    {".xaf", "x-world/x-vrml"},
                    {".xla", "application/vnd.ms-excel"},
                    {".xls", "application/vnd.ms-excel"},
                    {".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"},
                    {".xof", "x-world/x-vrml"},
                    {".xlt", "application/vnd.ms-excel"},
                    {".xlc", "application/vnd.ms-excel"},
                    {".xsl", "text/xml"},
                    {".xbm", "image/x-xbitmap"},
                    {".xlw", "application/vnd.ms-excel"},
                    {".xpm", "image/x-xpixmap"},
                    {".xwd", "image/x-xwindowdump"},
                    {".xsd", "text/xml"},
                    {".z", "application/x-compress"},
                    {".zip", "application/x-zip-compressed"}
                };

        private readonly static IDictionary<string, string> ImageDictionary =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    {"application/msword", "word"},
                    {"application/vnd.openxmlformats-officedocument.wordprocessingml.document", "word"},
                    {"application/excel", "excel"},
                    {"application/vnd.ms-excel", "excel"},
                    {"application/x-excel", "excel"},
                    {"application/x-msexcel", "excel"},
                    {"application/xls", "excel"},
                    {"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "excel"},
                    {"application/vnd.ms-powerpoint", "powerpoint"},
                    {"application/vnd.openxmlformats-officedocument.presentationml.presentation", "powerpoint"},
                    {"application/pdf", "pdf"},
                    {"text/plain", "text"},
                    {"image/tiff", "imagetype"},
                    {"image/jpeg", "imagetype"},
                    {"image/gif", "imagetype"},
                    {"image/png", "imagetype"},
                    {"message/rfc822", "eml"},
                    {"application/vnd.ms-outlook", "eml"},
                    {"application/x-msdownload", "app"},
                    {"text/html", "html"},
                    {"text/xml", "xml"},
                    {"compressed", "zip"},
                    {"application/zip", "zip"},
                    {"application/x-zip-compressed", "zip"},
                    {"application/octet-stream", "format"}
                };

        /// <summary>
        /// Obtiene el tipo mime a partir del nombre del fichero
        /// </summary>
        /// <param name="fileName">Nombre del fichero</param>
        /// <returns>Cadena con el tipo MIME del fichero</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static string MimeType(string fileName)
        {
            string ext = System.IO.Path.GetExtension(fileName).ToLowerInvariant();

            return MimeDictionary.ContainsKey(ext) ? MimeDictionary[ext] : DefaultMimeType;
        }

        /// <summary>
        /// Obtiene el nombre y la ruta de la imagen pequeña para un tipo mime determinado.
        /// </summary>
        /// <param name="mimeType">Type of the MIME.</param>
        /// <returns>Ruta de la imagen.</returns>
        public static string MimeTypeImageSource(string mimeType)
        {
            return MimeTypeImageSource(mimeType, true);
        }

        /// <summary>
        /// Obtiene la ruta de la imagen para un tipo MIME concreto.
        /// </summary>
        /// <param name="mimeType">Tipo MIME para el que obtener la imagen</param>
        /// <param name="smallImage">Si es <c>true</c> se devolverá la imagen pequeña, sino la grande.</param>
        /// <returns>Una cadena con el nombre de la imagen.</returns>
        public static string MimeTypeImageSource(string mimeType, bool smallImage)
        {
            var isDefault = false;
            return MimeTypeImageSource(mimeType, smallImage, string.Empty, ref isDefault);
        }

        /// <summary>
        /// Obtiene la ruta de la imagen para un tipo MIME concreto.
        /// </summary>
        /// <param name="mimeType">Tipo MIME para el que obtener la imagen</param>
        /// <param name="smallImage">Si es <c>true</c> se devolverá la imagen pequeña, sino la grande.</param>
        /// <returns>Una cadena con el nombre de la imagen.</returns>
        public static string MimeTypeImageSource(string mimeType, bool smallImage, string extension)
        {
            bool isDefault = false;
            return MimeTypeImageSource(mimeType, smallImage, extension, ref isDefault);
        }

        /// <summary>
        /// Obtiene la ruta de la imagen para un tipo MIME concreto.
        /// </summary>
        /// <param name="mimeType">Tipo MIME para el que obtener la imagen</param>
        /// <param name="smallImage">Si es <c>true</c> se devolverá la imagen pequeña, sino la grande.</param>
        /// <returns>Una cadena con el nombre de la imagen.</returns>
        public static string MimeTypeImageSource(string mimeType, bool smallImage, string extension, ref bool isDefault)
        {
            isDefault = false;

            var result = GetOwnIcons(extension, smallImage);
            if (!string.IsNullOrEmpty(result))
                return result;

            result = GetFromAboxIcons(extension, smallImage);
            if (!string.IsNullOrEmpty(result))
                return result;

            var image = string.Empty;

            if (!string.IsNullOrEmpty(mimeType))
            {
                if (!ImageDictionary.ContainsKey(mimeType) || mimeType == DefaultMimeType)
                {
                    mimeType = DefaultMimeType;
                    isDefault = true;
                }

                image = smallImage
                                ?
                                    string.Format(CultureInfo.InvariantCulture, ImageTemplate, ImageDictionary[mimeType])
                                :
                                    string.Format(CultureInfo.InvariantCulture, LogoTemplate, ImageDictionary[mimeType]);
            }
            return string.Format(CultureInfo.InvariantCulture, DefaultImagePathTemplate, image);
        }

        private static string GetOwnIcons(string ext, bool smallImage)
        {
            var image = string.Empty;
            if (!string.IsNullOrEmpty(ext))
            {
                ext = ext.Replace(".", "");
                image = smallImage
                                ?
                                    string.Format(CultureInfo.InvariantCulture, ImageTemplate, ext)
                                :
                                    string.Format(CultureInfo.InvariantCulture, LogoTemplate, ext);
            }
            else
            {
                return string.Empty;
            }
            var result = AppDomain.CurrentDomain.BaseDirectory + string.Format(CultureInfo.InvariantCulture, DefaultBaseIconPathTemplate, image);
            return File.Exists(result) ? string.Format(CultureInfo.InvariantCulture, DefaultIconPathTemplate, image) : string.Empty;
        }

        private static string GetFromAboxIcons(string ext, bool smallImage)
        {
            var image = string.Empty;
            if (!string.IsNullOrEmpty(ext))
            {
                ext = ext.Replace(".", "");
                image = smallImage
                                ?
                                    string.Format(CultureInfo.InvariantCulture, ImageTemplate, ext)
                                :
                                    string.Format(CultureInfo.InvariantCulture, LogoTemplate, ext);
            }
            else
            {
                return string.Empty;
            }
            var result = AppDomain.CurrentDomain.BaseDirectory + string.Format(CultureInfo.InvariantCulture, DefaultBaseImagePathTemplate, image);
            return File.Exists(result) ? string.Format(CultureInfo.InvariantCulture, DefaultImagePathTemplate, image) : string.Empty;
        }

        /// <summary>
        /// Obtiene la ruta de la imagen para un tipo MIME concreto.
        /// </summary>
        /// <param name="mimeType">Tipo MIME para el que obtener la imagen</param>
        /// <param name="smallImage">Si es <c>true</c> se devolverá la imagen pequeña, sino la grande.</param>
        /// <returns>Una cadena con el nombre de la imagen.</returns>
        public static string MimeTypeImageSource(string mimeType, bool smallImage, string route, string extension, string alt)
        {
            var image = string.Empty;
            if (!string.IsNullOrEmpty(mimeType))
            {
                if (!ImageDictionary.ContainsKey(mimeType))
                {
                    mimeType = DefaultMimeType;
                }

                image = smallImage
                                ?
                                    string.Format(CultureInfo.InvariantCulture, ImageTemplate, ImageDictionary[mimeType])
                                :
                                    string.Format(CultureInfo.InvariantCulture, LogoTemplate, ImageDictionary[mimeType]);
            }

            if (File.Exists(route))
            {
                IconTools.ShellIconSize size = smallImage
                                                   ? IconTools.ShellIconSize.SmallIcon
                                                   : IconTools.ShellIconSize.LargeIcon;
                var icon = IconTools.GetIconForExtension(extension, size) ??
                        IconTools.GetIconForFile(@route, size);
                if(icon != null)
                {
                    var image2 = icon.ToBitmap();
                    
                    var ms = new MemoryStream();
                    image2.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    byte[] imgBytes = ms.ToArray();
                    string imgString = Convert.ToBase64String(imgBytes);

                    var result = String.Format("<img title=\"{1}\" src=\"data:image/png;base64,{0}\" alt=\"{1}\">", imgString, alt);
                    return result;
                }
            }

            return string.Format(CultureInfo.InvariantCulture, DefaultImagePathTemplate, image);
        }
    }

    public static class MimeMappingStealer
    {
        // The get mime mapping method info
        private static readonly MethodInfo _getMimeMappingMethod = null;

        /// <summary>
        /// Static constructor sets up reflection.
        /// </summary>
        static MimeMappingStealer()
        {
            // Load hidden mime mapping class and method from System.Web
            var assembly = Assembly.GetAssembly(typeof(HttpApplication));
            Type mimeMappingType = assembly.GetType("System.Web.MimeMapping");
            _getMimeMappingMethod = mimeMappingType.GetMethod("GetMimeMapping",
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public |
                BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
        }

        /// <summary>
        /// Exposes the hidden Mime mapping method.
        /// </summary>
        /// <param name="fileName">The file name.</param>
        /// <returns>The mime mapping.</returns>
        public static string GetMimeMapping(string fileName)
        {
            return (string)_getMimeMappingMethod.Invoke(null /*static method*/, new[] { fileName });
        }
    }
}
