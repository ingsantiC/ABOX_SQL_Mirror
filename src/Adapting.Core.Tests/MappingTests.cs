namespace Adapting.Core.Tests
{
    using Mappings.Application;
    using Mappings.Contents;
    using Mappings.Membership;
    using Mappings.Metadata;
    using Mappings.Portal;
    using Mappings.Search;
    using Mappings.Workflow;
    using NUnit.Framework;

    [TestFixture]
    public class MappingTests
    {
        [Test]
        public void CreateAllApplicationMappings()
        {
            new AccessLogMap();
            new ConfigurationEntryMap();
            new EventLogMap();
            new StaticContentLogMap();
            new WorkflowLogMap();
        }

        [Test]
        public void CreateAllContentMappings()
        {
            new ContentPermissionMap();
            new ContentRelationMap();
            new FileMap();
            new StaticContentMap();
        }

        [Test]
        public void CreateAllMembershipMappings()
        {
            new OrganizationContentMap();
            new OrganizationGroupMap();
            new OrganizationMap();
            new OrganizationTypeMap();
            new PermissionMap();
            new RoleMap();
            new UserContentMap();
            new UserGroupMap();
            new UserMap();
            new UserTypeMap();
        }

        [Test]
        public void CreateAllMetadataMappings()
        {
            new EntityTypeBaseMap();
            new FieldMap();
            new FieldValueMap();
            new ListElementMap();
            new MasterListElementMap();
            new MasterListMap();
            new SchemaMap();
        }

        [Test]
        public void CreateAllPortalMappings()
        {
            new ActionMenuEntryMap();
            new MenuEntryMap();
            new MenuMap();
            new RootMenuEntryMap();
            new SiteViewMap();
        }

        [Test]
        public void CreateAllWorkflowMappings()
        {
            new WorkflowMap();
        }

        [Test]
        public void CreateAllSearchEntryMappings()
        {
            new SavedSearchMap();
        }
    }
}
