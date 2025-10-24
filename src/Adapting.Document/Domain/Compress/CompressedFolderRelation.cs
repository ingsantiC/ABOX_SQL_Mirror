namespace Adapting.Document.Domain.Compress
{
    using Adapting.Common;
    using Adapting.Core.Contents;

    public class CompressedFolderRelation : PersistentObject
    {
        public virtual FolderCompressed Source { get; set; }
        public virtual FolderCompressed Target { get; set; }
        public virtual string Name { get; set; }
        public virtual string Code { get; set; }
        public virtual string Description { get; set; }
        public virtual RelationType RelationType { get; set; }
    }
}
