using System;

namespace Adapting.Document.Models
{
    using Adapting.Core.Contents;

    public class CompressRelationsViewModel
    {
        public string Title { get; set; }
        public RelationType RelationType { get; set; }
        public bool IsBidirecctional { get; set; }
        public string Code { get; set; }
        public Guid TargetId { get; set; }
        public string NameType { get; set; }
        public string Author { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
