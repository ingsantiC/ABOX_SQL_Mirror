namespace Adapting.Network.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Mail;
    using System.Net.Mime;
    using System.Text;
    using System.Web;
    using System.IO;
    using System.Linq;
    using Core.Contents;
    using Microsoft.Practices.ServiceLocation;

    public class AttachmentHelper
    {
        public static Attachment CreateAttachment(string attachmentFile, string displayName, TransferEncoding transferEncoding)
        {
            return CreateAttachment(attachmentFile, displayName, transferEncoding, string.Empty);
        }

        public static Attachment CreateAttachment(string attachmentFile, string displayName, TransferEncoding transferEncoding, string fileCode)
        {
            if (!string.IsNullOrEmpty(fileCode))
            {
                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                var fileService = ServiceLocator.Current.GetInstance<IFileService>();
                foreach (var id in fileCode.Split('¬'))
                {
                    Guid guid;
                    Guid.TryParse(id, out guid);
                    var file = contentService.GetFile(guid);
                    if (attachmentFile.EndsWith(file.Path))
                    {
                        var rep = repositoryService.GetRepository(file.RepositoryName);

                        var ext = Path.GetExtension(attachmentFile);
                        if (ext != null && ext.ToLower().Contains("xlsx"))
                        {
                            fileService.FillXlsxDocumentProperties(file, rep);
                        }
                        else
                        {
                            if (ext != null && ext.ToLower().Contains("docx"))
                            {
                                fileService.FillDocxDocumentProperties(file, rep);
                            }
                        } 
                    }
                }
                
            }
            
            //esto se hace para evitar que el archivo quede bloqueado y no se pueda leer desde otro proceso
            MemoryStream ms = new MemoryStream(System.IO.File.ReadAllBytes(attachmentFile));

            Attachment attachment = new Attachment(ms, displayName);
            attachment.TransferEncoding = transferEncoding;

            string tranferEncodingMarker = String.Empty;
            string encodingMarker = String.Empty;
            int maxChunkLength = 0;

            switch (transferEncoding)
            {
                case TransferEncoding.Base64:
                    tranferEncodingMarker = "B";
                    encodingMarker = "UTF-8";
                    maxChunkLength = 30;
                    break;
                case TransferEncoding.QuotedPrintable:
                    tranferEncodingMarker = "Q";
                    encodingMarker = "ISO-8859-1";
                    maxChunkLength = 76;
                    break;
                default:
                    throw (new ArgumentException(String.Format("The specified TransferEncoding is not supported: {0}", transferEncoding)));
            }

            attachment.NameEncoding = Encoding.GetEncoding(encodingMarker);

            string encodingtoken = String.Format("=?{0}?{1}?", encodingMarker, tranferEncodingMarker);
            const string softbreak = "?=";
            string encodedAttachmentName = encodingtoken;

            if (attachment.TransferEncoding == TransferEncoding.QuotedPrintable)
                encodedAttachmentName = HttpUtility.UrlEncode(displayName, Encoding.Default).Replace("+", " ").Replace("%", "=");
            else
                encodedAttachmentName = Convert.ToBase64String(Encoding.UTF8.GetBytes(displayName));

            encodedAttachmentName = SplitEncodedAttachmentName(encodingtoken, softbreak, maxChunkLength, encodedAttachmentName);
            attachment.Name = encodedAttachmentName;
            

            return attachment;
        }
        
        private static string SplitEncodedAttachmentName(string encodingtoken, string softbreak, int maxChunkLength, string encoded)
        {
            int splitLength = maxChunkLength - encodingtoken.Length - (softbreak.Length * 2);
            var parts = SplitByLength(encoded, splitLength);

            string encodedAttachmentName = encodingtoken;

            foreach (var part in parts)
                encodedAttachmentName += part + softbreak + encodingtoken;

            encodedAttachmentName = encodedAttachmentName.Remove(encodedAttachmentName.Length - encodingtoken.Length, encodingtoken.Length);
            return encodedAttachmentName;
        }

        private static IEnumerable<string> SplitByLength(string stringToSplit, int length)
        {
            while (stringToSplit.Length > length)
            {
                yield return stringToSplit.Substring(0, length);
                stringToSplit = stringToSplit.Substring(length);
            }

            if (stringToSplit.Length > 0) yield return stringToSplit;
        }
    }
}
