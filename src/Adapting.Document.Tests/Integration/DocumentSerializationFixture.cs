namespace Adapting.Document.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.Serialization;
    using System.Text;
    using System.Xml;
    using Common.Culture;
    using Common.Data;
    using Common.Serializers;
    using Core.TestHelpers;
    using Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Document.Domain;
    using TestServices;

    [Category("NHibernate")]
    [TestFixture]
    public class DocumentSerializationFixture : RepositoryFixtureBase
    {
        protected IRepository<DocumentType> documentTypeRepository;
        protected IRepository<Document> documentRepository;
        protected IRepository<Folder> folderRepository;
        private IRepository<Keyword> keywordRepository;

        private Guid doc1Id;
        private IDocumentService documentService;
        private const string xmlPath = "SerializedObject.xml";

        protected override void Setup()
        {
            documentTypeRepository = ServiceLocator.Current.GetInstance<IRepository<DocumentType>>();
            documentRepository = ServiceLocator.Current.GetInstance<IRepository<Document>>();
            folderRepository = ServiceLocator.Current.GetInstance<IRepository<Folder>>();
            keywordRepository = ServiceLocator.Current.GetInstance<IRepository<Keyword>>();

            documentService = new TestDocumentService();
        }

        [Test]
        public void Serialize_DocumentFromRepository()
        {
            var document = this.documentRepository.Get(doc1Id);

            DataContractSerializeToFile(document, xmlPath);
            var deserializedDocument = FileToSerializableObject<Document>(xmlPath);

            Assert.AreEqual(document.Name, deserializedDocument.Name);
            //Assert.AreEqual(document.Keywords.Count,deserializedDocument.Keywords.Count);
        }

        [Test]
        public void SerializeAndDeserializeDummyClassFixture()
        {
            var subDummy = new SubDummyClass { Id = 1 };
            var subDummy1 = new SubDummyClass { Id = 2 };

            var dummyClass = new DummyClass
                                 {
                                     Name = "Dummy",
                                     Id = new Guid("F52E8C37-D6D1-4E8B-9C1F-E51E843AEACC"),
                                     Description = new CultureString("es", "Test"),
                                     SubDummy = subDummy
                                 };

            subDummy.Parent = dummyClass;

            dummyClass.SubDummies = new List<SubDummyClass> {subDummy, subDummy1};

            DataContractSerializeToFile(dummyClass, xmlPath);

            var result = FileToSerializableObject<DummyClass>(xmlPath);

            Assert.AreEqual(dummyClass.Id, result.Id);
        }

        [Test]
        public void Serialize_DocumentWithDataContracSerializer()
        {
            var keyWord = new Keyword { Word = new CultureString("es", "Test"), Definition = new CultureString("es", "Test") };

            var document = documentService.GetDocument("01.02.23432");
            document.Keywords.Add(keyWord);

            DataContractSerializeToFile(document, xmlPath);

            var deserializedDocument = FileToSerializableObject<Document>(xmlPath);

            Assert.AreEqual(document.Name, deserializedDocument.Name);
        }

        [Test]
        public void Serialize_FoldertWithDataContracSerializer()
        {
            var folder = documentService.GetFolder("1.1");

            DataContractSerializeToFile(folder, xmlPath);

            var deserializedFolder = FileToSerializableObject<Folder>(xmlPath);

            Assert.AreEqual(folder.Name, deserializedFolder.Name);
        }

        [Test]
        public void Serialize_CaseFoldertWithDataContracSerializer()
        {
            var caseFolder = documentService.GetCaseFolder("exp 02");

            DataContractSerializeToFile(caseFolder, xmlPath);

            var deserializedCaseFolder = FileToSerializableObject<CaseFolder>(xmlPath);

            Assert.IsNotNull(deserializedCaseFolder);

            Assert.AreEqual(caseFolder.Name, deserializedCaseFolder.Name);
        }

        [Test]
        public void Serialize_UsingDataContractSurrogate()
        {
            var document = this.documentRepository.Get(doc1Id);
            var serializer = new DataContractSerializer(typeof(Document),null,int.MaxValue,false,true, new HibernateDataContractSurrogate());
            var sb = new StringBuilder();
            var settings = new XmlWriterSettings { Encoding = Encoding.UTF8, OmitXmlDeclaration = true };

            XmlWriter xmlWriterToString = XmlWriter.Create(sb, settings);
            serializer.WriteObject(xmlWriterToString, document);

            xmlWriterToString.Flush();
        }

        private static string DataContractSerializeToFile<T>(T target, string fileName)
        {
            var serializer = new DataContractSerializer(typeof(T));
            var sb = new StringBuilder();
            var file = new FileStream(fileName, FileMode.Create);

            var settings = new XmlWriterSettings { Encoding = Encoding.UTF8, OmitXmlDeclaration = true };

            XmlWriter xmlWriterToString = XmlWriter.Create(sb, settings);
            XmlWriter xmlWriterToFile = XmlWriter.Create(file, settings);

            serializer.WriteObject(xmlWriterToString, target);
            serializer.WriteObject(xmlWriterToFile, target);
            xmlWriterToString.Flush();
            xmlWriterToFile.Flush();

            file.Close();

            return sb.ToString();
        }

        private static T FileToSerializableObject<T>(string fileName)
        {
            var serializer = new DataContractSerializer(typeof(T));

            var file = new FileStream(fileName, FileMode.OpenOrCreate);

            var deserializedObject = (T)serializer.ReadObject(file);

            file.Close();

            return deserializedObject;
        }

        protected override void CreateTestData()
        {
            var folder1 = new Folder
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Author = "super",
                Code = "01.01",
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder1</value></string>"),
                Description = new CultureString("<string default=\"es\"><value lang=\"es\">Folder1</value></string>"),
                IsProtected = false
            };

            folderRepository.SaveOrUpdate(folder1);
            this.FlushAndEvict(folder1);

            var docType1 = new DocumentType
            {
                DateCreated = DateTime.Now.AddYears(-1),
                DateModified = DateTime.Now.AddYears(-1),
                Name = new CultureString("es", "Document Type 1"),
                Code = "DocType1",
                Versionable = false,
                DefaultFolder = folder1,
                Image = Guid.Empty,
                IsLocked = true
            };

            documentTypeRepository.SaveOrUpdate(docType1);
            this.FlushAndEvict(docType1);

            var keyword1 = new Keyword { Code = "P1", Name = "es", Definition = new CultureString("es", "Primera palabra"), Word = new CultureString("es", "Palabra"), DateCreated = DateTime.Now, DateModified = DateTime.Now };
            keywordRepository.SaveOrUpdate(keyword1);
            this.FlushAndEvict(keyword1);

            var doc1 = new Document
            {
                Code = "doc1",
                DateCreated = DateTime.Now.AddYears(-1),
                DateModified = DateTime.Now.AddYears(-1),
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Documento 1</value></string>"),
                Author = "Carlos Millán",
                Description = new CultureString("<string default=\"es\"><value lang=\"es\">Manual desarrollador</value></string>"),
                EntityType = docType1,
                VersionLabel = "1.0",
                VersionSerieId = Guid.NewGuid(),
                WorkflowState = "Aprobado",
                WorkflowStateDate = DateTime.Now
            };

            documentRepository.SaveOrUpdate(doc1);
            doc1.AddKeyWord(keyword1);
            this.FlushAndEvict(doc1);
            doc1Id = doc1.Id;
        }

    }

    [DataContract]
    public class DummyClass
    {
        [DataMember]
        public virtual string Name { get; set; }
        [DataMember]
        public virtual Guid Id { get; set; }

        [DataMember]
        public virtual SubDummyClass SubDummy { get; set; }
        //public virtual User  User { get; set; }

        [DataMember]
        public virtual IList<SubDummyClass> SubDummies { get; set; }

        [DataMember]
        public virtual CultureString Description { get; set; }
    }

    [DataContract]
    public class SubDummyClass
    {
        [DataMember]
        public virtual int Id { get; set; }

        public virtual DummyClass Parent { get; set; }
    }


}
