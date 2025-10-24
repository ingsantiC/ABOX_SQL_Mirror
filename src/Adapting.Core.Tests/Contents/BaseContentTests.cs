using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Core.Tests.Contents
{
    using Core.Contents;
    using Core.Web.Contents;
    using NUnit.Framework;

    [TestFixture]
    public class BaseContentTests
    {
        [Test]
        public void Name_EqualsReference()
        {
            var content = new TestContent();

            Assert.That(content.Name, Is.EqualTo(content.Reference));
        }

        private class TestContent : BaseContent
        {
            private bool hasAclCache;

            public override string Reference
            {
                get { return "TestContent"; }
            }

            public override bool HasCachedAcl
            {
                get { return false; }
                set { hasAclCache = value; }
            }


            public override string Code
            {
                get;
                set;
            }

            public override IPropertyValue GetProperty(string name)
            {
                throw new NotImplementedException();
            }

            public override void SetProperty(string name, IPropertyValue value)
            {
                throw new NotImplementedException();
            }
        }
    }
}
