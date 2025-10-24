namespace Adapting.Core.Tests.Providers
{
    using Core.Web.Extensions.Presentations;
    using Core.Web.Presentation;
    using Core.Web.Providers;
    using NUnit.Framework;
    using Rhino.Mocks;
    using TestHelpers;

    [TestFixture]
    public class ContentPresentationProviderFixture 
    {
        private ContentPresentationProvider provider;
        private MockRepository mocks;

        private IContentPresentation contentPresentation1, contentPresentation2, contentPresentation3;
        [SetUp]
        public void Setup()
        {
            this.provider = new ContentPresentationProvider();

            mocks = new MockRepository();
         
            contentPresentation1 = mocks.DynamicMock<IContentPresentation>();
            contentPresentation2 = mocks.DynamicMock<IContentPresentation>();
            contentPresentation3 = mocks.DynamicMock<IContentPresentation>();

            provider.RegisterContentPresentation(contentPresentation2);
            provider.RegisterContentPresentation(contentPresentation1);
            provider.RegisterContentPresentation(contentPresentation3);
        }

        [Test]
        public void GetContentPresentation_ContentPresentationRegistered_ReturnsContentPresentation()
        {
            var testContent = new TestContent();


            using (mocks.Record())
            {
                Expect.Call(this.contentPresentation1.IsMatch(testContent)).Return(true);
            }

            using (mocks.Playback())
            {

                var resultContentPresentation = provider.GetContentPresentation(testContent);

                Assert.AreEqual(resultContentPresentation,contentPresentation1);
            }
            
        }

        [Test]
        public void GetContentPresentation_NotRegisteredContentPresentation_ReturnsExecption()
        {
             var testContent = new TestContent();

            using (mocks.Record())
            {
                
            }

            using (mocks.Playback())
            {
                var result = provider.GetContentPresentation(testContent);

                Assert.IsAssignableFrom(typeof(DefaultContentPresentation),result);
            }
        }
    }

}
