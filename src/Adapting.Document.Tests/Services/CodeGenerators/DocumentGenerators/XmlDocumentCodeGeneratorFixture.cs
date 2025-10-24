namespace Adapting.Document.Tests.Services.CodeGenerators.DocumentGenerators
{
    using System;
    using Adapting.Core.Metadata;
    using Castle.MicroKernel.Registration;
    using Common.Data;
    using Core.Application;
    using Core.Contents;
    using Document.Domain;
    using Document.Services.CodeGenerators.Context;
    using Document.Services.CodeGenerators.DocumentGenerators;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class XmlDocumentCodeGeneratorFixture : BaseCodeGeneratorFixture
    {
       
        public IRepository<Document> DocumentRepository { get; set; }

        public XmlDocumentCodeGenerator Generator { get; set; }

        public IDocumentSettings DocumentSettings { get; set; }

        public IConfigurationService ConfigurationService { get; set; }

        public IRepositoryService RepositoryService { get; set; }

        public FileRepository FileRepository { get; set; }
       
        [SetUp]
        public void Setup()
        {
            DocumentSettings = Mock.DynamicMock<IDocumentSettings>();

            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(DocumentSettings));

            ConfigurationService = Mock.DynamicMock<IConfigurationService>();

            Container.Kernel.Register(Component.For<IConfigurationService>().Instance(ConfigurationService));

            RepositoryService = Mock.DynamicMock<IRepositoryService>();

            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(RepositoryService));

            Generator = new XmlDocumentCodeGenerator();

            FileRepository = new FileRepository("Document", "TestItems");         
        }

        [Test]
        public void Generate_CanSerializeXml_ExpectedCode()
        {
            var documentType = new DocumentType { Code = "005" };
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(documentType, null, DocumentRegistryMode.In,clase);

            var dateTime = DateTime.Now.ToString("d/M/yyyy");

            using (Mock.Record())
            {
                Expect.Call(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(FileRepository);
                Expect.Call(ConfigurationService.GetConfigurationEntry("document", "key")).IgnoreArguments().Return(null);               
            }
            using (Mock.Playback())
            {
                var code = Generator.Generate(context);

                Assert.AreEqual(string.Format("FAC0200_{0}IN", dateTime), code);
            }
        }

        [Test]
        public void Generate_RuleSequentialNumber_FirstCode()
        {
            var documentType = new DocumentType { Code = "005" };
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(documentType, null, DocumentRegistryMode.In,clase);

            using(Mock.Record())
            {
                Expect.Call(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(FileRepository);
                Expect.Call(ConfigurationService.GetConfigurationEntry("document", "key")).IgnoreArguments().Return(null);
            }
            using(Mock.Playback())
            {
                var code = Generator.Generate(context);                

                Assert.IsTrue(code.Contains("0200"));
            }            
        }

        


        [Test]
        public void Generate_RuleSequentialNumber_NextCode()
        {
            var documentType = new DocumentType { Code = "005" };

            var configurationEntry = new ConfigurationEntry {Value = "208"};
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(documentType, null, DocumentRegistryMode.In,clase);

            using (Mock.Record())
            {
                Expect.Call(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(FileRepository);
                Expect.Call(ConfigurationService.GetConfigurationEntry("document", "key")).IgnoreArguments().Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                var code = Generator.Generate(context);

                Assert.IsTrue(code.Contains("0209"));
            }
        }

        [Test]
        public void Generate_RuleSequentialNumberWithNoDefinedDocumentType_FirstCode()
        {
            var documentType = new DocumentType { Code = "abc" };
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(documentType, null, DocumentRegistryMode.In,clase);

            using (Mock.Record())
            {
                Expect.Call(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(FileRepository);
                Expect.Call(ConfigurationService.GetConfigurationEntry("document", "key")).IgnoreArguments().Return(null);
            }
            using (Mock.Playback())
            {
                var code = Generator.Generate(context);

                Assert.IsTrue(code.Contains("000001"));
            }
        }

        [Test]
        public void Generate_RuleSequentialNumberWithNoDefinedDocumentType_NextCode()
        {
            var documentType = new DocumentType { Code = "abc" };

            var configurationEntry = new ConfigurationEntry { Value = "000321" };
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(documentType, null, DocumentRegistryMode.In,clase);

            using (Mock.Record())
            {
                Expect.Call(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(FileRepository);
                Expect.Call(ConfigurationService.GetConfigurationEntry("document", "key")).IgnoreArguments().Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                var code = Generator.Generate(context);

                Assert.IsTrue(code.Contains("000322"));
            }
        }

        [Test]
        public void Generate_RuleSequentialNumberWithInvalidConfigurationNumber_NextCode()
        {
            var documentType = new DocumentType { Code = "005" };

            var configurationEntry = new ConfigurationEntry { Value = "abc" };
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(documentType, null, DocumentRegistryMode.In,clase);

            using (Mock.Record())
            {
                Expect.Call(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(FileRepository);
                Expect.Call(ConfigurationService.GetConfigurationEntry("document", "key")).IgnoreArguments().Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                var code = Generator.Generate(context);

                Assert.IsTrue(code.Contains("0200"));
            }
        }

        [Test]
        public void Generate_RuleDocumentType_FAC()
        {
            var documentType = new DocumentType { Code = "005" };
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(documentType, null, DocumentRegistryMode.In,clase);

            var configurationEntry = new ConfigurationEntry { Value = "abc" };

            using (Mock.Record())
            {
                Expect.Call(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(FileRepository);
                Expect.Call(ConfigurationService.GetConfigurationEntry("document", "key")).IgnoreArguments().Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                var code = Generator.Generate(context);

                Assert.IsTrue(code.StartsWith("FAC"));
            }
        }


        [Test]
        public void Generate_RuleDocumentType_ALB()
        {
            var documentType = new DocumentType { Code = "006" };
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(documentType, null, DocumentRegistryMode.In,clase);

            var configurationEntry = new ConfigurationEntry { Value = "abc" };

            using (Mock.Record())
            {
                Expect.Call(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(FileRepository);
                Expect.Call(ConfigurationService.GetConfigurationEntry("document", "key")).IgnoreArguments().Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                var code = Generator.Generate(context);

                Assert.IsTrue(code.StartsWith("ALB"));
            }
        }

        [Test]
        public void Generate_RuleDocumentType_NoApply()
        {
            var documentType = new DocumentType { Code = "abc" };
            var clase = new Class();

            var context = new DocumentCodeGenerationContext(documentType, null, DocumentRegistryMode.In, clase);

            using (Mock.Record())
            {
                Expect.Call(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(FileRepository);                
            }
            using (Mock.Playback())
            {
                var code = Generator.Generate(context);

                Assert.IsFalse(code.StartsWith("ALB"));
                Assert.IsFalse(code.StartsWith("FAC"));
            }
        }
    }
}
