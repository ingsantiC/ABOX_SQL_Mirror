namespace Adapting.Document.Helpers
{
    using Core.Contents;
    using Domain;

    public class CaseFolderRelationGridItem
    {
        public CaseFolder CaseFolder { get; set; }
        public bool IsBidirecctional { get; set; }
        public RelationType RelationType { get; set; }
    }
}
