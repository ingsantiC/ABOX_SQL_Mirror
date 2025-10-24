namespace Adapting.Core.Tests.Forms
{
    using System;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.Forms;
    using Integration;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class FormRepositoryFixture : CoreRepositoryFixtureBase
    {
        public IRepository<Form> formRepository;
        public IRepository<FormField> formFieldRepository;

        private Guid formId1;
        private Guid formFieldId1;
        private int formEntryId1;
        
        protected override void Setup()
        {
            formRepository = ServiceLocator.Current.GetInstance<IRepository<Form>>();
            formFieldRepository = ServiceLocator.Current.GetInstance<IRepository<FormField>>();
        }

        
        [Test]
        public void CanGetUpdateAndDeleteFormFields()
        {
            var ff1 = formFieldRepository.Get(formFieldId1);
            ff1.Name = new CultureString("es", "campo modificado");
            formFieldRepository.SaveOrUpdate(ff1);

            var ff = formFieldRepository.Get(formFieldId1);
            Assert.AreEqual(ff.Name.SingleString, "campo modificado");

            var numFormFields = formFieldRepository.FindAll().ToList().Count();


            formFieldRepository.Delete(ff);
            Assert.Greater(numFormFields, formFieldRepository.FindAll().ToList().Count());
        }

        [Test]
        public void CanGetUpdateAndDeleteForms()
        {
            var f1 = formRepository.Get(formId1);
            f1.Name = new CultureString("es", "formulario modificado");
            formRepository.SaveOrUpdate(f1);

            var f = formRepository.Get(formId1);
            Assert.AreEqual(f.Name.SingleString, "formulario modificado");

            var numForms = formRepository.FindAll().ToList().Count();

            formRepository.Delete(f);
            var allforms = formRepository.FindAll();
            Assert.Greater(numForms, allforms.Count());
        }

        protected override void CreateTestData()
        {
            var form1 = new Form
                            {
                                Code = "01.01",
                                Name = new CultureString("es", "Form1"),
                                Description = new CultureString("es", "")
                            };
            formRepository.SaveOrUpdate(form1);
            FlushAndEvict(form1);
            formId1 = form1.Id;

            var formfield1 = new FormField
                                 {
                                     Code = "c1",
                                     Name = new CultureString("es", "formField1"),
                                     Form = form1,
                                     Type = "text",
                                     Description = new CultureString("es", "descripcion")
                                 };
            formFieldRepository.SaveOrUpdate(formfield1);
            FlushAndEvict(formfield1);
            formFieldId1 = formfield1.Id;

        }

    }
}
