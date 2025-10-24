namespace Adapting.Document.Serializers
{
    public class ChangeSerializer
    {
        public string Action { get; set; }
        public string Entity { get; set; }
        public string Name { get; set; }
        public string NewCode { get; set; }
        public string Code { get; set; }
        public bool? IsLocked { get; set; }
        public bool? IsProtected { get; set; }
        public bool? Record { get; set; }
        public bool? Versionable { get; set; }
        public bool? OnlyForms { get; set; }
        public string Description { get; set; }
        public string FolderDefault { get; set; }
        public string Parent { get; set; }
        public bool? IsStorageType { get; set; }
        public bool? OrderChildrenByDate { get; set; }
        public bool? AreHoldersBeforeDocuments { get; set; }
        public string Users { get; set; }
        public string OrganizationGroups { get; set; }
        public string Type { get; set; }
        public bool? EnabledOrg { get; set; }
    }
}
