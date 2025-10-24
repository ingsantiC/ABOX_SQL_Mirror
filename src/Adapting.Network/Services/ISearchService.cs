namespace Adapting.Network.Services
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Common.Data;
    using Common.Interfaces;
    using Core.Membership;
    using Core.Search;
    using Lucene.Net.Search;
    using Models.Search;
    using MvcContrib.Pagination;
    using NHibernate;

    public interface ISearchService : IService
    {
        IList<T> Search<T>(string pattern, bool isAdvancedSearch);
        IList<T> Search<T>(string pattern);
        IList<T> Search<T>(Query query);
        IPagination<T> SearchPaginated<T>(string pattern, bool isAdvancedSearch, IPrincipal user, int page, int pagesize);

        IList<T> SearchInFields<T>(string[] fields, string pattern);

        Hits SingleSearch<T>(string pattern);

        Hits MultiSearch(Type[] types, string pattern);

        IDictionary<Type, int> RebuildIndexes();

        /// <summary>
        /// Reconstruye los índices de una entidad en concreto de forma paginada, de modo que si falla se puede retomar la reindexación sin perder los elementos ya indexados
        /// </summary>
        /// <param name="typeName">(Document, User, etc)</param>
        /// <param name="maxRows">Número de elementos a procesar en cada lote</param>
        /// <param name="startIndex">Lote desde el que empiezar la reindexación</param>
        /// /// <param name="numberOfIndex">Número de lotes que se indexarán</param>
        void RebuildIndexes(string typeName, int maxRows, int startIndex, int numberOfIndex = 0);

        void RebuildIndex(object content, bool isAction = true);
        void SimpleRebuildIndexs(string typeName, IEnumerable items, int currentBatch, int totalItemsInBatch);

        object RebuildDocuments(int maxRows, int startIndex, int numberOfIndex = 0);

        object RebuildDocuments(int maxRows, int startIndex, int numberOfIndex, DateTime? fromDate, DateTime? toDate);

        /// <summary>
        /// Indexa por lotes la entidad enviada
        /// </summary>
        /// <param name="maxRows"></param>
        /// <param name="startIndex"></param>
        /// <param name="typeName">Nombre de la entidad a reindexar</param>
        /// <param name="numberOfIndex"></param>
        /// <returns></returns>
        object RebuildEntity(int maxRows, int startIndex, string typeName, int numberOfIndex = 0);

        /// <summary>
        /// Indexa tomando contenidos por horas dentro de las fechas indicadas.
        /// </summary>
        /// <param name="maxRows"></param>
        /// <param name="startIndex"></param>
        /// <param name="typeName"></param>
        /// <param name="numberOfIndex"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        object RebuildEntity(int maxRows, int startIndex, string typeName, int numberOfIndex, DateTime? fromDate, DateTime? toDate, string dateFieldToSearch);

        RebuildIndexProgress RebuildIndexesProgress(string typeName);

        int RebuildIndexFor<T>(IRepository<T> repository) where T : IEntityBase;

        SavedSearch SaveSavedSearch(SavedSearch savedSearch);
        SavedSearch GetSavedSearch(Guid id);
        SavedSearch GetSavedSearch(string code);
        bool ExistSavedSearch(string code);
        IEnumerable<Type> GetEntitiesTypesLucene();
        IList<SavedSearch> FindAllSavedSearchesByUser(User user);
        IList<SavedSearch> FindAllSavedSearchesByUserAndEntity(User user, string entityName);
        IQueryable<SavedSearch> FindAllSavedSearches();

        SavedSearchCategory SavedSearchCategory(SavedSearchCategory savedSearchCategory);
        SavedSearchCategory GetSavedSearchCategory(Guid id);
        SavedSearchCategory GetSavedSearchCategory(string Code);
        IQueryable<SavedSearchCategory> FindAllSavedSearchCategories();
        void DeleteSavedSearchCategory(SavedSearchCategory savedSearchCategory);

        /// <summary>
        /// Obtiene todas las búsquedas con permiso de ver para el usuario "user", o bien "user" es el autor de la búsqueda
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        IList<SavedSearch> FindAllViewSavedSearches(IPrincipal user);

        /// <summary>
        /// Obtiene todas las búsquedas con permiso de editar para el usuario "user", o bien "user" es el autor de la búsqueda
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        IList<SavedSearch> FindAllEditSavedSearches(IPrincipal user);

        void DeleteSavedSearch(string code);
        void DeleteSavedSearch(SavedSearch savedSearch);

        /// <summary>
        /// Obtiene todos los marcadores creadas por el usuario
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        IList<SavedSearch> FindAllViewBookmarks(IPrincipal user);

        IQueryable<SavedSearch> FindAllViewBookmarksQueryable(IPrincipal user);
    }
}