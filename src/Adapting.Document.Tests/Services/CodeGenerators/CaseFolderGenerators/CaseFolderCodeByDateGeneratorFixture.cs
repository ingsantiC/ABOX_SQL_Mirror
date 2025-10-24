namespace Adapting.Document.Tests.Services.CodeGenerators.CaseFolderGenerators
{
    using System;
    using System.Collections.Generic;
    using Document.Services.CodeGenerators.Context;
    using Document.Services.CodeGenerators.CaseFolderGenerators;
    using Common.Culture;
    using Document.Domain;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Linq;

    [TestFixture]
    public class CaseFolderCodeByDateGeneratorFixture : BaseCodeGeneratorFixture
    {        
        private CaseFolderCodeByDateGenerator generator;

        private CaseFolderType caseFolderType;
        private CaseFolder caseFolder1, caseFolder2, caseFolder3, caseFolder4;
        private IList<CaseFolder> caseFolders;
        private Folder folder1;

        [SetUp]
        public void Setup()
        {
            generator = new CaseFolderCodeByDateGenerator();

            folder1= new Folder{Name="Carpeta 1", Code="c1"};

            caseFolderType = new CaseFolderType {Name =new CultureString("es","Exp1"), Code = "EXP1" };
            caseFolder1 = new CaseFolder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">CaseFolder del año pasado</value></string>"), EntityType = caseFolderType, DateCreated = DateTime.Now.AddYears(-1), Code="exp.01" };
            caseFolder2 = new CaseFolder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">CaseFolder del 1 de enero de este año</value></string>"), EntityType = caseFolderType, DateCreated = new DateTime(DateTime.Now.Year, 1, 1, 2, 0, 0), Code="exp.02" };
            caseFolder3 = new CaseFolder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">CaseFolder del 31 de diciembre de este año</value></string>"), EntityType = caseFolderType, DateCreated = new DateTime(DateTime.Now.Year, 12, 31, 23, 58, 0), Code = "exp.03" };
            caseFolder4 = new CaseFolder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">CaseFolder de otro tipo</value></string>") };

            caseFolders = new List<CaseFolder> { caseFolder1, caseFolder2, caseFolder3, caseFolder4 };

        }

        [Test]
        public void CanGenerateCodeByType()
        {
            using (Mock.Record())
            {
                Expect.Call(DocumentService.FindAllCaseFolders()).Return(caseFolders.AsQueryable());
            }

            using (Mock.Playback())
            {
                var result = generator.Generate(new CaseFolderCodeGenerationContext(caseFolderType, folder1));

                Assert.That(result.StartsWith("E-" + caseFolderType.Code));
                Assert.AreEqual(result.Split('.').Length,3);
                Assert.AreEqual(result.Split('.')[2].Length,3);
                Assert.AreEqual(result.Split('.')[2], "004");
            }
        }

    }
}
