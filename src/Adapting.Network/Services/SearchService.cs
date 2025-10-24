namespace Adapting.Network.Services
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Principal;
    using Common.Data;
    using Common.Interfaces;
    using Common.Logging;
    using Common.Lucene;
    using Common.Providers;
    using Core.Contents;
    using Core.Membership;
    using Common.Attributes;
    using Common.Culture;
    using Core.Metadata;
    using Core.Search;
    using Core.Web.Contents;
    using Core.Web.Settings;
    using Lucene.Net.QueryParsers;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;
    using Models.Search;
    using NHibernate;
    using NHibernate.Burrow;
    using NHibernate.Event;
    using NHibernate.Impl;
    using NHibernate.Search;
    using NHibernate.Search.Attributes;
    using NHibernate.Search.Event;
    using Directory = Lucene.Net.Store.Directory;
    using System.Threading.Tasks;
    using Lucene.Net.Index;
    using MvcContrib.Pagination;
    using File = Core.Contents.File;
    using System.Data;
    using NHibernate.Transform;
    using NHibernate.Criterion;
    using System.Configuration;

    [Service]
    public class SearchService : ISearchService
    {
        private readonly IRepository<SavedSearch> savedSearchRepository;
        private readonly IRepository<EntityTypeBase> entityTypeRepository;

        private readonly IRepository<SavedSearchCategory> SavedSearchCategoryRepository;

        private static IDictionary<string, RebuildIndexProgress> rebuildTasks = new Dictionary<string, RebuildIndexProgress>();

        private readonly ILogger logger;

        public IUserService UserService { get; set; }

        private IFullTextSession session;

        private IFullTextSession Session
        {
            get
            {
                if (session == null || !session.IsConnected || !session.IsOpen)
                {
                    session = NHibernate.Search.Search.CreateFullTextSession(new BurrowFramework().GetSession());
                }

                return session;
            }
        }

        public SearchService(IRepository<SavedSearch> savedSearchRepository, IRepository<EntityTypeBase> entityTypeRepository, IRepository<SavedSearchCategory> savedSearchCategoryRepository)
        {
            this.savedSearchRepository = savedSearchRepository;
            this.entityTypeRepository = entityTypeRepository;
            SavedSearchCategoryRepository = savedSearchCategoryRepository;

            this.logger = LogService.GetLogger(typeof(SearchService));
        }

        public void Initialize()
        {
            session = NHibernate.Search.Search.CreateFullTextSession(new BurrowFramework().GetSession());
        }


        public IList<T> Search<T>(string pattern)
        {
            return Search<T>(pattern, false);
        }

        public IList<T> Search<T>(string pattern, bool isAdvancedSearch)
        {
            var indexedFields = isAdvancedSearch 
                ? GetIndexedFields(typeof(T)) 
                : GetIndexedStringFields(typeof(T));

            return SearchInFields<T>(indexedFields, pattern);
        }

        public IList<T> SearchInFields<T>(string[] fields, string pattern)
        {
            var query = new MultiFieldQueryParser(fields, AnalyzerFactory.GetCurrentAnalyzer());

            query.SetAllowLeadingWildcard(true);
            
            if (!string.IsNullOrEmpty(pattern))
            {
                var fullTextQuery = Session.CreateFullTextQuery(query.Parse(pattern), new[] { typeof(T) });

                return fullTextQuery.SetMaxResults(2000).List<T>();
            }

            return new List<T>();
        }

        /// <summary>
        /// Método principal de búsqueda (utilizado en la búsqueda simple con usuario)
        /// </summary>        
        /// <returns>Listado de objetos con los resultados de búsqueda</returns>
        public IPagination<T> SearchPaginated<T>(string pattern, bool isAdvancedSearch, IPrincipal user, int page, int pagesize)
        {
            var indexedFieldsDuplicated = isAdvancedSearch
                ? GetIndexedFields(typeof(T))
                : GetIndexedStringFields(typeof(T));

            var indexedFields = indexedFieldsDuplicated.Distinct().ToArray();

            var query = new MultiFieldQueryParser(indexedFields, AnalyzerFactory.GetCurrentAnalyzer());
            query.SetAllowLeadingWildcard(true);
            if (!string.IsNullOrEmpty(pattern))
            {
                return SearchPaginated<T>(query.Parse(pattern), user, page, pagesize);
            }
            return new CustomPagination<T>(new List<T>(), page, pagesize, 0);
        }

        /// <summary>
        /// Método principal de búsqueda (utilizado en la búsqueda avanzada)
        /// </summary>        
        /// <returns>Listado de objetos con los resultados de búsqueda</returns>
        public IList<T> Search<T>(Query query)
        {            
            if (query != null)
            {
                var fullTextQuery = Session.CreateFullTextQuery(query, new[] { typeof(T) });

                var results = fullTextQuery.SetMaxResults(2000).List<T>();

                var e = new EventArgs();

                OnAfterSearch(results, e);

                return results;
            }

            return new List<T>();
        }

        public IList<T> Search<T>(Query query, int page, int pagesize)
        {
            if (query != null)
            {
                var fullTextQuery = Session.CreateFullTextQuery(query, new[] { typeof(T) });

                //Esto va cuando se implemente la paginación desde Lucene
                var results = (pagesize != 0)
                                  ? fullTextQuery.SetFirstResult((page - 1)*pagesize).SetMaxResults(pagesize).List<T>()
                                  : fullTextQuery.SetMaxResults(2000).List<T>();

                var e = new EventArgs();

                OnAfterSearch(results, e);

                return results;
            }

            return new List<T>();
        }

        /// <summary>
        /// Si la búsqueda sobrepasa el límite, entonces devuelve null
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="page"></param>
        /// <param name="pagesize"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public IPagination<T> SearchPaginatedLimited<T>(Query query, int page, int pagesize, int limit)
        {
            var results = SearchPaginated<T>(query, page, pagesize);
            if (results.TotalItems > limit)
            {
                return null;
            }
            return results;
        }

        public IPagination<T> SearchPaginated<T>(Query query, int page, int pagesize, bool countAbox = false)
        {
            if (query != null)
            {
                //Esto sirve para quitar Entidades indexadas, se comento porque no era la idea
                /*if (purge != null && !purge.IsEquivalentTo(typeof(T)) && typeof(T).Name == "Folder")
                 {
                     NHibernateUtil.Initialize(purge);
                     Session.PurgeAll(purge);
                     Session.Transaction.Commit();
                 }else if (purge != null && purge.IsEquivalentTo(typeof(T)))
                 {
                     Session.Close();
                     var a = Session;
                 }*/
                var tempSession = NHibernate.Search.Search.CreateFullTextSession(new BurrowFramework().GetSession());
                tempSession.BeginTransaction(IsolationLevel.ReadUncommitted);

                var fullTextQuery = tempSession.CreateFullTextQuery(query, new[] { typeof(T) });

                if (pagesize != -1)
                {
                    //Esto va cuando se implemente la paginación desde Lucene
                    if (pagesize == 0)
                    {
                        page = 1;
                        pagesize = 10;
                    }

                    if (countAbox)
                    {
                        var result = new List<T>();

                        //nuevo
                        var results = fullTextQuery.SetSort(
                            new Sort(new SortField("DateModified", SortField.STRING, true)));

                        var total = results.ResultSize;

                        int numbersOfContentsByResult = pagesize;

                        var first = 0;

                        while (total > 0)
                        {
                            result.AddRange(fullTextQuery.SetSort(
                            new Sort(new SortField("DateModified", SortField.STRING, true)))
                                .SetFirstResult(first)
                                .SetMaxResults(numbersOfContentsByResult)
                                .List<T>());

                            first += numbersOfContentsByResult;
                            total -= numbersOfContentsByResult;
                        }
                        //fin nuevo

                        var e = new EventArgs();

                        OnAfterSearch(result, e);

                        var resultList = result;
                        var resultCopy = result.Skip((page - 1) * pagesize).Take(pagesize);


                        return new CustomPagination<T>(resultCopy, page, pagesize, resultList.Count);
                    }
                    else
                    {
                        var results = (pagesize != 0)
                         ? fullTextQuery.SetSort(
                             new Sort(new SortField("DateModified", SortField.STRING, true))).
                             SetFirstResult((page - 1) * pagesize).SetMaxResults(pagesize)
                         : fullTextQuery.SetMaxResults(2000);

                        var evt = new EventArgs();

                        OnAfterSearch(results.List<T>(), evt);

                        var resultL = results.List<T>();

                        return new CustomPagination<T>(resultL, page, pagesize, results.ResultSize);
                    }

                }
                else
                {
                    var result = new List<T>();

                    //nuevo
                    var results = fullTextQuery.SetSort(
                        new Sort(new SortField("DateModified", SortField.STRING, true)));

                    var total = results.ResultSize;

                    pagesize = 10;

                    const int numbersOfContentsByResult = 250;

                    var first = 0;

                    while (total > 0)
                    {
                        result.AddRange(results
                            .SetFirstResult(first)
                            .SetMaxResults(numbersOfContentsByResult)
                            .List<T>());

                        first += numbersOfContentsByResult;
                        total -= numbersOfContentsByResult;
                    }
                    //fin nuevo

                    var e = new EventArgs();

                    OnAfterSearch(result, e);

                    var resultList = result;

                    return new CustomPagination<T>(resultList, page, pagesize, resultList.Count);
                }

                
                
            }

            return new CustomPagination<T>(new List<T>(), page, pagesize, 0);
        }

        /// <summary>
        /// Si la búsqueda teniendo en cuenta los permisos del usuario sobrepasa el límite, entonces devuelve null
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="user"></param>
        /// <param name="page"></param>
        /// <param name="pagesize"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public IPagination<T> SearchPaginatedLimited<T>(Query query, IPrincipal user, int page, int pagesize, int limit)
        {
            var results = SearchPaginated<T>(query, user, page, pagesize);
            if (results.TotalItems > limit)
            {
                return null;
            }
            return results;
        }

        public IPagination<T> SearchPaginated<T>(Query query, IPrincipal user, int page, int pagesize, bool countAbox = false)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            if (typeof(T).Name == "Folder" && query is BooleanQuery)
            {
                var result = new BooleanQuery();
                result.Add(query, BooleanClause.Occur.MUST);
                result.Add(new TermQuery(new Term("EntityDiscriminator", "folder")), BooleanClause.Occur.MUST);
                query = result;
            }

            if (GlobalSettings.Current.UseRecycleBin && typeof(T).GetProperty("IsRemoved") != null && query is BooleanQuery)
            {
                var result = new BooleanQuery();
                result.Add(query, BooleanClause.Occur.MUST);
                result.Add(new TermQuery(new Term("IsRemoved", "true")), BooleanClause.Occur.MUST_NOT);
                query = result;
            }

            return SearchPaginated<T>(query, page, pagesize, countAbox);
        }

        public Hits SingleSearch<T>(string pattern)
        {
            var searcher = new IndexSearcher(GetDirectory(typeof(T)));
            var fields = GetIndexedFields(typeof(T));

            var query = new MultiFieldQueryParser(fields, AnalyzerFactory.GetCurrentAnalyzer());

            var hits = searcher.Search(query.Parse(pattern));

            return hits;
        }

        public Hits MultiSearch(Type[] types, string pattern)
        {
            var searchers = new List<IndexSearcher>();
            var fields = new List<string>();

            foreach (var type in types)
            {
                searchers.Add(new IndexSearcher(GetDirectory(type)));

                foreach (var field in GetIndexedFields(type))
                {
                    if (!fields.Contains(field))
                    {
                        fields.Add(field);
                    }
                }
            }

            var searcher = new MultiSearcher(searchers.ToArray());

            var query = new MultiFieldQueryParser(fields.ToArray(), AnalyzerFactory.GetCurrentAnalyzer());

            var hits = searcher.Search(query.Parse(pattern));

            return hits;
        }

        public IDictionary<Type, int> RebuildIndexes()
        {
            var result = new Dictionary<Type, int>();

            var types = from db in GetLuceneEventListener().SearchFactory.DocumentBuilders
                        select db.Key;

            foreach (var entityType in types)
            {
                this.Session.PurgeAll(entityType);

                if (entityType.IsAbstract)
                {
                    continue;
                }

                var repositoryType = typeof (IRepository<>).MakeGenericType(new[] { entityType });

                var repository = ServiceLocator.Current.GetInstance(repositoryType);

                if (repository == null)
                {
                    continue;
                }

                result[entityType] = 0;

                var items =
                    repositoryType.GetMethod("FindAll", new Type[] { }).Invoke(repository, null) as IEnumerable;

                if (items == null)
                {
                    continue;
                }

                foreach (var item in items)
                {
                    this.Session.Index(item);

                    result[entityType]++;
                }
            }

            return result;
        }

        public IEnumerable<Type> GetEntitiesTypesLucene()
        {
            return from db in GetLuceneEventListener().SearchFactory.DocumentBuilders
                        select db.Key;
        }

        public void RebuildIndexes(string typeName, int maxRows, int startIndex, int numberOfIndex = 0)
        {
            this.logger.Info("Comenzando indexación de {0} en lotes de {1} empezando en el lote {2}", typeName, maxRows, startIndex);

            var types = from db in GetLuceneEventListener().SearchFactory.DocumentBuilders
                        select db.Key;

            var entityType = types.FirstOrDefault(x => x.Name == typeName);

            if (entityType == null || entityType.IsAbstract) return;

            Task.Factory.StartNew(() =>
            {
                // Escribimos un log por cada hilo, de esta forma podemos detectar si hay hilos diferentes en marcha
                var logPath = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"), string.Format(@"Temp\{0} - {1}.log", typeName, Guid.NewGuid()));

                using (var fileLog = new StreamWriter(logPath, true))
                {
                    var burrowFramework = new BurrowFramework();

                    if (!burrowFramework.WorkSpaceIsReady)
                    {
                        burrowFramework.InitWorkSpace();
                    }

                    var totalTimer = Stopwatch.StartNew();

                    using (var newsession = NHibernate.Search.Search.CreateFullTextSession(burrowFramework.GetSession()))
                    {
                        if (startIndex == 1)
                        {
                            newsession.PurgeAll(entityType);
                        }

                        var repositoryType = typeof(IRepository<>).MakeGenericType(new[] { entityType });

                        var repository = ServiceLocator.Current.GetInstance(repositoryType);

                        if (repository == null) return;

                        fileLog.WriteLine("{0} - Obteniendo elementos a indexar", DateTime.Now);

                        int total = 0;
                        var enumerable = (repositoryType.GetMethod("FindAll", new Type[] { }).Invoke(repository, null) as IEnumerable);

                        if (enumerable != null)
                        {
                            var countEnumerable = enumerable.GetEnumerator();
                            while (countEnumerable.MoveNext())
                            {
                                total++;
                            }
                        }

                        long resto;
                        var numTotalBatch = Math.DivRem(total, maxRows, out resto);

                        if (resto != 0)
                        {
                            numTotalBatch++;
                        }

                        fileLog.WriteLine("{0} - Lotes totales a indexar: {1}", DateTime.Now, numTotalBatch);

                        var rebuildProgress = new RebuildIndexProgress
                                                  {
                                                      CurrentNumBatch = 1,
                                                      TotalNumBatch = numTotalBatch,
                                                      TotalNumItems = total,
                                                      HasTotal = true
                                                  };

                        if (rebuildTasks.Any(x => x.Key == typeName))
                        {
                            rebuildTasks[typeName] = rebuildProgress;
                        }
                        else
                        {
                            rebuildTasks.Add(typeName, rebuildProgress);
                        }

                        var countBatch = 0;

                        for (int currentBatch = startIndex; currentBatch <= (numTotalBatch + 1); currentBatch++)
                        {
                            //Cuando llega al final siempre hace uno de mas, no se con que fin se hizo pero se mete la validación para que pare solo si no ha llegado al final
                            if (numberOfIndex != 0 && countBatch >= numberOfIndex && currentBatch != (numTotalBatch + 1))
                            {
                                rebuildTasks[typeName].IsOver = true;
                                break;
                            }

                            fileLog.WriteLine("{0} - Obteniendo items del lote {1}", DateTime.Now, currentBatch);

                            var batchTimer = Stopwatch.StartNew();

                            var items =
                                repositoryType.GetMethod("FindAll", new Type[] { typeof(int), typeof(int), typeof(string) }).Invoke(
                                    repository, new object[] { maxRows, maxRows * (currentBatch - 1), "DateCreated" }) as IEnumerable;

                            RebuildCollectionIndexes(typeName, items, currentBatch, maxRows, newsession, fileLog);

                            if (rebuildTasks[typeName].Error)
                            {
                                break;
                            }

                            batchTimer.Stop();

                            rebuildTasks[typeName].ElapsedSecondsInLastBatch = batchTimer.ElapsedMilliseconds;
                            rebuildTasks[typeName].ElapsedTotalSeconds = totalTimer.ElapsedMilliseconds;

                            fileLog.WriteLine("{0} - Indexado lote {1} en {2}", DateTime.Now, currentBatch, rebuildTasks[typeName].ElapsedTimeInLastBatch);

                            countBatch++;
                        }


                        fileLog.WriteLine("{0} - Inciando commit...", DateTime.Now);

                        newsession.Transaction.Commit();

                        fileLog.WriteLine("{0} - Commit finalizado!", DateTime.Now);

                        newsession.Flush();

                        fileLog.WriteLine("{0} - Flush finalizado", DateTime.Now);

                        totalTimer.Stop();
                    }
                }
            });
        }

        public object RebuildDocuments(int maxRows, int startIndex, int numberOfIndex = 0)
        {
            const string typeName = "Document";
            return RebuildEntity(maxRows, startIndex, typeName, numberOfIndex);
        }

        public object RebuildDocuments(int maxRows, int startIndex, int numberOfIndex, DateTime? fromDate, DateTime? toDate)
        {
            const string typeName = "Document";
            return RebuildEntity(maxRows, startIndex, typeName, numberOfIndex, fromDate, toDate, string.Empty);
        }

        public object RebuildEntity(int maxRows, int startIndex, string typeName, int numberOfIndex = 0)
        {
            return RebuildEntity(maxRows, startIndex, typeName, numberOfIndex, null, null, string.Empty);
        }

        public object RebuildEntity(int maxRows, int startIndex, string typeName, int numberOfIndex, DateTime? fromDate, DateTime? toDate, string dateFieldToSearch)
        {
            bool isUsingDate = fromDate != null && toDate != null;

            this.logger.Info("Comenzando indexación de {0} en lotes de {1} empezando en el lote {2}", typeName, maxRows, startIndex);

            var types = from db in GetLuceneEventListener().SearchFactory.DocumentBuilders
                        select db.Key;

            var entityType = types.FirstOrDefault(x => x.Name == typeName);

            if (entityType == null || entityType.IsAbstract) return null;

            var folder = "";

            if (isUsingDate)
            {
                folder = fromDate.Value.ToString("yyyyMMdd");
                var folderpath = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"),
                                       string.Format(@"Temp\{0}",folder));
                if (!System.IO.Directory.Exists(folderpath))
                {
                    System.IO.Directory.CreateDirectory(folderpath);
                }
                folder = folder + @"\";
            }

            var logPath = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"),
                string.Format(@"Temp\{3}{0} _{2}- {1}.log", typeName + "v2", Guid.NewGuid(), isUsingDate ? fromDate.Value.ToString("yyyyMMddHHmm") : "", folder));

            var empty = false;

            using (var fileLog = new StreamWriter(logPath, true))
            {
                var burrowFramework = new BurrowFramework();

                if (!burrowFramework.WorkSpaceIsReady)
                {
                    burrowFramework.InitWorkSpace();
                }

                var newsession = NHibernate.Search.Search.CreateFullTextSession(burrowFramework.GetSession());
                if (startIndex == 1)
                {
                    newsession.PurgeAll(entityType);
                }

                var repositoryType = typeof (IRepository<>).MakeGenericType(new[] {entityType});

                var repository = ServiceLocator.Current.GetInstance(repositoryType);

                if (repository == null) return null;

                    fileLog.WriteLine("{0} - Obteniendo elementos a indexar", DateTime.Now);

                    fileLog.WriteLine("{0} - Obteniendo items del lote {1}", DateTime.Now, startIndex);

                    var items = fromDate != null ?
                            repositoryType.GetMethod("FindAll", new Type[] { typeof(int), typeof(int), typeof(string), typeof(DateTime?), typeof(DateTime?) }).Invoke(
                            repository, new object[] { maxRows, maxRows * (startIndex - 1), dateFieldToSearch, fromDate, fromDate.Value.AddHours(1) }) as IEnumerable
                            : repositoryType.GetMethod("FindAll", new Type[] { typeof(int), typeof(int), typeof(string) }).Invoke(
                            repository, new object[] { maxRows, maxRows * (startIndex - 1), "DateCreated" }) as IEnumerable; ;

                   
                    empty = RebuildCollectionIndexesWithoutMessages(typeName, items, startIndex, maxRows,
                                                                    newsession,
                                                                    fileLog, isUsingDate);


                    fileLog.WriteLine("{0} - Indexado lote {1}", DateTime.Now, startIndex/*,
                                        batchTimer.ElapsedMilliseconds*/);


                    fileLog.WriteLine("{0} - finalizado", DateTime.Now);
                    
                    burrowFramework.CloseWorkSpace();
            }

            string fromDateResult = "";

            if (!isUsingDate)
            {
                if (numberOfIndex > 0)
                {
                    numberOfIndex--;
                    empty = empty || numberOfIndex == 0;
                }
            }else
            {
                empty = false;
                fromDate = fromDate.Value.AddHours(1);
                fromDateResult = fromDate.Value.ToString("dd/MM/yyyy HH:mm");
                if (fromDate.Value >= toDate.Value)
                {
                    empty = true;
                }
            }

            var result = new
            {
                initial = startIndex+1,
                batchSizeValue = maxRows,
                indexOf = numberOfIndex,
                final = empty,
                fromDate = fromDateResult
            };
            return result;
        }

        private void RebuildCollectionIndexes(string typeName, IEnumerable items, int currentBatch, int totalItemsInBatch, IFullTextSession newsession, StreamWriter fileLog)
        {
            fileLog.WriteLine("{0} - Iniciando indexación de los elementos del lote", DateTime.Now);

            rebuildTasks[typeName].CurrentNumBatch = currentBatch;
            if (totalItemsInBatch == 0 || items == null)
            {
                fileLog.WriteLine("{0} - No hay elementos a indexar", DateTime.Now);
                return;
            }
            try
            {                
                var enu = items.GetEnumerator();
                
                enu.Reset();
                
                int itemInBatch = 0;

                while (enu.MoveNext())
                {
                    itemInBatch++;
                    fileLog.WriteLine("{0} - Item num {2} del lote {3}. Indexando: {1}", DateTime.Now, enu.Current.ToString(), itemInBatch, currentBatch);

                    rebuildTasks[typeName].CurrentNumItem = ((currentBatch - 1) * totalItemsInBatch) + itemInBatch;

                    newsession.Index(enu.Current);
                }

                newsession.Transaction.Commit();
                newsession.Transaction.Begin();
            }
            catch (Exception e)
            {
                rebuildTasks[typeName].Error = true;
                rebuildTasks[typeName].MessageError = e.Message;

                fileLog.WriteLine(DateTime.Now + " - " + e.Message);
            }
        }

        private bool RebuildCollectionIndexesWithoutMessages(string typeName, IEnumerable items, int currentBatch, int totalItemsInBatch, IFullTextSession newsession, StreamWriter fileLog, bool isDate)
        {
            fileLog.WriteLine("{0} - Iniciando indexación de los elementos del lote", DateTime.Now);

            if (totalItemsInBatch == 0 || items == null)
            {
                fileLog.WriteLine("{0} - No hay elementos a indexar", DateTime.Now);
                return true;
            }
            var itemInBatch = 0;
            var total = 0;
            try
            {
                if (!isDate)
                {
                    var enu = items.GetEnumerator();

                    enu.Reset();

                    while (enu.MoveNext())
                    {
                        itemInBatch++;
                        fileLog.WriteLine("{0} - Item num {2} del lote {3}. Indexando: {1}", DateTime.Now, enu.Current.ToString(), itemInBatch, currentBatch);

                        newsession.Index(enu.Current);
                    }
                    fileLog.WriteLine("{0} - Begin commit lote {1}.", DateTime.Now, currentBatch);
                    newsession.Transaction.Commit();
                    fileLog.WriteLine("{0} - Finish commit lote {1}.", DateTime.Now, currentBatch);
                    newsession.Transaction.Begin();
                }else
                {

                    var enu = items.GetEnumerator();

                    enu.Reset();

                    bool indexed = true;
                    while (enu.MoveNext())
                    {
                        indexed = false;
                        itemInBatch++;
                        total++;
                        var codeProp = enu.Current.GetType().GetProperty("Code");
                        string code = "";
                        if(codeProp != null)
                        {
                            code = codeProp.GetValue(enu.Current, null).ToString();
                        }

                        fileLog.WriteLine("{0} - Item num {2}/{4} del lote {3}. Indexando: {1}", DateTime.Now, enu.Current.ToString() + "(" + code + ")", itemInBatch, currentBatch, total);
                        newsession.Index(enu.Current);
                        
                        if (itemInBatch >= totalItemsInBatch)
                        {
                            fileLog.WriteLine("{0} - Begin commit lote {1} - {2}.", DateTime.Now, currentBatch, total);
                            newsession.Transaction.Commit();
                            fileLog.WriteLine("{0} - Finish commit lote {1} - {2}.", DateTime.Now, currentBatch, total);
                            newsession.Transaction.Begin();
                            itemInBatch = 0;
                            indexed = true;
                        }
                    }
                    if (!indexed)
                    {
                        fileLog.WriteLine("{0} - Begin commit lote {1}.", DateTime.Now, currentBatch);
                        newsession.Transaction.Commit();
                        fileLog.WriteLine("{0} - Finish commit lote {1}.", DateTime.Now, currentBatch);
                        newsession.Transaction.Begin();
                    }
                }

            }
            catch (Exception e)
            {
                fileLog.WriteLine(DateTime.Now + " - " + e.Message);
            }
            return itemInBatch < totalItemsInBatch;
        }

        public RebuildIndexProgress RebuildIndexesProgress(string typeName)
        {
            if (!string.IsNullOrEmpty(typeName))
            {
                return rebuildTasks.Keys.Contains(typeName) ? rebuildTasks[typeName] : new RebuildIndexProgress();
            }

            return new RebuildIndexProgress();
        }

        public int RebuildIndexFor<T>(IRepository<T> repository) where T : IEntityBase
        {
            var result = 0;

            foreach (var item in repository.FindAll())
            {
                this.Session.Index(item);

                result++;
            }

            return result;
        }
        public void RebuildIndex(object content, bool isAction=true)
        {
            if (isAction)
            {
                this.Session.PurgeAll(content.GetType());
            }
            
            this.Session.Index(content);
        }

        public void SimpleRebuildIndexs(string typeName, IEnumerable items, int currentBatch, int totalItemsInBatch)
        {
            var burrowFramework = new BurrowFramework();

            if (!burrowFramework.WorkSpaceIsReady)
            {
                burrowFramework.InitWorkSpace();
            }
            var newsession = NHibernate.Search.Search.CreateFullTextSession(burrowFramework.GetSession());
            var logPath = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"), string.Format(@"Temp\{0}.log", "RebuildPermissions"));
            rebuildTasks.Add(typeName, new RebuildIndexProgress());
            var fileLog = new StreamWriter(logPath);
            RebuildCollectionIndexes(typeName, items, currentBatch, totalItemsInBatch, newsession, fileLog);
            rebuildTasks.Remove(typeName);
            newsession.Transaction.Commit();
            fileLog.WriteLine("{0} - Commit finalizado!", DateTime.Now);
            fileLog.Close();
            newsession.Flush();
        }

        public SavedSearch SaveSavedSearch(SavedSearch savedSearch)
        {
            return this.savedSearchRepository.SaveOrUpdate(savedSearch);
        }

        public SavedSearch GetSavedSearch(Guid id)
        {
            return this.savedSearchRepository.Get(id);
        }

        public SavedSearch GetSavedSearch(string code)
        {
            return this.savedSearchRepository.FindOne(x => code.Equals(x.Code));
        }

        public bool ExistSavedSearch(string code)
        {
            return this.savedSearchRepository.Any(x => code.Equals(x.Code));
        }
        public IList<SavedSearch> FindAllSavedSearchesByUser(User user)
        {
            var query = from entry in this.savedSearchRepository.FindAll()
                        where entry.User == user
                        select entry;

            return query.ToList();
        }

        public IList<SavedSearch> FindAllSavedSearchesByUserAndEntity(User user, string entityName)
        {
            return this.savedSearchRepository.FindAll().Where(x => x.User == user && x.EntityName == entityName).ToList();
        }

        public IQueryable<SavedSearch> FindAllSavedSearches()
        {
            return savedSearchRepository.FindAll();
        }

        public SavedSearchCategory SavedSearchCategory(SavedSearchCategory savedSearchCategory)
        {
            return SavedSearchCategoryRepository.SaveOrUpdate(savedSearchCategory);
        }

        public SavedSearchCategory GetSavedSearchCategory(Guid id)
        {
            return SavedSearchCategoryRepository.Get(id);
        }

        public SavedSearchCategory GetSavedSearchCategory(string Code)
        {
            IQueryable<SavedSearchCategory> savedSearchCategories = SavedSearchCategoryRepository.FindAll().Where(x => x.Code == Code);

            if (savedSearchCategories.Count() > 0)
            {
                return savedSearchCategories.First();
            }

            return null;
        }

        public IQueryable<SavedSearchCategory> FindAllSavedSearchCategories()
        {
            return SavedSearchCategoryRepository.FindAll();
        }

        public void DeleteSavedSearchCategory(SavedSearchCategory savedSearchCategory)
        {
            SavedSearchCategoryRepository.Delete(savedSearchCategory);
        }

        public IList<SavedSearch> FindAllViewSavedSearches(IPrincipal user)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            var hasUserAllAccess = authorizationService.IsAllAccessUser(user);

            var savedSearches = new List<SavedSearch>();

            var currentUser = UserService.GetUser(user.Identity.Name);

            var ids = UserService.GetIdsRolesFromUser(currentUser);

            var savedSearchs = savedSearchRepository.FindAllQueryOver().List().ToList();

            var filterUser = (from savedSearch in savedSearchs
                             where string.Equals(savedSearch.User.UserName, user.Identity.Name) || hasUserAllAccess && savedSearch.IsSearch()
                             select savedSearch).ToList();

            var filterRole = (from savedSearch in savedSearchs
                             from role in savedSearch.ViewRoles
                             where string.Equals(role.Code, Role.All) || string.Equals(role.Code, Role.Registered) || ids.Contains(role.Id) && savedSearch.IsSearch()
                             select savedSearch).ToList();


            filterUser.AddRange(filterRole);

            savedSearches = filterUser.Distinct().ToList();

            return savedSearches;
        }

        public IList<SavedSearch> FindAllViewBookmarks(IPrincipal user)
        {
            return savedSearchRepository.FindAll()
                .Where(x => x.User.UserName == user.Identity.Name)
                .ToList()
                .Where(x => x.IsBookmark())
                .ToList();
        }

        public IQueryable<SavedSearch> FindAllViewBookmarksQueryable(IPrincipal user)
        {
            return savedSearchRepository.FindAll().Where(x => x.User.UserName == user.Identity.Name && x.Operator != "Or" && x.Operator != "And" && x.Operator != "or" && x.Operator != "and");
        }

        public IList<SavedSearch> FindAllEditSavedSearches(IPrincipal user)
        {
            var savedSearches = new List<SavedSearch>();

            foreach (var search in savedSearchRepository.FindAll())
            {
                if (savedSearches.Contains(search)) continue;

                // Si es el autor
                if (user.Identity.Name == search.User.UserName)
                {
                    if (search.IsSearch()) savedSearches.Add(search);
                    continue;
                }

                // Si pertenece a algún rol para editarla
                var validViewSearch = (from role in search.EditRoles
                                       where
                                           (role.Code == Role.All || role.Code == Role.Registered || user.IsInRole(role.Code))
                                       select search).FirstOrDefault();

                if (validViewSearch != null)
                {
                    if (search.IsSearch()) savedSearches.Add(search);
                }
            }

            return savedSearches;
        }

        public void DeleteSavedSearch(string code)
        {
            var ss = this.GetSavedSearch(code);
            if(ss != null)
                this.DeleteSavedSearch(ss);
        }

        public void DeleteSavedSearch(SavedSearch savedSearch)
        {
            this.savedSearchRepository.Delete(savedSearch);
        }

        private string[] GetIndexedStringFields(Type type)
        {
            var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var result = GetIndexedFieldsFromProperties(props.Where(x => x.PropertyType == typeof(string) || x.PropertyType == typeof(CultureString)));

            result.AddRange(GetIndexedMetadataFieldsFromEntity(props.Where(x => x.PropertyType == typeof(IDictionary<IProperty, IPropertyValue>)), type));

            result.AddRange(GetIndexedFileFields(props,type));

            return result.ToArray();
        }

        private static string[] GetIndexedFields(Type type)
        {
            var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var result = GetIndexedFieldsFromProperties(props);

            return result.ToArray();
        }

        internal List<string> GetIndexedFileFields(IEnumerable<PropertyInfo> props,Type type)
        {
            var result = new List<string>();

            var fileProps = props.Where(x => x.PropertyType == typeof (File));

            foreach (var propertyInfo in fileProps)
            {
                result.Add(propertyInfo.Name);
                
                //TODO: Esto deberia tener tambien el nombre de la propiedad pej "File1.FileName"
                result.Add("FileName");
            }

            return result;
        }

        internal List<string> GetIndexedMetadataFieldsFromEntity(IEnumerable<PropertyInfo> props, Type type)
        {
            var searchablesFields = new List<string>();

            foreach (var prop in props)
            {
                //Vemos si la propiedad metadatos es buscable
                var attrs = prop.GetCustomAttributes(typeof(FieldAttribute), false);

                if (attrs.Length > 0)
                {
                    //Si es buscable, vamos a añadir los metadatos buscables de esa entidad

                    var allTypes = entityTypeRepository.FindAll().ToList();

                    var allEntityTypes = from entityTypeBase in allTypes
                                         where entityTypeBase.Entity.ToLowerInvariant() == type.Name.ToLowerInvariant()
                                         select entityTypeBase;

                    var fields = from entityType in allEntityTypes
                                 from schema in entityType.Schemas
                                 from field in schema.Fields
                                 where field.Searchable && (field.Type == FieldType.String || field.Type == FieldType.Memo || field.Type == FieldType.Email || field.Type == FieldType.Url)
                                 select field;

                    foreach (var field in fields)
                    {
                        var fieldName = string.Format("{0}.{1}", field.Schema.Code, field.Code);
                        searchablesFields.Add(fieldName);
                    }

                }
            }

            return searchablesFields;
        }

        private static List<string> GetIndexedFieldsFromProperties(IEnumerable<PropertyInfo> props)
        {
            var fields = new List<string>();


            foreach (var prop in props)
            {
                if(prop.GetCustomAttributes(typeof(HideSearchFieldAttribute), true).Count() <= 0)
                {
                    var attrs = prop.GetCustomAttributes(typeof(FieldAttribute), false);

                    if (attrs.Length > 0)
                    {
                        fields.Add(prop.Name);
                    }

                    attrs = prop.GetCustomAttributes(typeof(ContainedInAttribute), false);

                    if (attrs.Length > 0)
                    {
                        fields.Add(prop.Name);
                    }

                    attrs = prop.GetCustomAttributes(typeof(IndexedEmbeddedAttribute), false);

                    if (attrs.Length > 0)
                    {
                        fields.Add(prop.Name);
                    }
                }
            }

            return fields;
        }


        // Sacado del código de los tests de NHibernate Search... es super feo
        private static FullTextIndexEventListener GetLuceneEventListener()
        {
            var listeners =
                ((SessionFactoryImpl)new BurrowFramework().GetSessionFactory(typeof(User))).EventListeners.PostInsertEventListeners;

            FullTextIndexEventListener listener = null;

            // HACK: this sucks since we mandante the event listener use
            foreach (IPostInsertEventListener candidate in listeners)
            {
                if (typeof(FullTextIndexEventListener).IsAssignableFrom(candidate.GetType()))
                {
                    listener = (FullTextIndexEventListener)candidate;
                    break;
                }
            }

            if (listener == null)
            {
                throw new HibernateException("Lucene event listener not initialized");
            }

            return listener;
        }

        private static Directory GetDirectory(Type clazz)
        {
            return GetLuceneEventListener().SearchFactory.GetDirectoryProviders(clazz)[0].Directory;
        }

        public static event EventHandler<EventArgs> AfterSearch;

        public void OnAfterSearch<T>(IList<T> results, EventArgs e)
        {
            if (AfterSearch != null)
            {
                AfterSearch(results, e);
            }
        }
    }
}
