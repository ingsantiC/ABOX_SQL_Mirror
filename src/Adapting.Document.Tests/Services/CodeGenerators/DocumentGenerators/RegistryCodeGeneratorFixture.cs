namespace Adapting.Document.Tests.Services.CodeGenerators.DocumentGenerators
{
    using System;
    using Castle.MicroKernel.Registration;
    using Common.Data;
    using Common.Exceptions;
    using Core.Application;
    using Document.Services.CodeGenerators.Context;
    using Document.Services.CodeGenerators.DocumentGenerators;
    using NUnit.Framework;
    using Document.Domain;
    using Rhino.Mocks;
    using Adapting.Core.Metadata;

    [TestFixture]
    public class RegistryCodeGeneratorFixture : BaseCodeGeneratorFixture
    {
        public IRepository<Document> DocumentRepository { get; set; }

        public RegistryCodeGenerator Generator { get; set; }

        public IConfigurationService ConfigurationService { get; set; }

        [SetUp]
        public void Setup()
        {
            ConfigurationService = Mock.DynamicMock<IConfigurationService>();
            
            Container.Register(Component.For<IConfigurationService>().Instance(ConfigurationService));

            Generator = new RegistryCodeGenerator();           
        }

        [Test]
        public void Generate_NormalDocumentCode_ValidCode()
        {
            var partialDateCode = String.Format("{0:yy.MM.}", DateTime.Now);            

            string code;

            using (Mock.Record())
            {
                
            }
            using (Mock.Playback())
            {
                var clase = new Class();
                var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.Normal,clase);

                code = Generator.Generate(context);
            }

            Assert.IsNotNullOrEmpty(code);

            Assert.IsTrue(code.StartsWith(partialDateCode));
        }

        [Test]
        public void Generate_InputDocumentCode_ValidCode()
        {
            string code;
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.In,clase);

            var keyword = string.Format("LastSequentialCodeFor{0}", context.Mode);

            var configurationEntry = new ConfigurationEntry { Value = string.Format("IN.{0}.00025", DateTime.Now.Year) };

            using (Mock.Record())
            {
                Expect.Call(ConfigurationService.GetConfigurationEntry("Document", keyword)).Return(configurationEntry);
            }
            using (Mock.Playback())
            {               
                code = Generator.Generate(context);
            }

            Assert.IsNotNullOrEmpty(code);

            Assert.AreEqual(string.Format("IN.{0}.00026", DateTime.Now.Year), code);
        }

        [Test]
        public void Generate_InputFirstDocumentCode_ValidCode()
        {
            string code;
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.In,clase);

            var keyword = string.Format("LastSequentialCodeFor{0}", context.Mode);            

            using (Mock.Record())
            {
                Expect.Call(ConfigurationService.GetConfigurationEntry("Document", keyword)).Return(null);
            }
            using (Mock.Playback())
            {
                code = Generator.Generate(context);
            }

            Assert.IsNotNullOrEmpty(code);

            Assert.AreEqual(string.Format("IN.{0}.00001", DateTime.Now.Year), code);
        }

        [Test]
        public void Generate_InputFirstDocumentCodeOfTheYear_ValidCode()
        {
            string code;
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.In,clase);

            var keyword = string.Format("LastSequentialCodeFor{0}", context.Mode);

            var configurationEntry = new ConfigurationEntry { Value = "IN.2010.15984" };

            using (Mock.Record())
            {
                Expect.Call(ConfigurationService.GetConfigurationEntry("Document", keyword)).Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                code = Generator.Generate(context);
            }

            Assert.IsNotNullOrEmpty(code);

            Assert.AreEqual(string.Format("IN.{0}.00001", DateTime.Now.Year), code);
        }

        [Test]
        public void Generate_InputMaxDocumentCode_ValidCode()
        {
            string code;
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.In,clase);

            var keyword = string.Format("LastSequentialCodeFor{0}", context.Mode);

            var configurationEntry = new ConfigurationEntry { Value = string.Format("IN.{0}.99999", DateTime.Now.Year) };

            using (Mock.Record())
            {
                Expect.Call(ConfigurationService.GetConfigurationEntry("Document", keyword)).Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                code = Generator.Generate(context);
            }

            Assert.IsNotNullOrEmpty(code);

            Assert.AreEqual(string.Format("IN.{0}.100000", DateTime.Now.Year), code);
        }

        [Test]
        public void Generate_OutputDocumentCode_ValidCode()
        {
            string code;
            var clase = new Class();
            var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.Out,clase);

            var keyword = string.Format("LastSequentialCodeFor{0}", context.Mode);

            var configurationEntry = new ConfigurationEntry { Value = string.Format("OUT.{0}.00025", DateTime.Now.Year) };

            using (Mock.Record())
            {
                Expect.Call(ConfigurationService.GetConfigurationEntry("Document", keyword)).Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                code = Generator.Generate(context);
            }

            Assert.IsNotNullOrEmpty(code);

            Assert.AreEqual(string.Format("OUT.{0}.00026", DateTime.Now.Year), code);
        }

        [Test]
        [ExpectedException(typeof(InvalidContentCodeGenerationException))]
        public void Generate_InvalidPreviousDocumentCodeFormat_ThrowException()
        {
            string code;

            var clase = new Class();
            var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.Out,clase);

            var keyword = string.Format("LastSequentialCodeFor{0}", context.Mode);

            var configurationEntry = new ConfigurationEntry { Value = "OUT.00025" };

            using (Mock.Record())
            {
                Expect.Call(ConfigurationService.GetConfigurationEntry("Document", keyword)).Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                code = Generator.Generate(context);
            }          
        }
    }
}
