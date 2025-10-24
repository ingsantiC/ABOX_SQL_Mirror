namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Adapting.Core.Contents;

    using Common.Data;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class ContactRepositoryFixture : CoreRepositoryFixtureBase
    {
        public IRepository<Contact> ContactRepository { get; set; }

        public IRepository<Comment> CommentRepository { get; set; }

        protected override void Setup()
        {
            this.ContactRepository = ServiceLocator.Current.GetInstance<IRepository<Contact>>();

            this.CommentRepository = ServiceLocator.Current.GetInstance<IRepository<Comment>>();
        }

        [Test]
        public void CanGetUpdateAndDeleteContacts()
        {            
            var contacts = ContactRepository.FindAll();
            var numContacts = contacts.Count();
            Assert.Greater(numContacts, 0);

            var contact1 = ContactRepository.FindOne(x => x.Name == "Primer Contacto");
            contact1.Name = "Primer Contacto modificado";
            ContactRepository.Update(contact1);

            var modifiedContact = ContactRepository.Get(contact1.Id);
            Assert.AreEqual("Primer Contacto modificado", modifiedContact.Name);           

            ContactRepository.Delete(modifiedContact);

            Assert.Greater(numContacts, ContactRepository.FindAll().Count());
        }

        [Test]
        public void SaveContact_WithComments_AddCommentsToContact()
        {
           var contact1 = ContactRepository.FindOne(x => x.Name == "Primer Contacto");

            var comment1 = new Comment
                               {
                                   Subject = "subject2",
                                   Text = "some comments",
                                   Date = DateTime.Now,
                                   UserName = "userTest",
                                   Content = contact1
                               };
            this.CommentRepository.SaveOrUpdate(comment1);


            var comment2 = new Comment
                               {
                                   Subject = "subject1",
                                   Text = "other comments",
                                   Date = DateTime.Now,
                                   UserName = "userTest",
                                   Content = contact1
                               };
            this.CommentRepository.SaveOrUpdate(comment2);
            
            contact1.AddComment(comment1);
            contact1.AddComment(comment2);
            ContactRepository.SaveOrUpdate(contact1);

            var contactWithComments = ContactRepository.FindOne(x => x.Name == "Primer Contacto");

            Assert.That(contactWithComments.Comments.Count==2);
        }

        protected override void CreateTestData()
        {
            
            var contact1 = new Contact
                            {
                                DateCreated = DateTime.Now,
                                DateModified = DateTime.Now,                                
                                Name = "Primer contacto",
                                Code = "cont-01",
                                Email = "prueba@prueba.com",
                                FirstName = "Contacto",
                                LastName = "Primero",
                                BirthdayDate = DateTime.Now,
                            };

            ContactRepository.SaveOrUpdate(contact1);
            FlushAndEvict(contact1);
        }
    }
}
