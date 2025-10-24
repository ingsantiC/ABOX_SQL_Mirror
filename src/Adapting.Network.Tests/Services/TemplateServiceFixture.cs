namespace Adapting.Network.Tests.Services
{
    using Adapting.Core.Template;
    using Adapting.Core.TestHelpers;
    using Common.Data;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class TemplateServiceFixture : ComplexTestBase
    {
        private MockRepository mock;

        private IRepository<Template> templateRepository;

        private ITemplateService templateService;

        [SetUp]
        public void Setup()
        {
            mock = new MockRepository();
            templateRepository = mock.StrictMock<IRepository<Template>>();
            templateService = new TemplateService(templateRepository);
        }


        [Test]
        public void CanSaveGetAndDeleteTemplates()
        {
            var template = new Template
            {
                Name = "template1",
                Entity = TemplateEntity.Form
            };

            var template2 = new Template
            {
                Name = "template2",
                Entity = TemplateEntity.Form
            };


            using (mock.Record())
            {
                Expect.Call(templateRepository.SaveOrUpdate(template)).IgnoreArguments().Return(template);
                Expect.Call(templateRepository.Get(1)).IgnoreArguments().Return(template).Repeat.Times(2);
                Expect.Call(() => templateRepository.Delete(template)).Repeat.Twice();
            }

            using (mock.Playback())
            {
                var k1 = templateService.SaveTemplate(template);
                var k2 = templateService.GetTemplate(template2.Id);
                templateService.DeleteTemplate(k1.Id);
                templateService.DeleteTemplate(k2);

                Assert.AreEqual(template, template);
                Assert.AreEqual(template, k2);
            }
        }

    }
}
