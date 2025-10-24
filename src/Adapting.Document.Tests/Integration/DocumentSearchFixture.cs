namespace Adapting.Document.Tests.Integration
{
    using System;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using Castle.MicroKernel;
    using Castle.MicroKernel.Registration;
    using Common.Lucene;
    using Core.Web.Metadata;
    using Core.Web.Models.Search;
    using Document.Domain;
    using Common.Culture;
    using Common.Data;
    using Core.Metadata;
    using Lucene.Net.Analysis.Standard;
    using Lucene.Net.Index;
    using Lucene.Net.QueryParsers;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Burrow;
    using NHibernate.Search;
    using NUnit.Framework;
    using Repositories.NHibernate;
    using System.Globalization;

    [Category("NHibernate")]
    [TestFixture]
    public class DocumentSearchFixture : NHDocumentRepositoryFixture
    {
        private IRepository<Schema> schemaRepository;
        private Schema section;
        private Field field;
        private Guid documentCloneId,document2Id,document3Id;
        private readonly string[] fields = new[] { "Title", "Author", "Description", "EntityType", "Code", "Metadata" };
        private FieldProvider provider;
        private CompositionContainer container;
        private CompositionBatch batch;

        protected override void Setup()
        {
            base.Setup();
            schemaRepository = ServiceLocator.Current.GetInstance<IRepository<Schema>>();
            
            //Inicializa FieldProvider
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(StringCriteriaModel).Assembly));
            container = new CompositionContainer(catalog);
            batch = new CompositionBatch();
            provider = new FieldProvider();
            batch.AddPart(provider);
            batch.AddPart(container);
            container.Compose(batch);

            try
            {
                this.Container.Resolve<FieldProvider>();
            }
            catch (ComponentNotFoundException)
            {

                this.Container.Kernel.Register(Component.For<FieldProvider>().Instance(provider));
            }

           
        }

        [Test]
        public void SearchDocumentByAutor()
        {
            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());
            var query = new MultiFieldQueryParser(fields, new SpanishStopAnalyzer());

            var qpb = new BooleanQuery();
            qpb.Add(new TermQuery(new Term("Author", QueryParser.Escape("Carlos"))),BooleanClause.Occur.SHOULD);
            qpb.Add(new TermQuery(new Term("Author", QueryParser.Escape("Millán"))),BooleanClause.Occur.SHOULD);

            var nhQuery = session.CreateFullTextQuery(query.Parse(qpb.ToString()), new[] { typeof(Document) });

            var results = nhQuery.List<Document>();

            Assert.AreEqual(4,results.Count);

            var qp = new TermQuery(new Term("Author", QueryParser.Escape("Carlos")));

            nhQuery = session.CreateFullTextQuery(query.Parse(qp.ToString()), new[] { typeof(Document) });

            results = nhQuery.List<Document>();

            Assert.That(results.Count == 3);

            qp = new TermQuery(new Term("Author", QueryParser.Escape("Perez")));

            nhQuery = session.CreateFullTextQuery(query.Parse(qp.ToString()), new[] { typeof(Document) });

            results = nhQuery.List<Document>();

            Assert.That(results.Count == 1);
        }

        [Test]
        public void SearchDocumentsByTitleAndAuthorFixture()
        {
            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());
            var query = new MultiFieldQueryParser(fields, new StandardAnalyzer());

            //Query = "Title_es:Documento Title_es:pruebas"

            var booleanQuery = new BooleanQuery(true);

            booleanQuery.Add(new TermQuery(new Term("Title_es", QueryParser.Escape("Documento"))), BooleanClause.Occur.SHOULD);
            booleanQuery.Add(new TermQuery(new Term("Title_es", QueryParser.Escape("pruebas"))), BooleanClause.Occur.SHOULD);

            var nhQuery = session.CreateFullTextQuery(query.Parse(booleanQuery.ToString()), new[] { typeof(Document) });

            var results = nhQuery.List<Document>();
            Assert.That(results.Count == 6);

            //Query = "Title_es:Documento Title_es:pruebas +Author:Diego"

            booleanQuery.Add(new TermQuery(new Term("Author", QueryParser.Escape("Diego"))), BooleanClause.Occur.MUST);

            nhQuery = session.CreateFullTextQuery(query.Parse(booleanQuery.ToString()), new[] { typeof(Document) });

            results = nhQuery.List<Document>();
            Assert.That(results.Count == 1);
        }

       

        [Test]
        public void SearchDocumentByMetadataFixture()
        {
            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());
            var query = new MultiFieldQueryParser(fields, new StandardAnalyzer());

            //Query = "schema1.meta1:Metadata"

            var booleanQuery = new BooleanQuery(true);

            booleanQuery.Add(new TermQuery(new Term("schema1.meta1", QueryParser.Escape("Metadata"))), BooleanClause.Occur.SHOULD);

            var nhQuery = session.CreateFullTextQuery(query.Parse(booleanQuery.ToString()), new[] { typeof(Document) });

            var results = nhQuery.List<Document>();

            Assert.That(results.Count == 2);
        }

        [Test]
        public void SearchDocumentByDateMetadataFixture()
        {
            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());
            var query = new MultiFieldQueryParser(fields, new StandardAnalyzer());

            var initDate = DateTime.Now.AddDays(-2).Date.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            var endDate = DateTime.Now.AddDays(1).Date.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);


            var rangeQuery =
                new RangeQuery(new Term("schema1.metaInitDate", initDate),
                               new Term("schema1.metaInitDate", endDate), true);

            //Query = "schema1.meta1:Metadata"

            var booleanQuery = new BooleanQuery(true);

            booleanQuery.Add(rangeQuery, BooleanClause.Occur.SHOULD);

            var nhQuery = session.CreateFullTextQuery(query.Parse(booleanQuery.ToString()), new[] { typeof(Document) });

            var results = nhQuery.List<Document>();

            Assert.That(results.Count == 1);
        }

        [Ignore("Hay que revisar el repositorio de documentos en el que se está buscando.")]
        [Test]
        public void SearchByDateCreatedFixture()
        {

            //docclone y doc1 tienen fecha de creacion entre el 15 y el 30 de hace dos meses.
            //doc2 y doc3 tienen fecha de creación entre el 1 y el 15 del mes pasado.

            var docclone = documentRepository.Get(documentCloneId);
            var doc2 = documentRepository.Get(document2Id);
            var doc3 = documentRepository.Get(document3Id);

            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());
            var query = new MultiFieldQueryParser(fields, new StandardAnalyzer());

            //Query = Buscar todos los documentos con fecha de creación desde el 1 del hace dos meses y el 30 del mes pasado."
            //El Resultado deberia ser docclone, doc1, doc2, doc3;

            var initDate = DateTime.Now.AddMonths(-2).AddDays(1 - DateTime.Now.Day).Date;

            var endDate = DateTime.Now.AddMonths(-1).AddDays(30 - DateTime.Now.Day).Date;

            
            var rangeQuery =
                new RangeQuery(new Term("DateCreated", string.Format("{0}", initDate.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture))),
                               new Term("DateCreated", string.Format("{0}", endDate.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture))), true);

          
            var booleanQuery = new BooleanQuery(true);
            booleanQuery.Add(rangeQuery , BooleanClause.Occur.SHOULD);
            var nhQuery = session.CreateFullTextQuery(query.Parse(booleanQuery.ToString()), new[] { typeof(Document) });
            var results = nhQuery.List<Document>();
            Assert.That(results.Count == 4);

            //Query = Buscar todos los documentos con fecha de creación entre el 20 de hace dos meses y el 10 del mes pasado."
            //El Resultado deberia ser doc1, doc2;

            initDate = DateTime.Now.AddMonths(-2).AddDays(20 - DateTime.Now.Day).Date;
            endDate = DateTime.Now.AddMonths(-1).AddDays(10 - DateTime.Now.Day).Date; 

            rangeQuery =
                new RangeQuery(new Term("DateCreated", string.Format("{0}", initDate.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture))),
                               new Term("DateCreated", string.Format("{0}", endDate.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture))), true);

            booleanQuery = new BooleanQuery(true);
            booleanQuery.Add(rangeQuery, BooleanClause.Occur.SHOULD);
            nhQuery = session.CreateFullTextQuery(query.Parse(booleanQuery.ToString()), new[] { typeof(Document) });
            results = nhQuery.List<Document>();
            Assert.That(results.Count == 2);
            Assert.That(results.Contains(docclone));
            Assert.That(results.Contains(doc2));

            //Query = Buscar todos los documentos que se crearon el 15 del mes pasado."
            //El Resultado deberia ser doc3;

            initDate = DateTime.Now.AddMonths(-1).AddDays(15 - DateTime.Now.Day).Date;
            endDate = DateTime.Now.AddMonths(-1).AddDays(16 - DateTime.Now.Day).Date.AddMinutes(-1); 

            rangeQuery =
                new RangeQuery(new Term("DateCreated", string.Format("{0}", initDate.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture))),
                               new Term("DateCreated", string.Format("{0}", endDate.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture))), true);

            booleanQuery = new BooleanQuery(true);
            booleanQuery.Add(rangeQuery, BooleanClause.Occur.SHOULD);
            nhQuery = session.CreateFullTextQuery(query.Parse(booleanQuery.ToString()), new[] { typeof(Document) });
            results = nhQuery.List<Document>();
            Assert.That(results.Count == 1);
            Assert.That(results.Contains(doc3));
        }

        [Test]
        public void SearchByFolderFixture()
        {
            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());

            var query = new TermQuery(new Term("Folder", folderId2.ToString()));

            var nhQuery = session.CreateFullTextQuery(query, new[] { typeof(Document) });
            var results = nhQuery.List<Document>();
            Assert.AreEqual(2,results.Count);
        }

        [Test]
        public void SearchByParentsFixture()
        {
            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());

            var query = new TermQuery(new Term("Parents", folderId1.ToString()));

            var nhQuery = session.CreateFullTextQuery(query, new[] { typeof(Document) });
            var results = nhQuery.List<Document>();
            Assert.AreEqual(4, results.Count);

        }

        [Test]
        public void SearchByParentsAndFolderFixture()
        {
            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());

            var query = new BooleanQuery();

            var folderQuery = new TermQuery(new Term("Folder", folderId1.ToString()));
            var parenstQuery=new TermQuery(new Term("Parents", folderId1.ToString()));

            query.Add(folderQuery, BooleanClause.Occur.SHOULD);
            query.Add(parenstQuery, BooleanClause.Occur.SHOULD);

            var nhQuery = session.CreateFullTextQuery(query, new[] { typeof(Document) });
            var results = nhQuery.List<Document>();
            Assert.AreEqual(6, results.Count);

        }
        protected override void CreateTestData()
        {
            //Setup();

            // Esquema de los datos de Test
            /* Folder1 ---> Document 1 --> File 1
             *         ---> docClone
             *         ---> Folder 2   --> Document 2 --> File 2
             *                         --> doc3
             *         ---> CaseFolder 1 --> Document 3
             *                           --> doc2
             */
            base.CreateTestData();

            section = new Schema { Code = "schema1", Name = new CultureString("es","schema1"), Entity = "user" };
            field = new StringField
            {
                Code = "meta1",
                Name =
                    new CultureString("<string default=\"es\"><value lang=\"es\">meta1</value></string>"),
                Searchable = true,
                Description = new CultureString("es-ES","Description")
            };
            section.AddField(field);

            var initDateField = new DateField
                                {
                                    Code = "metaInitDate",
                                    Name =
                                        new CultureString(
                                        "<string default=\"es\"><value lang=\"es\">InitDate</value></string>"),
                                    Searchable = true,
                                    Description = new CultureString("es-ES", "Description")
                                };
            section.AddField(initDateField);

            var endDateField = new DateField
            {
                Code = "metaEndDate",
                Name =
                    new CultureString(
                    "<string default=\"es\"><value lang=\"es\">EndDate</value></string>"),
                Searchable = true,
                Description = new CultureString("es-ES", "Description")
            };

            section.AddField(endDateField);

            schemaRepository.SaveOrUpdate(section);
            this.FlushAndEvict(section);

            var doctype1 = documentTypeRepository.Get(documentTypeId);
            doctype1.Schemas.Add(section);
            documentTypeRepository.SaveOrUpdate(doctype1);
            this.FlushAndEvict(doctype1);

            var docType2 = new DocumentType
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Name = new CultureString("es","Document Type 2"),
                Code = "DocType2",
                Versionable = false,
                Image = Guid.Empty
            };
            documentTypeRepository.SaveOrUpdate(docType2);
            this.FlushAndEvict(docType2);


            var doc1 = documentRepository.Get(documentId1);
            doc1.SetFieldValue(field, "Buscable");
            doc1.DateCreated = DateTime.Now.AddMonths(-2).AddDays(15 - DateTime.Now.Day).Date;
            documentRepository.SaveOrUpdate(doc1);
            this.FlushAndEvict(doc1);


            var docclone = doc1.Clone() as Document;
            if (docclone != null)
            {
                docclone.Author = "Carmen Perez Millán";
                docclone.Code = doc1.Code + "Clone";
                documentRepository.SaveOrUpdate(docclone);
                this.FlushAndEvict(docclone);
                //Esto se hace para modificar la fecha de creación para las busquedas por fecha.
                docclone.DateCreated = DateTime.Now.AddMonths(-2).AddDays(25 - DateTime.Now.Day).Date;
                documentRepository.SaveOrUpdate(docclone);
                this.FlushAndEvict(docclone);
                documentCloneId = docclone.Id;
            }

            var doc2 = new Document
            {
                Code = "doc2_code",
                DateModified = DateTime.Now,
                Name = "Documento de busquedas 1",
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Documento de diego de pruebas para busquedas 1</value><value lang=\"en\">Search Test Document 1</value></string>"),
                Author = "Diego Hernández Espinel",
                Description = new CultureString("<string default=\"es\"><value lang=\"es\">Este documento se crea para poder hacer pruebas de busquedas avanzadas.</value><value lang=\"en\">This document is created because it's used to execte advanced seachs</value></string>"),
                EntityType = docType2,
                VersionLabel = "1.0",
                VersionSerieId = Guid.NewGuid(),
                WorkflowState = "Aprobado",
                WorkflowStateDate = DateTime.Now.AddMonths(-1)
            };

            doc2.SetFieldValue(field, "Searching Metadata Values");
            doc2.SetFieldValue(initDateField,DateTime.Now.AddDays(-5).ToString());
            doc2.SetFieldValue(endDateField, DateTime.Now.AddDays(5).ToString());
            documentRepository.SaveOrUpdate(doc2);
            this.FlushAndEvict(doc2);
            doc2.DateCreated = DateTime.Now.AddMonths(-1).AddDays(1 - DateTime.Now.Day).Date;
            documentRepository.SaveOrUpdate(doc2);
            this.FlushAndEvict(doc2);
            document2Id = doc2.Id;

            var casefolder1 = caseFolderRepository.Get(caseFolderId1);
            casefolder1.AddChildren(doc2);
            caseFolderRepository.SaveOrUpdate(casefolder1);
            this.FlushAndEvict(casefolder1);

            var doc3 = new Document
            {
                Code = "doc3_code",
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Name = "Documento de busquedas 2",
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Documento de diego de pruebas para busquedas 2</value><value lang=\"en\">Search Test Document 2</value></string>"),
                Author = "Belén Aguilera",
                Description = new CultureString("<string default=\"es\"><value lang=\"es\">Este documento se crea para poder hacer pruebas de busquedas avanzadas.</value><value lang=\"en\">This document is created because it's used to execte advanced seachs</value></string>"),
                EntityType = docType2,
                VersionLabel = "1.0",
                VersionSerieId = Guid.NewGuid(),
                WorkflowState = "Aprobado",
                WorkflowStateDate = DateTime.Now.AddDays(15).AddMonths(-1)
            };

            doc3.SetFieldValue(field, "Search Test Metadata");
            doc3.SetFieldValue(initDateField, DateTime.Now.AddDays(-2).ToString());
            doc3.SetFieldValue(endDateField, DateTime.Now.AddDays(2).ToString());
            documentRepository.SaveOrUpdate(doc3);
            this.FlushAndEvict(doc3);
            doc3.DateCreated = DateTime.Now.AddMonths(-1).AddDays(15 - DateTime.Now.Day).Date;
            documentRepository.SaveOrUpdate(doc3);
            this.FlushAndEvict(doc3);
            document3Id = doc3.Id;

            var folder2 = folderRepository.Get(folderId2);
            folder2.AddChildren(doc3);

            folderRepository.SaveOrUpdate(folder2);

            this.FlushAndEvict(folder2);

            // Esto se hace para terminar la transacción pendiente, si no no se actualiza el índice.
            new BurrowFramework().CloseWorkSpace();
            new BurrowFramework().InitWorkSpace();
        }

    }
}
