namespace Adapting.Network.Tests.Services
{
    using Adapting.Core.Contents;
    using Adapting.Core.Forms;
    using Adapting.Core.TestHelpers;
    using Common.Culture;
    using Common.Data;
    using NUnit.Framework;
    using Network.Services;
    using Rhino.Mocks;

    public class FormServiceFixture : ComplexTestBase
    {
        private MockRepository Mock;
        private IRepository<FormField> formFieldRepository;
        private IRepository<Form> formRepository;
        private IFormService formService;
        private IRepositoryService repositoryService;

        [SetUp]
        public void Setup()
        {
            Mock = new MockRepository();
            formRepository = Mock.StrictMock<IRepository<Form>>();
            formFieldRepository = Mock.StrictMock<IRepository<FormField>>();
            repositoryService = Mock.StrictMock<IRepositoryService>();
            formService = new FormService(repositoryService,formRepository, formFieldRepository);
        }


        [Test]
        public void CanSaveGetAndDeleteForms()
        {
            var form1 = new Form { Name = new CultureString("es", "Formulario 1"), Code = "01.01" };
            var form2 = new Form { Name = new CultureString("es", "Formulario 1"), Code = "01.02" };

            using (Mock.Record())
            {
                Expect.Call(formRepository.SaveOrUpdate(form1)).Return(form1);
                Expect.Call(formRepository.Get(1)).IgnoreArguments().Return(form1).Repeat.Times(2);
                Expect.Call(() => formRepository.Delete(form1)).Repeat.Twice();
            }

            using (Mock.Playback())
            {
                var f1 = formService.SaveForm(form1);
                var f2 = formService.GetForm(form2.Id);
                formService.DeleteForm(f1.Id);
                formService.DeleteForm(f2);

                Assert.AreEqual(form1, form1);
                Assert.AreEqual(form1, f2);
            }
        }
    }
}
