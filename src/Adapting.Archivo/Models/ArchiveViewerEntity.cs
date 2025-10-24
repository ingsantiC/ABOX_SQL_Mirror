using System;
using Adapting.Core.Contents;

namespace Adapting.Archivo.Models
{
    public class ArchiveViewerEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Code { get; set; }
        public string VersionLabel { get; set; }
        public File MainFile { get; set; }
        public Guid TypeId { get; set; }
        public string TypeTitle { get; set; }
        public string TypeCode { get; set; }
        public string Entity { get; set; }
        public bool IsInactive { get; set; }
        public Guid FolderParentId { get; set; }
        public string FolderParentCode { get; set; }
        public string FolderParentTitle { get; set; }
        public string FolderParentEntity { get; set; }
        public string WorkflowState { get; set; }
        public DateTime DateModified { get; set; }
        public string EntidadProductora { get; set; }
    }
}
