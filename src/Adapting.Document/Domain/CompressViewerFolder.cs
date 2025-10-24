using System;

namespace Adapting.Document.Domain
{
   public class CompressViewerFolder
    {
        public Guid Id { get; set; }
        public bool ExistsRiskLevelCheckCompressed { get; set; }

        public string LevelRisk { get; set; }
        public string ColorRisk { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Code { get; set; }
        public string Entity { get; set; }
        public string NameType { get; set; }
        public string FolderTypeCode { get; set; }
        public DateTime? DateCreated { get; set; }
        public string Descent { get; set; }
        public Guid ParentId { get; set; }
        public string ParentEntity { get; set; }
        public string ParentTitle { get; set; }
        public string ParentCode { get; set; }
    }
}
