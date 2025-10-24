namespace Adapting.Document.Domain.Compress
{
    using Adapting.Common;
    using Adapting.Core.Contents;

    public class CompressedDocumentRelation : PersistentObject
    {
        public virtual DocumentCompressed Source { get; set; }
        public virtual DocumentCompressed Target { get; set; }
        public virtual string Name { get; set; }
        public virtual string Code { get; set; }
        public virtual string Description { get; set; }
        public virtual RelationType RelationType { get; set; }
    }
}
