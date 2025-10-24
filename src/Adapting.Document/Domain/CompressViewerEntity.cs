using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Domain
{
   public class CompressViewerEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string LevelRisk { get; set; }
        public string ColorRisk { get; set; }
        public string VersionLabel { get; set; }
        public string Author { get; set; }
        public string FileRootPath { get; set; }
        public string FilePath { get; set; }
        public Guid FolderId { get; set; }
        public string FolderCode { get; set; }
        public string FolderType { get; set; }
        public string FolderTitle { get; set; }
        public string FileSize { get; set; }
        public string DownloadLink { get; set; }
        public string DownloadLinkAnnexes { get; set; }
        public string AnnexesFilePath { get; set; }
        public string DocumentRelations { get; set; }
        public string MainFileId { get; set; }
        public string Code { get; set; }
        public string DocumentTypeCode { get; set; }
        public string NameType { get; set; }
        public string MimeType { get; set; }
        public DateTime? DateRad { get; set; }
        public DateTime? OfficialDate { get; set; }
        public string Descent { get; set; }
        public bool RelationsSource { get; set; }
        public bool ExistFolder { get; set; }
        public bool ExistZipRoutes { get; set; }
        public Guid? TrdVersionId { get; set; }
        public string TrdVersionName { get; set; }
        public string TrdVersionLabel { get; set; }
        public string NameTypeResult
        {
            get
            {
                if (!string.IsNullOrEmpty(DocumentTypeCode))
                {
                    return NameType + "- [" + DocumentTypeCode + "]";
                }
                else
                {
                    return "";
                }

            }
        }
    }
}
