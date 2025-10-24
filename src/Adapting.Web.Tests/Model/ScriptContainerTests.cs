using System;

namespace Adapting.Web.Tests.Model
{
    using System.Collections;
    using System.Web;
    using Adapting.Network.Web.Models;
    using Core.Web.Models;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class ScriptContainerTests
    {
        private HttpContextBase context;

        [SetUp]
        public void Init()
        {
            var mocks = new MockRepository();

            IDictionary items = new Hashtable();
            this.context = mocks.Stub<HttpContextBase>();
            SetupResult.For(context.Items).Return(items);

            mocks.ReplayAll();   
        }

        [Test]
        public void TestEmptyContainerPrintsEmptyScript()
        {
            var sc = new ScriptContainer(this.context);

            sc.Add(string.Empty);

            Assert.AreEqual(String.Empty, sc.ToString());
        }

        [Test]
        public void TestContainerPrintsScriptTags()
        {
            var sc = new ScriptContainer(this.context);

            sc.Add("TEST");

            Assert.AreEqual("<script type=\"text/javascript\">\nTEST" + Environment.NewLine + "\n</script>\n",
                            sc.ToString());
        }
    }
}
