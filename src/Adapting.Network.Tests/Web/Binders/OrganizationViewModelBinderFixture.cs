namespace Adapting.Network.Tests.Web.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Services;
    using Adapting.Core.TestHelpers.Web;
    using NUnit.Framework;
    using Network.Web.Binders;
    using TestServices;
    using Network.Web.Models.Membership;

    [TestFixture]
    public class OrganizationViewModelBinderFixture : ViewModelBinderFixtureBase<OrganizationViewModel>
    {
       
        public override void Init()
        {
            binder = new OrganizationViewModelBinder { UserService = new TestUserService(), CustomFieldService = new TestCustomFieldService() };
            this.context.ModelName = "organizationViewModel";

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void CanBindFillAccessLogFilter()
        {
            controller.ControllerContext.RouteData.Values.Add("id", "1");

            valueProvider.Add("name", new ValueProviderResult("name", "name", CultureInfo.CurrentCulture));
            valueProvider.Add("description", new ValueProviderResult("description", "description", CultureInfo.CurrentCulture));
            valueProvider.Add("hUsers", new ValueProviderResult(new[] { "3BC602ED-31DF-4EEF-A8DC-9C7F57B5D27E", "094AC76A-F1A0-486C-8DDC-37612899568E" }, "3BC602ED-31DF-4EEF-A8DC-9C7F57B5D27E,094AC76A-F1A0-486C-8DDC-37612899568E", CultureInfo.CurrentCulture));
            valueProvider.Add("organizationGroups", new ValueProviderResult(new[] { "52F2D218-95B0-4397-93B3-2B64B0570DD4", "F4C32069-C7FF-4CA2-A0BE-DC2E29A9B5B0" }, "52F2D218-95B0-4397-93B3-2B64B0570DD4,F4C32069-C7FF-4CA2-A0BE-DC2E29A9B5B0", CultureInfo.CurrentCulture));
            valueProvider.Add("organizationType", new ValueProviderResult(Guid.Empty, Guid.Empty.ToString(), CultureInfo.CurrentCulture));

            var model = (OrganizationViewModel)binder.BindModel(controller.ControllerContext, context);

            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Item);
            Assert.AreEqual("name",model.Item.Name);
            Assert.AreEqual("description",model.Item.Description);
            Assert.IsInstanceOf(typeof(IList<User>), model.Item.Users);
            Assert.IsInstanceOf(typeof(IList<OrganizationGroup>), model.Item.OrganizationGroups);
            Assert.IsInstanceOf(typeof(OrganizationType), model.Item.OrganizationType);
        }
    }
}
