namespace Adapting.Core.TestHelpers.Web
{
    using Metadata;
    using Core.Web.Providers;
    using NUnit.Framework;

    public abstract class BaseControllerFixture : ControllerTestBase
    {
        protected IModuleProvider ModuleProvider { get; set; }

        protected ICustomFieldService CustomFieldService { get; set; }

        [SetUp]
        public virtual void BaseControllerFixtureSetup()
        {

        }
    }
}