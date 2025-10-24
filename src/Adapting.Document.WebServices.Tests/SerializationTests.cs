namespace Adapting.Document.WebServices.Tests
{
    using System;
    using System.Collections.Generic;

    using Adapting.Common.XmlRpc;

    using Impl;
    using NUnit.Framework;

    [TestFixture]
    public class SerializationTests
    {
        [Test]
        public void SerializeDocumentType_ReturnsExpected()
        {
            // Dependiendo del framework y el entorno sale una cosa u otra
            const string expected = "<SerializableDocumentType xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><idTipo>12345</idTipo><codigoTipo>12345</codigoTipo><nombre>TestType</nombre></SerializableDocumentType>";
            const string expected2 = "<SerializableDocumentType xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><idTipo>12345</idTipo><codigoTipo>12345</codigoTipo><nombre>TestType</nombre></SerializableDocumentType>";

            var type = new SerializableDocumentType
                           {
                               Id = "12345",
                               Code = "12345",
                               Name = "TestType"
                           };

            var result = CommonApi.Serialize(type, false);

            Assert.That(result, Is.EqualTo(expected).Or.EqualTo(expected2));
        }

        [Test]
        public void SerializeDocumentTypeList_ReturnsExpected()
        {
            const string expected = "<dsDocument xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><TiposDocumentales><idTipo>12345</idTipo><codigoTipo>12345</codigoTipo><nombre>TestType</nombre></TiposDocumentales><TiposDocumentales><idTipo>67890</idTipo><codigoTipo>67890</codigoTipo><nombre>TestType2</nombre></TiposDocumentales></dsDocument>";
            const string expected2 = "<dsDocument xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><TiposDocumentales><idTipo>12345</idTipo><codigoTipo>12345</codigoTipo><nombre>TestType</nombre></TiposDocumentales><TiposDocumentales><idTipo>67890</idTipo><codigoTipo>67890</codigoTipo><nombre>TestType2</nombre></TiposDocumentales></dsDocument>";

            var type = new SerializableDocumentType
            {
                Id = "12345",
                Code = "12345",
                Name = "TestType"
            };

            var type2 = new SerializableDocumentType
            {
                Id = "67890",
                Code = "67890",
                Name = "TestType2"
            };

            var list = new SerializableDocumentTypeList
                           {
                               DocumentTypes = new List<SerializableDocumentType> {type, type2}
                           };

            var result = CommonApi.Serialize(list, false);

            Assert.That(result, Is.EqualTo(expected).Or.EqualTo(expected2));
        }

        [Test]
        public void SerializeCaseFolder_ReturnsExpected()
        {          
            var caseFolder = new SerializableCaseFolder
                {
                    Code = "123456", 
                    Author = "c.millan",                    
                    DateCreated = DateTime.Now.ToString(),
                    DateModified = DateTime.Now.ToString(),
                    Language = "es-ES",
                    Title = "expdt ventas",                    
                    Description = "desc",
                    IsProtected = "false",
                    IsClosed = "false",
                    IsLabeled = "true",
                    FolderCode = "folderCode",
                    CaseFolderTypeCode = "TypeCode",
                    WorkflowState = "pending",
                    WorkflowStateDate = DateTime.Now.ToString(),
                    CaseFolderElements = new List<SerializableCaseFolderElement>
                        {
                            new SerializableCaseFolderElement
                                {
                                    Code = "holderCode01",
                                    IsMandatory = true
                                }
                        }
                };

            var caseFolders = new SerializableCaseFolderList
            {
                CaseFolders = new List<SerializableCaseFolder> { caseFolder }
                
            };

            var result = CommonApi.Serialize(caseFolders, false);

            Assert.IsNotNull(result);

            Assert.IsTrue(result.Contains("123456"));
            Assert.IsTrue(result.Contains("<caseFolderType>TypeCode</caseFolderType>"));

            Assert.IsTrue(result.Contains("<code>holderCode01</code>"));
        }
    }
}
