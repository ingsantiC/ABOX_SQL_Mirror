namespace Adapting.Core.Tests.Contents
{
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.Metadata;
    using NUnit.Framework;
    using TestHelpers;

    [TestFixture]
    public class StaticContentTests
    {
        private StaticContent content;

        [SetUp]
        public void Init()
        {
            content = new TestContent();

            var schema = new Schema { Code = "schema" };
            var field = new StringField { Code = "test", Schema = schema };

            content.FieldValues.Add(new FieldValue { Field = field, Value = "value" });
        }

        [Test]
        public void GetProperty_WithUnexisting_GetsNull()
        {
            var value = content.GetProperty("invented.property");

            Assert.That(value, Is.Null);
        }

        [Test]
        public void GetProperty_WithExisting_GetsValue()
        {
            var value = content.GetProperty("test");

            Assert.That(value.Value, Is.EqualTo("value"));
        }

        [Test]
        public void GetSchemas_GetsListOfSchemas()
        {
            var schemas = content.Schemas;

            Assert.That(schemas.Count, Is.EqualTo(1));
        }

        [Test]
        public void AddContent_AddsContentToBothSides()
        {
            var subContent = new TestContent();

            content.AddChildren(subContent);

            Assert.That(content.Contents.Contains(subContent));
            Assert.That(subContent.Parent, Is.EqualTo(content));
        }

        [Test]
        public void RemoveContent_RemovesContentFromBothSides()
        {
            var subContent = new TestContent();

            content.AddChildren(subContent);
            content.RemoveChildren(subContent);

            Assert.That(content.Contents.Contains(subContent), Is.False);
            Assert.That(subContent.Parent, Is.Null);
        }

        [Test]
        public void RemoveContent_Unexisting_DoesntFail()
        {
            var subContent = new TestContent();

            content.RemoveChildren(subContent);

            Assert.That(content.Contents.Contains(subContent), Is.False);
            Assert.That(subContent.Parent, Is.Null);
        }

        [Test]
        public void GetContents_WithExistingSubcontent_ReturnsList()
        {
            var subContent = new TestContent();

            content.AddChildren(subContent);

            var contents = content.GetContents<TestContent>();

            Assert.That(contents.Count, Is.EqualTo(1));
        }

        [Test]
        public void GetContents_WithUnexistingSubcontent_ReturnsEmpty()
        {
            var subContent = new TestContent();

            content.AddChildren(subContent);

            var contents = content.GetContents<DumbContent>();

            Assert.That(contents.Count, Is.EqualTo(0));
        }

        [Test]
        public void GetChildCount_WithMixedChildren_ReturnsChildrenCount()
        {
            content.AddChildren(new TestContent());
            content.AddChildren(new DumbContent());

            Assert.That(content.GetChildCount(false), Is.EqualTo(2));
        }

        [Test]
        public void GetChildCount_WithMixedChildrenRecursive_ReturnsChildrenCount()
        {
            var subcontent = new TestContent();

            subcontent.AddChildren(new DumbContent());

            content.AddChildren(subcontent);
            content.AddChildren(new DumbContent());

            Assert.That(content.GetChildCount(false), Is.EqualTo(2));
            Assert.That(content.GetChildCount(true), Is.EqualTo(3));
        }

        [Test]
        public void GetChildCountT_WithMixedChildren_ReturnsChildrenCount()
        {
            content.AddChildren(new TestContent());
            content.AddChildren(new DumbContent());

            Assert.That(content.GetChildCount<TestContent>(false), Is.EqualTo(1));
        }

        [Test]
        public void GetChildCountT_WithMixedChildrenRecursive_ReturnsChildrenCount()
        {
            var subcontent = new TestContent();

            subcontent.AddChildren(new DumbContent());
            subcontent.AddChildren(new TestContent());

            content.AddChildren(subcontent);
            content.AddChildren(new DumbContent());

            Assert.That(content.GetChildCount<DumbContent>(true), Is.EqualTo(2));
            Assert.That(content.GetChildCount<TestContent>(true), Is.EqualTo(2));
        }

        private class DumbContent : StaticContent
        {
            public override string Reference
            {
                get { return "Dumb"; }
            }
        }
    }
}
